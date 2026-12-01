using GreenTech.SkyCrop.Platform.IAM.Application.QueryServices;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.IAM.Interfaces.Acl;

namespace GreenTech.SkyCrop.Platform.IAM.Application.Acl;

public sealed class IamContextFacade(IUserQueryService userQueryService) : IIamContextFacade
{
    public async Task<int> FetchUserIdByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await userQueryService.Handle(new GetUserByEmailQuery(email), cancellationToken);
        return user?.Id ?? 0;
    }

    public async Task<string> FetchUserEmailByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await userQueryService.Handle(new GetUserByIdQuery(userId), cancellationToken);
        return user?.Email ?? string.Empty;
    }

    public async Task<bool> UserExistsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await userQueryService.Handle(new GetUserByIdQuery(userId), cancellationToken);
        return user is not null;
    }
}
