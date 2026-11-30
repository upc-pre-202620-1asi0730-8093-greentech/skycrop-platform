namespace GreenTech.SkyCrop.Platform.Crops.Domain.Model.Commands;

public record UpdateCropCommand(
    int CropId,
    string? Name = null,
    string? Variety = null,
    decimal? PlantedAreaHectares = null,
    string? SowingMethod = null,
    string? IrrigationType = null,
    string? SoilType = null,
    string? Notes = null,
    string? ImageUrl = null,
    string? GrowthStage = null,
    decimal? IdealHumidityMin = null,
    decimal? IdealHumidityMax = null,
    int? PlotId = null);