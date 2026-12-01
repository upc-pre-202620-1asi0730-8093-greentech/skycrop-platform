using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Application.Internal.CommandServices;

public sealed class SubscriptionCommandService(
    ISubscriptionRepository subscriptionRepository,
    ISubscriptionUnitOfWork unitOfWork) : ISubscriptionCommandService
{
    public async Task<Result<Subscription>> Handle(
        CancelSubscriptionCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(command);

        if (command.UserId <= 0)
            return Result<Subscription>.Failure(SubscriptionErrors.UnauthorizedUser);

        if (command.SubscriptionId <= 0)
            return Result<Subscription>.Failure(SubscriptionErrors.InvalidData("Subscription id must be positive."));

        var subscription = await subscriptionRepository.FindByIdAndUserIdAsync(
            command.SubscriptionId,
            command.UserId,
            cancellationToken);

        if (subscription is null)
            return Result<Subscription>.Failure(SubscriptionErrors.SubscriptionNotFound);

        var now = DateTimeOffset.UtcNow;
        if (!subscription.IsActiveAt(now))
            return Result<Subscription>.Failure(SubscriptionErrors.SubscriptionNotActive);

        subscription.Cancel(now);
        subscriptionRepository.Update(subscription);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Subscription>.Success(subscription);
    }
}
