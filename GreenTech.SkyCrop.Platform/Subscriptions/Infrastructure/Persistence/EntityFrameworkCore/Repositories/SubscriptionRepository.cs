using GreenTech.SkyCrop.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GreenTech.SkyCrop.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.ValueObjects;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public sealed class SubscriptionRepository(AppDbContext context)
    : BaseRepository<Subscription>(context), ISubscriptionRepository
{
    public async Task<IReadOnlyList<Subscription>> FindByUserIdAsNoTrackingAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Subscription>()
            .AsNoTracking()
            .Where(subscription => subscription.UserId == userId)
            .OrderByDescending(subscription => subscription.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Subscription?> FindByIdAndUserIdAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Subscription>()
            .FirstOrDefaultAsync(
                subscription => subscription.Id == id && subscription.UserId == userId,
                cancellationToken);
    }

    public async Task<bool> HasActiveSubscriptionAsync(
        int userId,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Subscription>()
            .AsNoTracking()
            .AnyAsync(
                subscription => subscription.UserId == userId &&
                                subscription.Status == SubscriptionStatus.Active &&
                                (!subscription.ExpiresAt.HasValue || subscription.ExpiresAt.Value > utcNow),
                cancellationToken);
    }
}
