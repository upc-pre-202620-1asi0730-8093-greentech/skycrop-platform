using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.OutboundServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.ValueObjects;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.Internal.CommandServices;

public sealed class PaymentCommandService(
    ISubscriptionPlanRepository planRepository,
    ISubscriptionRepository subscriptionRepository,
    IPaymentRepository paymentRepository,
    IPayPalGateway payPalGateway,
    ISubscriptionUnitOfWork unitOfWork) : IPaymentCommandService
{
    public async Task<Result<(Subscription Subscription, Payment Payment)>> Handle(
        CreatePayPalOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(command);

        if (command.UserId <= 0)
            return Result<(Subscription Subscription, Payment Payment)>.Failure(SubscriptionErrors.UnauthorizedUser);

        if (command.PlanId <= 0)
            return Result<(Subscription Subscription, Payment Payment)>.Failure(
                SubscriptionErrors.InvalidData("Plan id must be positive."));

        var now = DateTimeOffset.UtcNow;
        if (await subscriptionRepository.HasActiveSubscriptionAsync(command.UserId, now, cancellationToken))
        {
            return Result<(Subscription Subscription, Payment Payment)>.Failure(
                SubscriptionErrors.ActiveSubscriptionAlreadyExists);
        }

        var plan = await planRepository.FindByIdAsNoTrackingAsync(command.PlanId, cancellationToken);
        if (plan is null)
            return Result<(Subscription Subscription, Payment Payment)>.Failure(SubscriptionErrors.PlanNotFound);

        PayPalOrderCreationResult payPalOrder;
        try
        {
            payPalOrder = await payPalGateway.CreateOrderAsync(
                plan.Price,
                plan.Currency,
                referenceId: $"plan-{plan.Id}",
                customId: $"user:{command.UserId};plan:{plan.Id}",
                description: $"SkyCrop {plan.Name} Subscription",
                cancellationToken);
        }
        catch (PayPalGatewayException ex)
        {
            return Result<(Subscription Subscription, Payment Payment)>.Failure(
                SubscriptionErrors.PayPalOrderCreationFailed(ex.Message));
        }

        var subscription = new Subscription(command.UserId, plan.Id, plan.Name);
        Payment payment = null!;

        await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await subscriptionRepository.AddAsync(subscription, ct);
            await unitOfWork.CompleteAsync(ct);

            payment = new Payment(
                command.UserId,
                subscription.Id,
                plan.Id,
                plan.Price,
                plan.Currency,
                payPalOrder.OrderId,
                DateTimeOffset.UtcNow);

            await paymentRepository.AddAsync(payment, ct);
            await unitOfWork.CompleteAsync(ct);
        }, cancellationToken);

        return Result<(Subscription Subscription, Payment Payment)>.Success((subscription, payment));
    }

    public async Task<Result<(Payment Payment, Subscription Subscription)>> Handle(
        CapturePayPalOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(command);

        if (command.UserId <= 0)
            return Result<(Payment Payment, Subscription Subscription)>.Failure(SubscriptionErrors.UnauthorizedUser);

        if (string.IsNullOrWhiteSpace(command.OrderId))
            return Result<(Payment Payment, Subscription Subscription)>.Failure(
                SubscriptionErrors.InvalidData("PayPal order id is required."));

        var orderId = command.OrderId.Trim();
        var payment = await paymentRepository.FindByExternalOrderIdAndUserIdAsync(
            orderId,
            command.UserId,
            cancellationToken);

        if (payment is null)
            return Result<(Payment Payment, Subscription Subscription)>.Failure(SubscriptionErrors.PaymentNotFound);

        var subscription = await subscriptionRepository.FindByIdAndUserIdAsync(
            payment.SubscriptionId,
            command.UserId,
            cancellationToken);

        if (subscription is null)
            return Result<(Payment Payment, Subscription Subscription)>.Failure(SubscriptionErrors.SubscriptionNotFound);

        if (payment.Status == PaymentStatus.Approved)
            return Result<(Payment Payment, Subscription Subscription)>.Success((payment, subscription));

        if (payment.Status != PaymentStatus.Pending)
            return Result<(Payment Payment, Subscription Subscription)>.Failure(SubscriptionErrors.PaymentNotPending);

        PayPalOrderCaptureResult captureResult;
        try
        {
            captureResult = await payPalGateway.CaptureOrderAsync(payment.ExternalOrderId, cancellationToken);
        }
        catch (PayPalGatewayException ex)
        {
            captureResult = new PayPalOrderCaptureResult(false, "FAILED", null, ex.Message);
        }

        var now = DateTimeOffset.UtcNow;

        if (!captureResult.IsCompleted || string.IsNullOrWhiteSpace(captureResult.CaptureId))
        {
            payment.Decline();
            subscription.Cancel(now);
            paymentRepository.Update(payment);
            subscriptionRepository.Update(subscription);
            await unitOfWork.CompleteAsync(cancellationToken);

            var reason = string.IsNullOrWhiteSpace(captureResult.FailureMessage)
                ? $"PayPal order '{payment.ExternalOrderId}' was not completed (status: {captureResult.Status})."
                : captureResult.FailureMessage;

            return Result<(Payment Payment, Subscription Subscription)>.Failure(
                SubscriptionErrors.PayPalCaptureFailed(reason));
        }

        payment.Approve(captureResult.CaptureId);
        subscription.Activate(now);
        paymentRepository.Update(payment);
        subscriptionRepository.Update(subscription);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<(Payment Payment, Subscription Subscription)>.Success((payment, subscription));
    }

    public async Task<Result<(Payment Payment, Subscription Subscription)>> Handle(
        CancelPayPalOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(command);

        if (command.UserId <= 0)
            return Result<(Payment Payment, Subscription Subscription)>.Failure(SubscriptionErrors.UnauthorizedUser);

        if (string.IsNullOrWhiteSpace(command.OrderId))
            return Result<(Payment Payment, Subscription Subscription)>.Failure(
                SubscriptionErrors.InvalidData("PayPal order id is required."));

        var orderId = command.OrderId.Trim();
        var payment = await paymentRepository.FindByExternalOrderIdAndUserIdAsync(
            orderId,
            command.UserId,
            cancellationToken);

        if (payment is null)
            return Result<(Payment Payment, Subscription Subscription)>.Failure(SubscriptionErrors.PaymentNotFound);

        var subscription = await subscriptionRepository.FindByIdAndUserIdAsync(
            payment.SubscriptionId,
            command.UserId,
            cancellationToken);

        if (subscription is null)
            return Result<(Payment Payment, Subscription Subscription)>.Failure(SubscriptionErrors.SubscriptionNotFound);

        if (payment.Status != PaymentStatus.Pending)
            return Result<(Payment Payment, Subscription Subscription)>.Failure(SubscriptionErrors.PaymentNotPending);

        var now = DateTimeOffset.UtcNow;
        payment.Cancel();
        if (subscription.Status == SubscriptionStatus.Pending)
            subscription.Cancel(now);

        paymentRepository.Update(payment);
        subscriptionRepository.Update(subscription);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<(Payment Payment, Subscription Subscription)>.Success((payment, subscription));
    }
}
