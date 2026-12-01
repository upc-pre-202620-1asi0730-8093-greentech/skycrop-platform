namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

public sealed record PaymentResource(
    int Id,
    int UserId,
    int SubscriptionId,
    int PlanId,
    decimal Amount,
    string Currency,
    string Status,
    string Provider,
    string ExternalOrderId,
    string? ExternalCaptureId,
    DateTimeOffset CreatedAt);
