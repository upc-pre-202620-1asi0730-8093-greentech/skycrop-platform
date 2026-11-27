using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Transform;

public static class AuthenticatedUserResourceFromEntityAssembler
{
    public static AuthenticatedUserResource ToResourceFromEntity(User entity, string token) =>
        new(entity.Id, entity.Name, entity.Email, token);
}
