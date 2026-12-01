using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Transform;

public static class UserResourceFromEntityAssembler
{
    public static UserResource ToResourceFromEntity(User entity) =>
        new(entity.Id, entity.Name, entity.Email);
}
