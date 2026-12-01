using GreenTech.SkyCrop.Platform.Shared.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;

public interface ISubscriptionRepository : IBaseRepository<Subscription>
{
    Task<IReadOnlyList<Subscription>> FindByUserIdAsNoTrackingAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<Subscription?> FindByIdAndUserIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveSubscriptionAsync(
        int userId,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default);
}
