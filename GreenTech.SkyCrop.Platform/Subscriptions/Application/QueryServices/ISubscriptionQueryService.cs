using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Queries;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.QueryServices;

public interface ISubscriptionQueryService
{
    Task<IReadOnlyList<Subscription>> Handle(
        GetSubscriptionsByUserIdQuery query,
        CancellationToken cancellationToken = default);
}
