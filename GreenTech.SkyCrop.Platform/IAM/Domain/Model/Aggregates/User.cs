using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Events;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.ValueObjects;
using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Entities;

namespace GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;

/// <summary>
///     Represents an authenticated SkyCrop platform user account.
/// </summary>
public sealed class User : AggregateRoot, IAuditableEntity
{
    public const int NameMaxLength = 120;
    public const int EmailMaxLength = EmailAddress.MaxLength;
    public const int PasswordHashMaxLength = 255;

    private User() { }

    public User(string name, string email, string passwordHash)
    {
        Name = ValidateName(name);
        Email = new EmailAddress(email).Value;
        PasswordHash = ValidatePasswordHash(passwordHash);

        AddDomainEvent(() => new UserRegisteredEvent(Id, Email));
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public void UpdateName(string name)
    {
        Name = ValidateName(name);
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        PasswordHash = ValidatePasswordHash(passwordHash);
    }

    private static string ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A full name is required.", nameof(name));

        var trimmed = name.Trim();
        if (trimmed.Length > NameMaxLength)
            throw new ArgumentException($"Name must be at most {NameMaxLength} characters.", nameof(name));

        return trimmed;
    }

    private static string ValidatePasswordHash(string? passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("A password hash is required.", nameof(passwordHash));

        if (passwordHash.Length > PasswordHashMaxLength)
            throw new ArgumentException("The password hash exceeds the maximum allowed length.", nameof(passwordHash));

        return passwordHash;
    }
}
