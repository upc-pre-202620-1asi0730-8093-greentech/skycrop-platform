using System.ComponentModel.DataAnnotations;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Resources;

public sealed record CreatePayPalOrderResource(
    [Required] [Range(1, int.MaxValue)] int PlanId);
