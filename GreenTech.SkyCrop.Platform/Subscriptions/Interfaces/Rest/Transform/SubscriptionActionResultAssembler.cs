using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Errors;
using Microsoft.AspNetCore.Mvc;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Interfaces.Rest.Transform;

public static class SubscriptionActionResultAssembler
{
    public static IActionResult ToProblem(ControllerBase controller, Error error)
    {
        var statusCode = error.Code switch
        {
            SubscriptionErrors.PayPalCaptureFailedCode => StatusCodes.Status422UnprocessableEntity,
            SubscriptionErrors.PayPalOrderCreationFailedCode => StatusCodes.Status502BadGateway,
            _ => error.Type switch
            {
                EErrorType.Validation => StatusCodes.Status400BadRequest,
                EErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                EErrorType.Forbidden => StatusCodes.Status403Forbidden,
                EErrorType.NotFound => StatusCodes.Status404NotFound,
                EErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            }
        };

        return controller.Problem(
            statusCode: statusCode,
            title: error.Code,
            detail: error.Message);
    }
}
