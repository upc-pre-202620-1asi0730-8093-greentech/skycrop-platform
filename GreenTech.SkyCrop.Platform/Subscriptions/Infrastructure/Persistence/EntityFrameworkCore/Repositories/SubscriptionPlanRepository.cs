using GreenTech.SkyCrop.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GreenTech.SkyCrop.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public sealed class SubscriptionPlanRepository(AppDbContext context)
    : BaseRepository<SubscriptionPlan>(context), ISubscriptionPlanRepository
{
    public async Task<IReadOnlyList<SubscriptionPlan>> ListAllOrderedAsNoTrackingAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<SubscriptionPlan>()
            .AsNoTracking()
            .OrderBy(plan => plan.Id)
            .ToListAsync(cancellationToken);
    }
}
