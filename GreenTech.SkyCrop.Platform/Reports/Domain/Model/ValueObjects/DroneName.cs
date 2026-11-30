namespace GreenTech.SkyCrop.Platform.Reports.Domain.Model.ValueObjects;

/// <summary>
/// The name of the drone
/// </summary>
public record DroneName
{
    public const int MaxLength = 100;

    public string Name { get; }
    
    public DroneName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var text = name.Trim();
        if (text.Length > MaxLength)
            throw new ArgumentException($"Use at most {MaxLength} characters.", nameof(name));
        Name = text;
    }
};