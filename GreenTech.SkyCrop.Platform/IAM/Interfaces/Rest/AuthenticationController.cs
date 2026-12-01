using System.Net.Mime;
using GreenTech.SkyCrop.Platform.IAM.Application.CommandServices;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest;

[ApiController]
[Route("api/v1/authentication")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Authentication")]
public sealed class AuthenticationController(IUserCommandService userCommandService) : ControllerBase
{
    [HttpPost("sign-up")]
    [AllowAnonymous]
    [EndpointSummary("Register a new user")]
    [EndpointDescription("Creates a new user account and returns the authenticated user resource with a JWT token.")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(AuthenticatedUserResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SignUp(
        [FromBody] SignUpResource resource,
        CancellationToken cancellationToken)
    {
        var command = SignUpCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await userCommandService.Handle(command, cancellationToken);

        return result.Match<IActionResult>(
            authenticated => CreatedAtAction(
                nameof(UsersController.GetById),
                "Users",
                new { id = authenticated.User.Id },
                AuthenticatedUserResourceFromEntityAssembler.ToResourceFromEntity(
                    authenticated.User,
                    authenticated.Token)),
            error => IamActionResultAssembler.ToProblem(this, error));
    }

    [HttpPost("sign-in")]
    [AllowAnonymous]
    [EndpointSummary("Sign in with email and password")]
    [EndpointDescription("Authenticates an existing user and returns a JWT Bearer token.")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(AuthenticatedUserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SignIn(
        [FromBody] SignInResource resource,
        CancellationToken cancellationToken)
    {
        var command = SignInCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await userCommandService.Handle(command, cancellationToken);

        return result.Match<IActionResult>(
            authenticated => Ok(AuthenticatedUserResourceFromEntityAssembler.ToResourceFromEntity(
                authenticated.User,
                authenticated.Token)),
            error => IamActionResultAssembler.ToProblem(this, error));
    }
}
