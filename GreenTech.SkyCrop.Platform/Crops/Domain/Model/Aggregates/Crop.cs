using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.ValueObjects;
using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Aggregates;

namespace GreenTech.SkyCrop.Platform.Crops.Domain.Model.Aggregates;

public partial class Crop : AggregateRoot
{
    public const int TextLength = 120;
    public const int UrlLength = 2048;
    public const decimal HectaresArea = 999999999999.999999m;
    public const int Zero = 0;
    public const int DecimalMax = 2;
    public const decimal MaxHumidity = 100;

    private Crop() {}

    public Crop(CreateCropCommand command)
    {
        Name = RequiredText(command.Name, nameof(command.Name), TextLength);
        Variety = RequiredText(command.Variety, nameof(command.Variety), TextLength);
        SowingMethod = RequiredText(command.SowingMethod, nameof(command.SowingMethod), TextLength);
        IrrigationType = RequiredText(command.IrrigationType, nameof(command.IrrigationType), TextLength);
        SoilType = RequiredText(command.SoilType, nameof(command.SoilType), TextLength);
        Notes = RequiredText(command.Notes, nameof(command.Notes), TextLength);
        ImageURl = RequiredText(command.ImageUrl, nameof(command.ImageUrl), UrlLength);
        GrowthStage = RequiredText(command.GrowthStage, nameof(command.GrowthStage), TextLength);

        ValidatePlantedArea(command.PlantedAreaHectares);
        PlantedAreaHectares = command.PlantedAreaHectares;

        ValidatePlantingDate(command.PlantingDate);
        PlantingDate = command.PlantingDate;

        ValidateHumidity(command.IdealHumidityMin, nameof(command.IdealHumidityMin), "Ideal Minimum Humidity");
        ValidateHumidity(command.IdealHumidityMax, nameof(command.IdealHumidityMax), "Ideal Maximum Humidity");
        ValidateHumidityRange(command.IdealHumidityMin, command.IdealHumidityMax);
        IdealHumidityMin = command.IdealHumidityMin;
        IdealHumidityMax = command.IdealHumidityMax;

        PlotId = ValidatePlotId(command.PlotId);
    }

    public CropId Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Variety { get; private set; } = null!;
    public DateOnly PlantingDate { get; private set; }
    public DateOnly ExpectedHarvest { get; private set; }
    public CropStatus Status { get; private set; } = CropStatus.Active;
    public decimal PlantedAreaHectares { get; private set; }
    public string SowingMethod { get; private set; } = null!;
    public string IrrigationType { get; private set; } = null!;
    public string SoilType { get; private set; } = null!;
    public string Notes { get; private set; } = null!;
    public string ImageURl { get; private set; } = null!;
    public string GrowthStage { get; private set; } = null!;
    public decimal IdealHumidityMin { get; private set; }
    public decimal IdealHumidityMax { get; private set; }

    // Logical reference to a plot of the Plots context (no foreign key). Optional.
    public int? PlotId { get; private set; }

