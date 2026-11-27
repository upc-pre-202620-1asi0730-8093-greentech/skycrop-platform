using System.Security.Claims;
using System.Text.Encodings.Web;
using GreenTech.SkyCrop.Platform.IAM.Application.OutboundServices;
using GreenTech.SkyCrop.Platform.IAM.Application.QueryServices;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Queries;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GreenTech.SkyCrop.Platform.IAM.Infrastructure.Pipeline.Middleware.Authentication;

public sealed class JwtAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ITokenService tokenService,
    IUserQueryService userQueryService,
    IProblemDetailsService problemDetailsService)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Bearer";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authorization = Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authorization) ||
            !authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.NoResult();
        }

        var token = authorization["Bearer ".Length..].Trim();
        if (string.IsNullOrWhiteSpace(token))
            return AuthenticateResult.Fail("Bearer token is missing.");

        var userId = tokenService.ValidateToken(token);
        if (userId is null)
            return AuthenticateResult.Fail("Invalid or expired token.");

        var user = await userQueryService.Handle(new GetUserByIdQuery(userId.Value), Context.RequestAborted);
        if (user is null)
            return AuthenticateResult.Fail("Authenticated user not found.");

        Context.Items["User"] = user;

        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email)
        ];

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.WWWAuthenticate = SchemeName;

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "IAM.Unauthorized",
            Detail = "A valid Bearer token is required to access this resource.",
            Instance = Request.Path
        };

        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = Context,
            ProblemDetails = problem
        });
    }
}
