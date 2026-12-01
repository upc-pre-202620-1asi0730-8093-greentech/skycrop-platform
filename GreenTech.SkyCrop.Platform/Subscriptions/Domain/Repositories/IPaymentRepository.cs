using GreenTech.SkyCrop.Platform.Shared.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;

public interface IPaymentRepository : IBaseRepository<Payment>
{
    Task<IReadOnlyList<Payment>> FindByUserIdAsNoTrackingAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<Payment?> FindByExternalOrderIdAndUserIdAsync(
        string externalOrderId,
        int userId,
        CancellationToken cancellationToken = default);
}