    // Partial update: null means "keep the current value". PlantingDate is not editable.
    public void Update(UpdateCropCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        // Build the full proposed state without touching the aggregate yet.
        var name = TextOrCurrent(command.Name, Name, nameof(command.Name), TextLength);
        var variety = TextOrCurrent(command.Variety, Variety, nameof(command.Variety), TextLength);
        var sowingMethod = TextOrCurrent(command.SowingMethod, SowingMethod, nameof(command.SowingMethod), TextLength);
        var irrigationType = TextOrCurrent(command.IrrigationType, IrrigationType, nameof(command.IrrigationType), TextLength);
        var soilType = TextOrCurrent(command.SoilType, SoilType, nameof(command.SoilType), TextLength);
        var notes = TextOrCurrent(command.Notes, Notes, nameof(command.Notes), TextLength);
        var imageUrl = TextOrCurrent(command.ImageUrl, ImageURl, nameof(command.ImageUrl), UrlLength);
        var growthStage = TextOrCurrent(command.GrowthStage, GrowthStage, nameof(command.GrowthStage), TextLength);

        var area = command.PlantedAreaHectares ?? PlantedAreaHectares;
        var humidityMin = command.IdealHumidityMin ?? IdealHumidityMin;
        var humidityMax = command.IdealHumidityMax ?? IdealHumidityMax;
        var plotId = command.PlotId is null ? PlotId : ValidatePlotId(command.PlotId);

        // Validate the combined state, so min/max are checked against stored values too.
        ValidatePlantedArea(area);
        ValidateHumidity(humidityMin, nameof(command.IdealHumidityMin), "Ideal Minimum Humidity");
        ValidateHumidity(humidityMax, nameof(command.IdealHumidityMax), "Ideal Maximum Humidity");
        ValidateHumidityRange(humidityMin, humidityMax);

        // Everything is valid: mutate all at once.
        Name = name;
        Variety = variety;
        SowingMethod = sowingMethod;
        IrrigationType = irrigationType;
        SoilType = soilType;
        Notes = notes;
        ImageURl = imageUrl;
        GrowthStage = growthStage;
        PlantedAreaHectares = area;
        IdealHumidityMin = humidityMin;
        IdealHumidityMax = humidityMax;
        PlotId = plotId;
    }

    // Moves the crop through its life cycle. The status can only advance:
    // Active -> In_Progress -> Completed. Repeating the current status is accepted.
    public void ChangeProgress(ChangeCropProgressCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        // Validate everything first so the aggregate is never left half-updated.
        var growthStage = TextOrCurrent(command.GrowthStage, GrowthStage, nameof(command.GrowthStage), TextLength);
        var status = command.Status is null ? Status : ParseStatus(command.Status);
        if (status < Status)
            throw new CropStateException($"A crop cannot move back from {Status} to {status}.");

        GrowthStage = growthStage;
        Status = status;
    }

    private static CropStatus ParseStatus(string value)
    {
        // Compare by name so numeric strings such as "5" are not accepted by Enum.Parse.
        var name = Enum.GetNames<CropStatus>().FirstOrDefault(candidate =>
            string.Equals(candidate, value.Trim(), StringComparison.OrdinalIgnoreCase));
        if (name is null)
            throw new ArgumentException(
                $"Status must be one of: {string.Join(", ", Enum.GetNames<CropStatus>())}.", nameof(value));
        return Enum.Parse<CropStatus>(name);
    }

    private static int? ValidatePlotId(int? plotId)
    {
        if (plotId is <= 0)
            throw new ArgumentException("A positive plot identifier is required.", nameof(plotId));
        return plotId;
    }

    private static string RequiredText(string? value, string field, int maxLength)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, field);
        var text = value.Trim();
        if (text.Length > maxLength)
            throw new ArgumentException($"Use at most {maxLength} characters.", field);
        return text;
    }

    private static string TextOrCurrent(string? proposed, string current, string field, int maxLength) =>
        proposed is null ? current : RequiredText(proposed, field, maxLength);

    private static void ValidatePlantedArea(decimal area)
    {
        if (area <= Zero || area > HectaresArea || decimal.Round(area, DecimalMax) != area)
            throw new ArgumentException(
                "Area must be positive, fit in decimal(18,6), and have at most six decimal places.",
                nameof(area));
    }

    private static void ValidatePlantingDate(DateOnly plantingDate)
    {
        if (plantingDate == default)
            throw new ArgumentException("A planting date is required.", nameof(plantingDate));
    }

    private static void ValidateHumidity(decimal value, string field, string label)
    {
        if (value < Zero || value > MaxHumidity)
            throw new ArgumentException($"{label} must be positive and not exceed 100", field);
    }

    private static void ValidateHumidityRange(decimal min, decimal max)
    {
        if (min > max)
            throw new ArgumentException("Ideal Minimum Humidity cannot be greater than Ideal Maximum Humidity.");
    }
}