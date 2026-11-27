using System.ComponentModel.DataAnnotations;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;

public sealed record SignInResource(
    [Required] [EmailAddress] [MaxLength(254)] string Email,
    [Required] [MaxLength(128)] string Password);
