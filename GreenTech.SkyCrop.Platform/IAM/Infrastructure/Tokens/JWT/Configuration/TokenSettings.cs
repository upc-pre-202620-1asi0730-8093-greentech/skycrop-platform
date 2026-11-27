namespace GreenTech.SkyCrop.Platform.IAM.Infrastructure.Tokens.JWT.Configuration;

public sealed class TokenSettings
{
    public const string SectionName = "TokenSettings";
    public string Secret { get; set; } = string.Empty;
    public int ExpirationHours { get; set; } = 8;
}
