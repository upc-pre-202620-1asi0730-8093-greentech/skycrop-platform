using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.OutboundServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Payments.PayPal.Configuration;
using Microsoft.Extensions.Options;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Payments.PayPal.Services;

public sealed class PayPalGateway(
    HttpClient httpClient,
    IOptions<PayPalSettings> options,
    PayPalTokenCache tokenCache,
    ILogger<PayPalGateway> logger) : IPayPalGateway
{
    private const string DefaultSandboxBaseUrl = "https://api-m.sandbox.paypal.com";
    private const string ClientIdPlaceholder = "PEGA_AQUI_TU_CLIENT_ID";
    private const string ClientSecretPlaceholder = "PEGA_AQUI_TU_CLIENT_SECRET";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<PayPalOrderCreationResult> CreateOrderAsync(
        decimal amount,
        string currencyCode,
        string referenceId,
        string customId,
        string description,
        CancellationToken cancellationToken = default)
    {
        var token = await GetAccessTokenAsync(cancellationToken);

        var payload = new PayPalCreateOrderRequest(
            "CAPTURE",
            [
                new PayPalPurchaseUnitRequest(
                    referenceId,
                    customId,
                    description,
                    new PayPalAmountRequest(
                        currencyCode.Trim().ToUpperInvariant(),
                        amount.ToString("0.00", CultureInfo.InvariantCulture)))
            ]);

        var bodyJson = JsonSerializer.Serialize(payload, JsonOptions);

        using var response = await SendWithBearerRetryAsync(
            token,
            bearer =>
            {
                var request = new HttpRequestMessage(HttpMethod.Post, BuildUri("v2/checkout/orders"));
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
                request.Content = new StringContent(bodyJson, Encoding.UTF8, MediaTypeNames.Application.Json);
                return request;
            },
            cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var errorMessage = ExtractPayPalError(responseBody) ??
                               $"PayPal create order failed with HTTP {(int)response.StatusCode}.";
            logger.LogWarning("PayPal CreateOrder failed ({StatusCode}): {Body}", (int)response.StatusCode, responseBody);
            throw new PayPalGatewayException(errorMessage);
        }

        var orderResponse = JsonSerializer.Deserialize<PayPalCreateOrderResponse>(responseBody, JsonOptions);
        if (orderResponse is null || string.IsNullOrWhiteSpace(orderResponse.Id))
            throw new PayPalGatewayException("PayPal returned an invalid order creation response.");

        return new PayPalOrderCreationResult(
            orderResponse.Id,
            string.IsNullOrWhiteSpace(orderResponse.Status) ? "CREATED" : orderResponse.Status);
    }

    public async Task<PayPalOrderCaptureResult> CaptureOrderAsync(
        string orderId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            throw new PayPalGatewayException("PayPal order id is required.");

        var token = await GetAccessTokenAsync(cancellationToken);
        var escapedOrderId = Uri.EscapeDataString(orderId.Trim());

        using var response = await SendWithBearerRetryAsync(
            token,
            bearer =>
            {
                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    BuildUri($"v2/checkout/orders/{escapedOrderId}/capture"));
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
                request.Content = new StringContent("{}", Encoding.UTF8, MediaTypeNames.Application.Json);
                return request;
            },
            cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var errorMessage = ExtractPayPalError(responseBody) ??
                               $"PayPal capture order failed with HTTP {(int)response.StatusCode}.";
            logger.LogWarning(
                "PayPal CaptureOrder failed for {OrderId} ({StatusCode}): {Body}",
                orderId,
                (int)response.StatusCode,
                responseBody);
            return new PayPalOrderCaptureResult(false, "DECLINED", null, errorMessage);
        }

        var captureResponse = JsonSerializer.Deserialize<PayPalCaptureOrderResponse>(responseBody, JsonOptions);
        if (captureResponse is null)
            return new PayPalOrderCaptureResult(false, "FAILED", null, "Empty PayPal capture response.");

        var orderStatus = captureResponse.Status ?? "UNKNOWN";
        var captures = captureResponse.PurchaseUnits?
            .SelectMany(unit => unit.Payments?.Captures ?? [])
            .ToList() ?? [];

        var completedCapture = captures.FirstOrDefault(capture =>
            string.Equals(capture.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(capture.Id));

        var fallbackCapture = completedCapture ?? captures.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.Id));
        var captureId = fallbackCapture?.Id;

        var isCompleted =
            string.Equals(orderStatus, "COMPLETED", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(captureId) &&
            (fallbackCapture?.Status is null ||
             string.Equals(fallbackCapture.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase));

        var failureMessage = isCompleted
            ? null
            : $"PayPal order status '{orderStatus}'" +
              (fallbackCapture?.Status is not null ? $" (capture status '{fallbackCapture.Status}')." : ".");

        return new PayPalOrderCaptureResult(isCompleted, orderStatus, captureId, failureMessage);
    }

    private async Task<HttpResponseMessage> SendWithBearerRetryAsync(
        string initialToken,
        Func<string, HttpRequestMessage> requestFactory,
        CancellationToken cancellationToken)
    {
        var firstRequest = requestFactory(initialToken);
        var response = await httpClient.SendAsync(firstRequest, cancellationToken);
        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        response.Dispose();
        tokenCache.Invalidate();

        var refreshedToken = await GetAccessTokenAsync(cancellationToken);
        var retryRequest = requestFactory(refreshedToken);
        return await httpClient.SendAsync(retryRequest, cancellationToken);
    }

    private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        var cached = tokenCache.TryGetValidToken();
        if (cached is not null)
            return cached;

        await tokenCache.Lock.WaitAsync(cancellationToken);
        try
        {
            cached = tokenCache.TryGetValidToken();
            if (cached is not null)
                return cached;

            var (clientId, clientSecret) = ResolveCredentials();
            var basicCredentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{clientId}:{clientSecret}"));

            using var request = new HttpRequestMessage(HttpMethod.Post, BuildUri("v1/oauth2/token"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", basicCredentials);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
            request.Content = new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("grant_type", "client_credentials")
            ]);

            using var response = await httpClient.SendAsync(request, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = ExtractPayPalError(responseBody) ??
                                   $"PayPal OAuth token request failed with HTTP {(int)response.StatusCode}.";
                logger.LogError(
                    "PayPal OAuth token request failed ({StatusCode}): {Body}",
                    (int)response.StatusCode,
                    responseBody);
                throw new PayPalGatewayException(errorMessage);
            }

            var tokenResponse = JsonSerializer.Deserialize<PayPalOAuthTokenResponse>(responseBody, JsonOptions);
            if (tokenResponse is null || string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
                throw new PayPalGatewayException("PayPal did not return a valid OAuth access token.");

            tokenCache.SetToken(tokenResponse.AccessToken, tokenResponse.ExpiresIn);
            return tokenResponse.AccessToken;
        }
        finally
        {
            tokenCache.Lock.Release();
        }
    }

    private Uri BuildUri(string relativePath)
    {
        var baseUrl = ResolveBaseUrl();
        var normalizedBase = baseUrl.TrimEnd('/') + "/";
        return new Uri(new Uri(normalizedBase, UriKind.Absolute), relativePath);
    }

    private string ResolveBaseUrl()
    {
        var configured = Environment.ExpandEnvironmentVariables(options.Value.BaseUrl ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(configured) || configured.StartsWith('%'))
            configured = Environment.GetEnvironmentVariable("PAYPAL_BASE_URL")?.Trim() ?? string.Empty;

        return string.IsNullOrWhiteSpace(configured) ? DefaultSandboxBaseUrl : configured;
    }

    private (string ClientId, string ClientSecret) ResolveCredentials()
    {
        var clientId = Environment.ExpandEnvironmentVariables(options.Value.ClientId ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(clientId) ||
            clientId.Equals(ClientIdPlaceholder, StringComparison.OrdinalIgnoreCase) ||
            clientId.StartsWith('%'))
        {
            clientId = Environment.GetEnvironmentVariable("PAYPAL_CLIENT_ID")?.Trim() ?? string.Empty;
        }

        var clientSecret = Environment.ExpandEnvironmentVariables(options.Value.ClientSecret ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(clientSecret) ||
            clientSecret.Equals(ClientSecretPlaceholder, StringComparison.OrdinalIgnoreCase) ||
            clientSecret.StartsWith('%'))
        {
            clientSecret = Environment.GetEnvironmentVariable("PAYPAL_CLIENT_SECRET")?.Trim() ?? string.Empty;
        }

        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
        {
            throw new PayPalGatewayException(
                "PayPal ClientId and ClientSecret are not configured. Set PayPal:ClientId and PayPal:ClientSecret.");
        }

        return (clientId, clientSecret);
    }

    private static string? ExtractPayPalError(string responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
            return null;

        try
        {
            using var document = JsonDocument.Parse(responseBody);
            var root = document.RootElement;

            var description = root.TryGetProperty("error_description", out var errDesc)
                ? errDesc.GetString()
                : null;
            if (!string.IsNullOrWhiteSpace(description))
                return description;

            var message = root.TryGetProperty("message", out var msgProp)
                ? msgProp.GetString()
                : null;

            if (root.TryGetProperty("details", out var detailsProp) &&
                detailsProp.ValueKind == JsonValueKind.Array)
            {
                foreach (var detail in detailsProp.EnumerateArray())
                {
                    if (detail.TryGetProperty("description", out var detailDesc) &&
                        !string.IsNullOrWhiteSpace(detailDesc.GetString()))
                    {
                        return detailDesc.GetString();
                    }
                    if (detail.TryGetProperty("issue", out var issueProp) &&
                        !string.IsNullOrWhiteSpace(issueProp.GetString()))
                    {
                        return $"{issueProp.GetString()}: {message}".TrimEnd(':', ' ');
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(message))
                return message;

            if (root.TryGetProperty("name", out var nameProp))
                return nameProp.GetString();
        }
        catch (JsonException)
        {
            // Ignore non-JSON error payloads
        }

        return null;
    }

    private sealed record PayPalOAuthTokenResponse(
        [property: JsonPropertyName("access_token")] string? AccessToken,
        [property: JsonPropertyName("token_type")] string? TokenType,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);

    private sealed record PayPalCreateOrderRequest(
        [property: JsonPropertyName("intent")] string Intent,
        [property: JsonPropertyName("purchase_units")] IReadOnlyList<PayPalPurchaseUnitRequest> PurchaseUnits);

    private sealed record PayPalPurchaseUnitRequest(
        [property: JsonPropertyName("reference_id")] string ReferenceId,
        [property: JsonPropertyName("custom_id")] string CustomId,
        [property: JsonPropertyName("description")] string Description,
        [property: JsonPropertyName("amount")] PayPalAmountRequest Amount);

    private sealed record PayPalAmountRequest(
        [property: JsonPropertyName("currency_code")] string CurrencyCode,
        [property: JsonPropertyName("value")] string Value);

    private sealed record PayPalCreateOrderResponse(
        [property: JsonPropertyName("id")] string? Id,
        [property: JsonPropertyName("status")] string? Status);

    private sealed record PayPalCaptureOrderResponse(
        [property: JsonPropertyName("id")] string? Id,
        [property: JsonPropertyName("status")] string? Status,
        [property: JsonPropertyName("purchase_units")] IReadOnlyList<PayPalCapturePurchaseUnit>? PurchaseUnits);

    private sealed record PayPalCapturePurchaseUnit(
        [property: JsonPropertyName("payments")] PayPalCapturePayments? Payments);

    private sealed record PayPalCapturePayments(
        [property: JsonPropertyName("captures")] IReadOnlyList<PayPalCaptureItem>? Captures);

    private sealed record PayPalCaptureItem(
        [property: JsonPropertyName("id")] string? Id,
        [property: JsonPropertyName("status")] string? Status);
}
