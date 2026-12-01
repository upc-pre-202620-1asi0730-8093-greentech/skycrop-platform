using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Transform;

public static class PaymentResourceFromEntityAssembler
{
    public static PaymentResource ToResourceFromEntity(Payment payment) =>
        new(
            payment.Id,
            payment.UserId,
            payment.SubscriptionId,
            payment.PlanId,
            payment.Amount,
            payment.Currency,
            payment.Status.ToString().ToUpperInvariant(),
            payment.Provider,
            payment.ExternalOrderId,
            payment.ExternalCaptureId,
            payment.CreatedAt);
}
