using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Transform;

public static class SignUpCommandFromResourceAssembler
{
    public static SignUpCommand ToCommandFromResource(SignUpResource resource) =>
        new(resource.Name, resource.Email, resource.Password);
}
