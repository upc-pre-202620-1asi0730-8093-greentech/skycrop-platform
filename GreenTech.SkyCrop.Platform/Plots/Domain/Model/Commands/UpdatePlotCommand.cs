namespace GreenTech.SkyCrop.Platform.Plots.Domain.Model.Commands;

/// <summary>Partial update: only the supplied (non-null) fields are changed.</summary>
public sealed record UpdatePlotCommand(
    int PlotId,
    string? Name = null,
    string? PersonInCharge = null,
    string? CropType = null,
    string? SoilType = null,
    DateOnly? SowingDate = null,
    decimal? AreaHectares = null,
    string? Location = null,
    double? Latitude = null,
    double? Longitude = null,
    string? ImageUrl = null,
    string? Status = null);