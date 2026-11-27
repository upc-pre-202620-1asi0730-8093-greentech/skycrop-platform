namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;

public sealed record AuthenticatedUserResource(int Id, string Name, string Email, string Token);
