using System.Net.Mime;
using System.Security.Claims;
using GreenTech.SkyCrop.Platform.IAM.Application.QueryServices;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest;

[ApiController]
[Authorize]
[Route("api/v1/users")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Users")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public sealed class UsersController(IUserQueryService userQueryService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get all users")]
    [EndpointDescription("Returns registered users, optionally filtered by email address.")]
    [ProducesResponseType(typeof(IEnumerable<UserResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? email,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            var matched = await userQueryService.Handle(new GetUserByEmailQuery(email), cancellationToken);
            var list = matched is null
                ? Array.Empty<UserResource>()
                : [UserResourceFromEntityAssembler.ToResourceFromEntity(matched)];
            return Ok(list);
        }

        var users = await userQueryService.Handle(new GetAllUsersQuery(), cancellationToken);
        return Ok(users.Select(UserResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int:min(1)}")]
    [EndpointSummary("Get user by ID")]
    [EndpointDescription("Returns a user by its unique identifier.")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var user = await userQueryService.Handle(new GetUserByIdQuery(id), cancellationToken);
        return user is null
            ? IamActionResultAssembler.ToProblem(this, IamErrors.UserNotFound)
            : Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user));
    }

    [HttpGet("me")]
    [EndpointSummary("Get current authenticated user")]
    [EndpointDescription("Returns the user profile associated with the current JWT Bearer token.")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var userId) || userId <= 0)
            return IamActionResultAssembler.ToProblem(this, IamErrors.InvalidCredentials);

        var user = await userQueryService.Handle(new GetUserByIdQuery(userId), cancellationToken);
        return user is null
            ? IamActionResultAssembler.ToProblem(this, IamErrors.UserNotFound)
            : Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user));
    }
}
