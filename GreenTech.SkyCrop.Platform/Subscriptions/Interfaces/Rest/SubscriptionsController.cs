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
[Route("api/v1/subscriptions")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscriptions")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public sealed class SubscriptionsController(
    ISubscriptionQueryService subscriptionQueryService,
    ISubscriptionCommandService subscriptionCommandService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get authenticated user subscriptions")]
    [EndpointDescription("Returns all subscriptions belonging to the authenticated user.")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMySubscriptions(CancellationToken cancellationToken)
    {
        if (!TryGetAuthenticatedUserId(out var userId))
            return SubscriptionActionResultAssembler.ToProblem(this, SubscriptionErrors.UnauthorizedUser);

        var subscriptions = await subscriptionQueryService.Handle(
            new GetSubscriptionsByUserIdQuery(userId),
            cancellationToken);

        return Ok(subscriptions.Select(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpPost("{id:int:min(1)}/cancel")]
    [EndpointSummary("Cancel an active subscription")]
    [EndpointDescription("Cancels an active, unexpired subscription owned by the authenticated user.")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        if (!TryGetAuthenticatedUserId(out var userId))
            return SubscriptionActionResultAssembler.ToProblem(this, SubscriptionErrors.UnauthorizedUser);

        var result = await subscriptionCommandService.Handle(
            new CancelSubscriptionCommand(id, userId),
            cancellationToken);

        return result.Match<IActionResult>(
            subscription => Ok(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription)),
            error => SubscriptionActionResultAssembler.ToProblem(this, error));
    }

    private bool TryGetAuthenticatedUserId(out int userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out userId) && userId > 0;
    }
}
