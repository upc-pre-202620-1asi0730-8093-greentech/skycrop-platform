using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Transform;

public static class SubscriptionPlanResourceFromEntityAssembler
{
    public static SubscriptionPlanResource ToResourceFromEntity(SubscriptionPlan plan) =>
        new(
            plan.Id,
            plan.Name,
            plan.Price,
            plan.Currency,
            plan.Features.AsReadOnly());
}
