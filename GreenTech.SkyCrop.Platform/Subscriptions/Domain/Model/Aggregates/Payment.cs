using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;

public sealed class Payment : AggregateRoot
{
    public const string PayPalProvider = "PAYPAL";
    public const int CurrencyLength = 3;
    public const int ProviderMaxLength = 30;
    public const int ExternalIdMaxLength = 128;

    private Payment() { }

    public Payment(
        int userId,
        int subscriptionId,
        int planId,
        decimal amount,
        string currency,
        string externalOrderId,
        DateTimeOffset createdAt,
        string provider = PayPalProvider)
    {
        if (userId <= 0)
            throw new ArgumentException("User id must be positive.", nameof(userId));
        if (subscriptionId <= 0)
            throw new ArgumentException("Subscription id must be positive.", nameof(subscriptionId));
        if (planId <= 0)
            throw new ArgumentException("Plan id must be positive.", nameof(planId));
        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.", nameof(amount));
        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != CurrencyLength)
            throw new ArgumentException("Currency must be a 3-letter ISO code.", nameof(currency));
        if (string.IsNullOrWhiteSpace(externalOrderId))
            throw new ArgumentException("External order id is required.", nameof(externalOrderId));
        if (string.IsNullOrWhiteSpace(provider))
            throw new ArgumentException("Payment provider is required.", nameof(provider));

        UserId = userId;
        SubscriptionId = subscriptionId;
        PlanId = planId;
        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = currency.Trim().ToUpperInvariant();
        Status = PaymentStatus.Pending;
        Provider = provider.Trim().ToUpperInvariant();
        ExternalOrderId = externalOrderId.Trim();
        CreatedAt = createdAt;
    }

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int SubscriptionId { get; private set; }
    public int PlanId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;
    public PaymentStatus Status { get; private set; }
    public string Provider { get; private set; } = PayPalProvider;
    public string ExternalOrderId { get; private set; } = null!;
    public string? ExternalCaptureId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public void Approve(string externalCaptureId)
    {
        if (string.IsNullOrWhiteSpace(externalCaptureId))
            throw new ArgumentException("External capture id is required.", nameof(externalCaptureId));
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Only a pending payment can be approved.");

        Status = PaymentStatus.Approved;
        ExternalCaptureId = externalCaptureId.Trim();
    }

    public void Decline()
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Only a pending payment can be declined.");

        Status = PaymentStatus.Declined;
    }

    public void Cancel()
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Only a pending payment can be cancelled.");

        Status = PaymentStatus.Cancelled;
    }
}
