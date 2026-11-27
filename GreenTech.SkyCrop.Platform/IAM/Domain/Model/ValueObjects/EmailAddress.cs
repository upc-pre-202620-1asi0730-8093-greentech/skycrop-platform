using System.Text.RegularExpressions;

namespace GreenTech.SkyCrop.Platform.IAM.Domain.Model.ValueObjects;

/// <summary>
///     Represents a validated, normalized email address.
/// </summary>
public sealed partial record EmailAddress
{
    public const int MaxLength = 254;

    public EmailAddress(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("A valid email address is required.", nameof(value));

        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length > MaxLength || !EmailPattern().IsMatch(normalized))
            throw new ArgumentException("The email address format is invalid.", nameof(value));

        Value = normalized;
    }

    public string Value { get; }

    public override string ToString() => Value;

    [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.Compiled)]
    private static partial Regex EmailPattern();
}
