namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

public sealed record SubscriptionResource(
    int Id,
    int UserId,
    int PlanId,
    string PlanName,
    string Status,
    DateTimeOffset? StartedAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset? CancelledAt);
