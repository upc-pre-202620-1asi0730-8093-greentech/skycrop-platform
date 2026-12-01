using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Errors;
using Microsoft.AspNetCore.Mvc;

namespace GreenTech.SkyCrop.Platform.IAM.Interfaces.Rest.Transform;

public static class IamActionResultAssembler
{
    public static IActionResult ToProblem(ControllerBase controller, Error error)
    {
        var statusCode = error.Type switch
        {
            EErrorType.Validation => StatusCodes.Status400BadRequest,
            EErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            EErrorType.Forbidden => StatusCodes.Status403Forbidden,
            EErrorType.NotFound => StatusCodes.Status404NotFound,
            EErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return controller.Problem(
            statusCode: statusCode,
            title: error.Code,
            detail: error.Message);
    }
}
