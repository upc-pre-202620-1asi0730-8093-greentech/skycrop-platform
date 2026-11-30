namespace GreenTech.SkyCrop.Platform.Plots.Interfaces.Rest.Resources;

public sealed record UpdatePlotResource(
    string? Name = null, string? PersonInCharge = null, string? CropType = null, string? SoilType = null,
    DateOnly? SowingDate = null, decimal? AreaHectares = null, string? Location = null,
    double? Latitude = null, double? Longitude = null, string? ImageUrl = null, string? Status = null);