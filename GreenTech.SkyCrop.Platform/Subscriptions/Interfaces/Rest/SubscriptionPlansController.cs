using System.Net.Mime;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.QueryServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;
using GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest;

[ApiController]
[AllowAnonymous]
[Route("api/v1/subscription-plans")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscription Plans")]
public sealed class SubscriptionPlansController(ISubscriptionPlanQueryService planQueryService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get available subscription plans")]
    [EndpointDescription("Returns all available SkyCrop subscription plans with USD pricing and included features.")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionPlanResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var plans = await planQueryService.Handle(new GetAllSubscriptionPlansQuery(), cancellationToken);
        return Ok(plans.Select(SubscriptionPlanResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
