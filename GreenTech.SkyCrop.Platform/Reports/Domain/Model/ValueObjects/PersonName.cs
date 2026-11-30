namespace GreenTech.SkyCrop.Platform.Reports.Domain.Model.ValueObjects;

/// <summary>
/// The name of a person
/// </summary>
public record PersonName
{
    public const int MaxLength = 150;

    public string Name { get; }
    
    public PersonName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var text = name.Trim();
        if (text.Length > MaxLength)
            throw new ArgumentException($"Use at most {MaxLength} characters.", nameof(name));
        Name = text;
    }
};