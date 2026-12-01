namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

public sealed record SubscriptionPlanResource(
    int Id,
    string Name,
    decimal Price,
    string Currency,
    IReadOnlyList<string> Features);
