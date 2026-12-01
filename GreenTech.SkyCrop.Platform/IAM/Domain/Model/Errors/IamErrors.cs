using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Errors;

namespace GreenTech.SkyCrop.Platform.IAM.Domain.Model.Errors;

public static class IamErrors
{
    public static readonly Error UserNotFound =
        Error.NotFound("IAM.UserNotFound", "The specified user was not found.");

    public static readonly Error DuplicateEmail =
        Error.Conflict("IAM.DuplicateEmail", "An account with this email address already exists.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("IAM.InvalidCredentials", "Invalid email or password.");

    public static Error InvalidData(string message) =>
        Error.Validation("IAM.InvalidData", message);
}
