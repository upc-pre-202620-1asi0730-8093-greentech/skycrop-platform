using GreenTech.SkyCrop.Platform.Shared.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;

public interface ISubscriptionPlanRepository : IBaseRepository<SubscriptionPlan>
{
    Task<IReadOnlyList<SubscriptionPlan>> ListAllOrderedAsNoTrackingAsync(
        CancellationToken cancellationToken = default);
}
