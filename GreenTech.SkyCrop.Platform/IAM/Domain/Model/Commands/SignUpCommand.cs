namespace GreenTech.SkyCrop.Platform.IAM.Domain.Model.Commands;

public sealed record SignUpCommand(string Name, string Email, string Password);
