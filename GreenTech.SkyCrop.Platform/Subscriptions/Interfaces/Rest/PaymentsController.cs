using System.Net.Mime;
using System.Security.Claims;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.QueryServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;
using GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest;

[ApiController]
[Authorize]
[Route("api/v1/payments")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Payments")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public sealed class PaymentsController(
    IPaymentQueryService paymentQueryService,
    IPaymentCommandService paymentCommandService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get authenticated user payments")]
    [EndpointDescription("Returns all payment records belonging to the authenticated user.")]
    [ProducesResponseType(typeof(IEnumerable<PaymentResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyPayments(CancellationToken cancellationToken)
    {
        if (!TryGetAuthenticatedUserId(out var userId))
            return SubscriptionActionResultAssembler.ToProblem(this, SubscriptionErrors.UnauthorizedUser);

        var payments = await paymentQueryService.Handle(
            new GetPaymentsByUserIdQuery(userId),
            cancellationToken);

        return Ok(payments.Select(PaymentResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpPost("paypal/orders")]
    [EndpointSummary("Create a PayPal Sandbox order for a subscription plan")]
    [EndpointDescription("Validates that the user has no active subscription, creates a PayPal Sandbox order using the plan price from the database, and persists pending subscription and payment records.")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(PayPalOrderCreatedResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> CreatePayPalOrder(
        [FromBody] CreatePayPalOrderResource resource,
        CancellationToken cancellationToken)
    {
        if (!TryGetAuthenticatedUserId(out var userId))
            return SubscriptionActionResultAssembler.ToProblem(this, SubscriptionErrors.UnauthorizedUser);

        var result = await paymentCommandService.Handle(
            new CreatePayPalOrderCommand(userId, resource.PlanId),
            cancellationToken);

        return result.Match<IActionResult>(
            created => Ok(new PayPalOrderCreatedResource(
                created.Payment.ExternalOrderId,
                created.Subscription.Id,
                created.Payment.Id,
                created.Payment.Amount,
                created.Payment.Currency,
                created.Payment.Status.ToString().ToUpperInvariant())),
            error => SubscriptionActionResultAssembler.ToProblem(this, error));
    }

    [HttpPost("paypal/orders/{orderId}/capture")]
    [EndpointSummary("Capture a PayPal Sandbox order")]
    [EndpointDescription("Captures an approved PayPal Sandbox order, activates the associated subscription for 1 month, and returns the updated payment and subscription.")]
    [ProducesResponseType(typeof(PayPalOrderOutcomeResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CapturePayPalOrder(
        string orderId,
        CancellationToken cancellationToken)
    {
        if (!TryGetAuthenticatedUserId(out var userId))
            return SubscriptionActionResultAssembler.ToProblem(this, SubscriptionErrors.UnauthorizedUser);

        var result = await paymentCommandService.Handle(
            new CapturePayPalOrderCommand(userId, orderId),
            cancellationToken);

        return result.Match<IActionResult>(
            outcome => Ok(new PayPalOrderOutcomeResource(
                PaymentResourceFromEntityAssembler.ToResourceFromEntity(outcome.Payment),
                SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(outcome.Subscription))),
            error => SubscriptionActionResultAssembler.ToProblem(this, error));
    }

    [HttpPost("paypal/orders/{orderId}/cancel")]
    [EndpointSummary("Cancel a pending PayPal Sandbox order")]
    [EndpointDescription("Cancels a pending PayPal order owned by the authenticated user along with its pending subscription.")]
    [ProducesResponseType(typeof(PayPalOrderOutcomeResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelPayPalOrder(
        string orderId,
        CancellationToken cancellationToken)
    {
        if (!TryGetAuthenticatedUserId(out var userId))
            return SubscriptionActionResultAssembler.ToProblem(this, SubscriptionErrors.UnauthorizedUser);

        var result = await paymentCommandService.Handle(
            new CancelPayPalOrderCommand(userId, orderId),
            cancellationToken);

        return result.Match<IActionResult>(
            outcome => Ok(new PayPalOrderOutcomeResource(
                PaymentResourceFromEntityAssembler.ToResourceFromEntity(outcome.Payment),
                SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(outcome.Subscription))),
            error => SubscriptionActionResultAssembler.ToProblem(this, error));
    }

    private bool TryGetAuthenticatedUserId(out int userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out userId) && userId > 0;
    }
}
