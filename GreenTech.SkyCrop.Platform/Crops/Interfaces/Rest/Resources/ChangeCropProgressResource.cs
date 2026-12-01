namespace GreenTech.SkyCrop.Platform.Crops.Interfaces.Rest.Resources;

public sealed record ChangeCropProgressResource(string? GrowthStage = null, string? Status = null);