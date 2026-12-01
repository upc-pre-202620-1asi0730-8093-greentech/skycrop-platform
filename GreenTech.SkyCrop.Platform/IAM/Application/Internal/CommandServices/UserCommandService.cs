using GreenTech.SkyCrop.Platform.IAM.Application.CommandServices;
using GreenTech.SkyCrop.Platform.IAM.Application.OutboundServices;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.ValueObjects;
using GreenTech.SkyCrop.Platform.IAM.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Shared.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.IAM.Application.Internal.CommandServices;

public sealed class UserCommandService(
    IUserRepository userRepository,
    IHashingService hashingService,
    ITokenService tokenService,
    IUnitOfWork unitOfWork) : IUserCommandService
{
    private const int MinPasswordLength = 8;
    private const int MaxPasswordLength = 128;

    public async Task<Result<(User User, string Token)>> Handle(
        SignUpCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Password) ||
            command.Password.Length < MinPasswordLength ||
            command.Password.Length > MaxPasswordLength)
        {
            return Result<(User User, string Token)>.Failure(
                IamErrors.InvalidData($"Password must be between {MinPasswordLength} and {MaxPasswordLength} characters."));
        }

        EmailAddress email;
        try
        {
            email = new EmailAddress(command.Email);
        }
        catch (ArgumentException ex)
        {
            return Result<(User User, string Token)>.Failure(IamErrors.InvalidData(ex.Message));
        }

        if (await userRepository.ExistsByEmailAsync(email.Value, cancellationToken))
            return Result<(User User, string Token)>.Failure(IamErrors.DuplicateEmail);

        User user;
        try
        {
            var passwordHash = hashingService.HashPassword(command.Password);
            user = new User(command.Name, email.Value, passwordHash);
        }
        catch (ArgumentException ex)
        {
            return Result<(User User, string Token)>.Failure(IamErrors.InvalidData(ex.Message));
        }

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        var token = tokenService.GenerateToken(user);
        return Result<(User User, string Token)>.Success((user, token));
    }

    public async Task<Result<(User User, string Token)>> Handle(
        SignInCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrEmpty(command.Password))
            return Result<(User User, string Token)>.Failure(IamErrors.InvalidCredentials);

        EmailAddress email;
        try
        {
            email = new EmailAddress(command.Email);
        }
        catch (ArgumentException)
        {
            return Result<(User User, string Token)>.Failure(IamErrors.InvalidCredentials);
        }

        var user = await userRepository.FindByEmailAsync(email.Value, cancellationToken);
        if (user is null || !hashingService.VerifyPassword(command.Password, user.PasswordHash))
            return Result<(User User, string Token)>.Failure(IamErrors.InvalidCredentials);

        var token = tokenService.GenerateToken(user);
        return Result<(User User, string Token)>.Success((user, token));
    }
}
