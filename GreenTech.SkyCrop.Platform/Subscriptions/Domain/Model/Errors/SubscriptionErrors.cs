using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Errors;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Errors;

public static class SubscriptionErrors
{
    public const string PayPalCaptureFailedCode = "Subscriptions.PayPalCaptureFailed";
    public const string PayPalOrderCreationFailedCode = "Subscriptions.PayPalOrderCreationFailed";

    public static readonly Error PlanNotFound =
        Error.NotFound("Subscriptions.PlanNotFound", "The specified subscription plan was not found.");

    public static readonly Error SubscriptionNotFound =
        Error.NotFound("Subscriptions.SubscriptionNotFound", "The specified subscription was not found.");

    public static readonly Error PaymentNotFound =
        Error.NotFound("Subscriptions.PaymentNotFound", "The specified payment order was not found.");

    public static readonly Error ActiveSubscriptionAlreadyExists =
        Error.Conflict("Subscriptions.ActiveSubscriptionAlreadyExists",
            "The user already has an active subscription.");

    public static readonly Error SubscriptionNotActive =
        Error.Conflict("Subscriptions.SubscriptionNotActive",
            "Only an active, unexpired subscription can be cancelled.");

    public static readonly Error PaymentNotPending =
        Error.Conflict("Subscriptions.PaymentNotPending",
            "Only a pending payment order can be modified in this state.");

    public static readonly Error UnauthorizedUser =
        Error.Unauthorized("Subscriptions.UnauthorizedUser",
            "Authenticated user identity is missing or invalid.");

    public static Error InvalidData(string message) =>
        Error.Validation("Subscriptions.InvalidData", message);

    public static Error PayPalCaptureFailed(string message) =>
        Error.Failure(PayPalCaptureFailedCode, message);

    public static Error PayPalOrderCreationFailed(string message) =>
        Error.Unexpected(PayPalOrderCreationFailedCode, message);
}
