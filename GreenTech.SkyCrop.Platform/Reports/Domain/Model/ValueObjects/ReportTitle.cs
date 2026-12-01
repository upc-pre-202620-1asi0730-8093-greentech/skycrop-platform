namespace GreenTech.SkyCrop.Platform.Reports.Domain.Model.ValueObjects;

/// <summary>
/// The title of the report
/// </summary>
public record ReportTitle
{
    public const int MaxLength = 100;

    public string Value { get; }
    
    public ReportTitle(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var text = value.Trim();
        if (text.Length > MaxLength)
            throw new ArgumentException($"Use at most {MaxLength} characters.", nameof(value));
        Value = text;
    }
};