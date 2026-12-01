using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Events;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Events;

public sealed record SubscriptionCancelledEvent(
    int SubscriptionId,
    int UserId,
    int PlanId,
    DateTimeOffset CancelledAt) : IEvent;
