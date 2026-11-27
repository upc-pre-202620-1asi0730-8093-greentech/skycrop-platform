using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;

namespace GreenTech.SkyCrop.Platform.IAM.Application.OutboundServices;

public interface ITokenService
{
    string GenerateToken(User user);
    int? ValidateToken(string token);
}
