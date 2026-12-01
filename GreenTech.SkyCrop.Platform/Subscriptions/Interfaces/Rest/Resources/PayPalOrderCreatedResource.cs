namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

public sealed record PayPalOrderCreatedResource(
    string OrderId,
    int SubscriptionId,
    int PaymentId,
    decimal Amount,
    string Currency,
    string Status);
