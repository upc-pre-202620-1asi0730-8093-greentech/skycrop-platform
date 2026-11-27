using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Shared.Application.Model;

namespace GreenTech.SkyCrop.Platform.IAM.Application.CommandServices;

public interface IUserCommandService
{
    Task<Result<(User User, string Token)>> Handle(SignUpCommand command, CancellationToken cancellationToken = default);
    Task<Result<(User User, string Token)>> Handle(SignInCommand command, CancellationToken cancellationToken = default);
}
