using System.ComponentModel.DataAnnotations;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Resources;

public sealed record SignUpResource(
    [Required] [MaxLength(120)] string Name,
    [Required] [EmailAddress] [MaxLength(254)] string Email,
    [Required] [MinLength(8)] [MaxLength(128)] string Password);
