using GreenTech.SkyCrop.Platform.IAM.Application.OutboundServices;

namespace GreenTech.SkyCrop.Platform.IAM.Infrastructure.Hashing.BCrypt.Services;

public sealed class HashingService : IHashingService
{
    public string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        return global::BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(passwordHash))
            return false;

        try
        {
            return global::BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
        catch
        {
            return false;
        }
    }
}
