using GreenTech.SkyCrop.Platform.IAM.Application.Acl;
using GreenTech.SkyCrop.Platform.IAM.Application.CommandServices;
using GreenTech.SkyCrop.Platform.IAM.Application.Internal.CommandServices;
using GreenTech.SkyCrop.Platform.IAM.Application.Internal.QueryServices;
using GreenTech.SkyCrop.Platform.IAM.Application.OutboundServices;
using GreenTech.SkyCrop.Platform.IAM.Application.QueryServices;
using GreenTech.SkyCrop.Platform.IAM.Domain.Repositories;
using GreenTech.SkyCrop.Platform.IAM.Infrastructure.Hashing.BCrypt.Services;
using GreenTech.SkyCrop.Platform.IAM.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GreenTech.SkyCrop.Platform.IAM.Infrastructure.Pipeline.Middleware.Authentication;
using GreenTech.SkyCrop.Platform.IAM.Infrastructure.Tokens.JWT.Configuration;
using GreenTech.SkyCrop.Platform.IAM.Infrastructure.Tokens.JWT.Services;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Acl;
using Microsoft.AspNetCore.Authentication;

namespace GreenTech.SkyCrop.Platform.IAM.Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddIamContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<TokenSettings>(configuration.GetSection(TokenSettings.SectionName));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserCommandService, UserCommandService>();
        services.AddScoped<IUserQueryService, UserQueryService>();
        services.AddScoped<IHashingService, HashingService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IIamContextFacade, IamContextFacade>();

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtAuthenticationHandler.SchemeName;
                options.DefaultChallengeScheme = JwtAuthenticationHandler.SchemeName;
            })
            .AddScheme<AuthenticationSchemeOptions, JwtAuthenticationHandler>(
                JwtAuthenticationHandler.SchemeName,
                _ => { });

        services.AddAuthorization();

        return services;
    }
}
