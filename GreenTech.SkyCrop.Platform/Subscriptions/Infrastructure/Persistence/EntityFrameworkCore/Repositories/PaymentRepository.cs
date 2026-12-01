using GreenTech.SkyCrop.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GreenTech.SkyCrop.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public sealed class PaymentRepository(AppDbContext context)
    : BaseRepository<Payment>(context), IPaymentRepository
{
    public async Task<IReadOnlyList<Payment>> FindByUserIdAsNoTrackingAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Payment>()
            .AsNoTracking()
            .Where(payment => payment.UserId == userId)
            .OrderByDescending(payment => payment.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Payment?> FindByExternalOrderIdAndUserIdAsync(
        string externalOrderId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Payment>()
            .FirstOrDefaultAsync(
                payment => payment.ExternalOrderId == externalOrderId && payment.UserId == userId,
                cancellationToken);
    }
}
