namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Acl;

/// <summary>
///     Anti-Corruption Layer facade exposing user lookup capabilities to other bounded contexts.
/// </summary>
public interface IIamContextFacade
{
    Task<int> FetchUserIdByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<string> FetchUserEmailByIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<bool> UserExistsAsync(int userId, CancellationToken cancellationToken = default);
}
