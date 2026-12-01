namespace GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Payments.PayPal.Services;

public sealed class PayPalTokenCache
{
    private string? _accessToken;
    private DateTimeOffset _expiresAtUtc = DateTimeOffset.MinValue;

    public SemaphoreSlim Lock { get; } = new(1, 1);

    public string? TryGetValidToken()
    {
        if (!string.IsNullOrWhiteSpace(_accessToken) && DateTimeOffset.UtcNow < _expiresAtUtc)
            return _accessToken;

        return null;
    }

    public void SetToken(string accessToken, int expiresInSeconds)
    {
        var safeSeconds = Math.Max(expiresInSeconds - 60, 10);
        _accessToken = accessToken;
        _expiresAtUtc = DateTimeOffset.UtcNow.AddSeconds(safeSeconds);
    }

    public void Invalidate()
    {
        _accessToken = null;
        _expiresAtUtc = DateTimeOffset.MinValue;
    }
}
