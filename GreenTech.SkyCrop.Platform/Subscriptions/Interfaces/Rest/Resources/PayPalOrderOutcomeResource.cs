namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

public sealed record PayPalOrderOutcomeResource(
    PaymentResource Payment,
    SubscriptionResource Subscription);
