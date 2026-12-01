using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Transform;

public static class SubscriptionResourceFromEntityAssembler
{
    public static SubscriptionResource ToResourceFromEntity(Subscription subscription) =>
        new(
            subscription.Id,
            subscription.UserId,
            subscription.PlanId,
            subscription.PlanName,
            subscription.Status.ToString().ToUpperInvariant(),
            subscription.StartedAt,
            subscription.ExpiresAt,
            subscription.CancelledAt);
}
