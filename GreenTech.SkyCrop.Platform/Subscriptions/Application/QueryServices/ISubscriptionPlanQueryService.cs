using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Queries;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.QueryServices;

public interface ISubscriptionPlanQueryService
{
    Task<IReadOnlyList<SubscriptionPlan>> Handle(
        GetAllSubscriptionPlansQuery query,
        CancellationToken cancellationToken = default);
}
