using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Transform;

public static class SignInCommandFromResourceAssembler
{
    public static SignInCommand ToCommandFromResource(SignInResource resource) =>
        new(resource.Email, resource.Password);
}
