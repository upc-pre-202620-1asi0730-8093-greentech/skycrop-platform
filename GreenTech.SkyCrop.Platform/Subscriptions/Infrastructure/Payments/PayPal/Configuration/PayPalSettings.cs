namespace GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Payments.PayPal.Configuration;

public sealed class PayPalSettings
{
    public const string SectionName = "PayPal";

    public string BaseUrl { get; set; } = "https://api-m.sandbox.paypal.com";
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
}
