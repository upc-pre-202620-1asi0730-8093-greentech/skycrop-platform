using GreenTech.SkyCrop.Platform.Subscriptions.Application.QueryServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.Internal.QueryServices;

public sealed class SubscriptionQueryService(ISubscriptionRepository repository)
    : ISubscriptionQueryService
{
    public async Task<IReadOnlyList<Subscription>> Handle(
        GetSubscriptionsByUserIdQuery query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await repository.FindByUserIdAsNoTrackingAsync(query.UserId, cancellationToken);
    }
}
