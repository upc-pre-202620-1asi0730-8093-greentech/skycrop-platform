namespace GreenTech.SkyCrop.Platform.Crops.Domain.Model.Commands;

public record ChangeCropProgressCommand(int CropId, string? GrowthStage = null, string? Status = null);