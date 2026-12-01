using GreenTech.SkyCrop.Platform.Subscriptions.Application.QueryServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.Internal.QueryServices;

public sealed class SubscriptionPlanQueryService(ISubscriptionPlanRepository repository)
    : ISubscriptionPlanQueryService
{
    public async Task<IReadOnlyList<SubscriptionPlan>> Handle(
        GetAllSubscriptionPlansQuery query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await repository.ListAllOrderedAsNoTrackingAsync(cancellationToken);
    }
}
