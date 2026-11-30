using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GreenTech.SkyCrop.Platform.Drones.Interfaces.Rest.Resources;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ReplaceDroneResource(
    [Required, StringLength(120)] string Name,
    [Required, StringLength(120)] string Model,
    [Required, StringLength(120)] string SerialNumber,
    [Required, StringLength(120)] string Camera,
    [Required] decimal? AutonomyMinutes,
    [Required] decimal? Battery,
    string? ImageUrl = null,
    string? Status = null);