using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Queries;

namespace GreenTech.SkyCrop.Platform.IAM.Application.QueryServices;

public interface IUserQueryService
{
    Task<IEnumerable<User>> Handle(GetAllUsersQuery query, CancellationToken cancellationToken = default);
    Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken = default);
    Task<User?> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken = default);
}
