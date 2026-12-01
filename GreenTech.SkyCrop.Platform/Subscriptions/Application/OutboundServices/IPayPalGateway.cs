namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.OutboundServices;

public sealed record PayPalOrderCreationResult(string OrderId, string Status);

public sealed record PayPalOrderCaptureResult(
    bool IsCompleted,
    string Status,
    string? CaptureId,
    string? FailureMessage = null);

public sealed class PayPalGatewayException(string message, Exception? innerException = null)
    : Exception(message, innerException);

public interface IPayPalGateway
{
    Task<PayPalOrderCreationResult> CreateOrderAsync(
        decimal amount,
        string currencyCode,
        string referenceId,
        string customId,
        string description,
        CancellationToken cancellationToken = default);

    Task<PayPalOrderCaptureResult> CaptureOrderAsync(
        string orderId,
        CancellationToken cancellationToken = default);
}
