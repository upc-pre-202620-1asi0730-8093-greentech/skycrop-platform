using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Events;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;

public sealed class Subscription : AggregateRoot
{
    public const int PlanNameMaxLength = 100;

    private Subscription() { }

    public Subscription(int userId, int planId, string planName)
    {
        if (userId <= 0)
            throw new ArgumentException("User id must be positive.", nameof(userId));
        if (planId <= 0)
            throw new ArgumentException("Plan id must be positive.", nameof(planId));
        if (string.IsNullOrWhiteSpace(planName))
            throw new ArgumentException("Plan name is required.", nameof(planName));

        UserId = userId;
        PlanId = planId;
        PlanName = planName.Trim();
        Status = SubscriptionStatus.Pending;
    }

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int PlanId { get; private set; }
    public string PlanName { get; private set; } = null!;
    public SubscriptionStatus Status { get; private set; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? ExpiresAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }

    public bool IsActiveAt(DateTimeOffset utcNow) =>
        Status == SubscriptionStatus.Active && ExpiresAt.HasValue && ExpiresAt.Value > utcNow;

    public void Activate(DateTimeOffset startedAt)
    {
        if (Status != SubscriptionStatus.Pending)
            throw new InvalidOperationException("Only a pending subscription can be activated.");

        Status = SubscriptionStatus.Active;
        StartedAt = startedAt;
        ExpiresAt = startedAt.AddMonths(1);
        CancelledAt = null;

        AddDomainEvent(() => new SubscriptionActivatedEvent(Id, UserId, PlanId, ExpiresAt.Value));
    }

    public void Cancel(DateTimeOffset cancelledAt)
    {
        if (Status == SubscriptionStatus.Cancelled)
            return;

        Status = SubscriptionStatus.Cancelled;
        CancelledAt = cancelledAt;

        AddDomainEvent(() => new SubscriptionCancelledEvent(Id, UserId, PlanId, cancelledAt));
    }
}
