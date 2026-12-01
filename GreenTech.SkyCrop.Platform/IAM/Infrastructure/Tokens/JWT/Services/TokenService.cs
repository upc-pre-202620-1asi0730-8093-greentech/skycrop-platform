using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GreenTech.SkyCrop.Platform.IAM.Application.OutboundServices;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.IAM.Infrastructure.Tokens.JWT.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GreenTech.SkyCrop.Platform.IAM.Infrastructure.Tokens.JWT.Services;

public sealed class TokenService(IOptions<TokenSettings> tokenSettings) : ITokenService
{
    private readonly TokenSettings _settings = tokenSettings.Value;

    public string GenerateToken(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var key = GetSigningKey();
        var expirationHours = _settings.ExpirationHours > 0 ? _settings.ExpirationHours : 8;

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Sid, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ]),
            Expires = DateTime.UtcNow.AddHours(expirationHours),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(descriptor);
        return handler.WriteToken(token);
    }

    public int? ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var handler = new JwtSecurityTokenHandler();
        try
        {
            var key = GetSigningKey();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);

            var idClaim = principal.FindFirst(ClaimTypes.Sid)?.Value
                          ?? principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                          ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(idClaim, out var userId) && userId > 0 ? userId : null;
        }
        catch
        {
            return null;
        }
    }

    private SymmetricSecurityKey GetSigningKey()
    {
        var expanded = Environment.ExpandEnvironmentVariables(_settings.Secret ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(expanded))
        {
            var envSecret = Environment.GetEnvironmentVariable("JWT_SECRET")?.Trim();
            if (!string.IsNullOrWhiteSpace(envSecret))
                expanded = envSecret;
        }

        if (string.IsNullOrWhiteSpace(expanded))
            throw new InvalidOperationException("TokenSettings:Secret is not configured.");

        var keyBytes = Encoding.UTF8.GetBytes(expanded);
        if (keyBytes.Length < 32)
            throw new InvalidOperationException("TokenSettings:Secret must be at least 32 bytes for HMAC-SHA256.");

        return new SymmetricSecurityKey(keyBytes);
    }
}
