using GreenTech.SkyCrop.Platform.IAM.Application.QueryServices;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.ValueObjects;
using GreenTech.SkyCrop.Platform.IAM.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.IAM.Application.Internal.QueryServices;

public sealed class UserQueryService(IUserRepository userRepository) : IUserQueryService
{
    public async Task<IEnumerable<User>> Handle(
        GetAllUsersQuery query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(query);
        return await userRepository.ListAsNoTrackingAsync(cancellationToken);
    }

    public async Task<User?> Handle(
        GetUserByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(query);
        return query.Id <= 0 ? null : await userRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }

    public async Task<User?> Handle(
        GetUserByEmailQuery query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(query);

        try
        {
            var normalized = new EmailAddress(query.Email).Value;
            return await userRepository.FindByEmailAsync(normalized, cancellationToken);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
