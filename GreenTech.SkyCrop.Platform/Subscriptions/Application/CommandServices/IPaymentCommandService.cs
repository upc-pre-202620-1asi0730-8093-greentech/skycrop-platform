using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Commands;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.CommandServices;

public interface IPaymentCommandService
{
    Task<Result<(Subscription Subscription, Payment Payment)>> Handle(
        CreatePayPalOrderCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<(Payment Payment, Subscription Subscription)>> Handle(
        CapturePayPalOrderCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<(Payment Payment, Subscription Subscription)>> Handle(
        CancelPayPalOrderCommand command,
        CancellationToken cancellationToken = default);
}
