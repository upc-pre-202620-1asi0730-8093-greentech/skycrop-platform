using GreenTech.SkyCrop.Platform.Crops.Domain.Model;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Resources.Errors;
using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ProblemDetailsFactory = GreenTech.SkyCrop.Platform.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

namespace GreenTech.SkyCrop.Platform.Crops.Interfaces.Rest.Transform;

public static class CropActionResultAssembler
{
    private static int ToStatusCodeFromCropsError(CropsError error)
    {
        return error switch
        {
            CropsError.CropNotFound => StatusCodes.Status404NotFound,
            CropsError.CropAlreadyRegistered => StatusCodes.Status409Conflict,
            CropsError.InvalidCropData => StatusCodes.Status400BadRequest,
            CropsError.OperationCancelled => StatusCodes.Status409Conflict,
            CropsError.DatabaseError => StatusCodes.Status500InternalServerError,
            CropsError.InternalServerError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest
        };
    }

    private static int ToStatusCodeFromErrorType(EErrorType type)
    {
        return type switch
        {
            EErrorType.NotFound => StatusCodes.Status404NotFound,
            EErrorType.Conflict => StatusCodes.Status409Conflict,
            EErrorType.Validation => StatusCodes.Status400BadRequest,
            EErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            EErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };
    }

    public static IActionResult ToActionResultFromCropResult(
        ControllerBase controller,
        Result<Crop> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Crop, IActionResult> successAction
    )
    {
        if (result.IsSuccess) return successAction(result.Value!);

        // The services report failures with domain Error values, which carry no CropsError enum:
        // casting a null Enum to CropsError would throw, so the status comes from the error type.
        if (result.Error is not CropsError cropsError)
        {
            var error = result.DomainError;
            return controller.Problem(
                statusCode: ToStatusCodeFromErrorType(error.Type),
                title: error.Code,
                detail: error.Message);
        }

        return problemDetailsFactory.CreateProblemDetails(controller, ToStatusCodeFromCropsError(cropsError),
            cropsError, errorLocalizer[$"{cropsError}"]);
    }

    public static IActionResult ToActionResultFromGetCropByIdResult(
        ControllerBase controller,
        Crop? crop,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Crop, IActionResult> successAction
    )
    {
        if (crop is null)
            return problemDetailsFactory.CreateProblemDetails(
                controller, ToStatusCodeFromCropsError(CropsError.CropNotFound),
                CropsError.CropNotFound,
                errorLocalizer[nameof(CropsError.CropNotFound)]
                );
        return successAction(crop);
    }
}