using GreenTech.SkyCrop.Platform.Subscriptions.Application.QueryServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.Internal.QueryServices;

public sealed class PaymentQueryService(IPaymentRepository repository)
    : IPaymentQueryService
{
    public async Task<IReadOnlyList<Payment>> Handle(
        GetPaymentsByUserIdQuery query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await repository.FindByUserIdAsNoTrackingAsync(query.UserId, cancellationToken);
    }
}
