using System.Net.Mime;
using GreenTech.SkyCrop.Platform.Crops.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Crops.Application.QueryServices;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Queries;
using GreenTech.SkyCrop.Platform.Crops.Interfaces.Rest.Resources;
using GreenTech.SkyCrop.Platform.Crops.Interfaces.Rest.Transform;
using GreenTech.SkyCrop.Platform.Resources.Errors;
using GreenTech.SkyCrop.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace GreenTech.SkyCrop.Platform.Crops.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Crops")]
public class CropsController(
    ICropCommandService  cropCommandService,
    ICropQueryService cropQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory
    ) : ControllerBase
{
    [HttpGet("{cropId:int}")]
    [EndpointSummary("Get Crop by Id")]
    [EndpointDescription("Get a crop by its unique identifier.")]
    [ProducesResponseType(typeof(CropResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCropById(int cropId,
        [FromHeader(Name = "Accept-Language")] string? acceptLanguage,
        CancellationToken cancellationToken)
    {
        var getCropByIdQuery = new GetCropByIdQuery(cropId);
        var crop = await cropQueryService.Handle(getCropByIdQuery, cancellationToken);
        
        return CropActionResultAssembler.ToActionResultFromGetCropByIdResult(
            this,
            crop,
            errorLocalizer,
            problemDetailsFactory,
            foundCrop => Ok(CropResourceFromEntityAssembler.ToResourceFromEntity(foundCrop))
            );
    }

    [HttpPost]
    [EndpointSummary("Create Crop")]
    [EndpointDescription("Create a new crop, optionally assigned to a plot.")]
    [ProducesResponseType(typeof(CropResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateCrop(CreateCropResource resource,
        [FromHeader(Name = "Accept-Language")] string? acceptLanguage, 
        CancellationToken cancellationToken)
    {
        var createCropCommand = CropCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await cropCommandService.Handle(createCropCommand, cancellationToken);

        return CropActionResultAssembler.ToActionResultFromCropResult(
            this,
            result,
            errorLocalizer,
            problemDetailsFactory,
            createdCrop => CreatedAtAction(nameof(GetCropById), new { cropId = createdCrop.Id },
                CropResourceFromEntityAssembler.ToResourceFromEntity(createdCrop))
        );
    }

    [HttpGet]
    [EndpointSummary("Get all Crops")]
    [EndpointDescription("Get all crops, optionally filtered by plot (?plotId=).")]
    [ProducesResponseType(typeof(IEnumerable<CropResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllCrops(
        [FromHeader(Name = "Accept-Language")] string? acceptLanguage,
        CancellationToken cancellationToken,
        [FromQuery] int? plotId = null)
    {
        if (plotId is <= 0)
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Crops.InvalidPlotId",
                detail: "plotId must be a positive integer.");

        var getAllCropsQuery = new GetAllCropsQuery(plotId);
        var crops = await cropQueryService.Handle(getAllCropsQuery, cancellationToken);
        var cropsResources = crops.Select(CropResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(cropsResources);
    }

    [HttpPut("{cropId:int}")]
    [EndpointSummary("Update Crop")]
    [EndpointDescription("Update an existing crop. Supplying plotId assigns it to another plot.")]
    [ProducesResponseType(typeof(CropResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCrop(int cropId, UpdateCropResource resource,
        [FromHeader(Name = "Accept-Language")] string? acceptLanguage, CancellationToken cancellationToken)
    {
        var updateCropCommand = CropCommandFromResourceAssembler.ToCommandFromResource(cropId, resource);
        var result = await cropCommandService.Handle(updateCropCommand, cancellationToken);

        return CropActionResultAssembler.ToActionResultFromCropResult(
            this,
            result,
            errorLocalizer,
            problemDetailsFactory,
            updatedCrop => Ok(CropResourceFromEntityAssembler.ToResourceFromEntity(updatedCrop)));
    }

    [HttpPatch("{cropId:int}")]
    [EndpointSummary("Change Crop stage or status")]
    [EndpointDescription("Change the growth stage and/or the status (Active, In_Progress, Completed). The status can only advance.")]
    [ProducesResponseType(typeof(CropResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeCropProgress(int cropId, ChangeCropProgressResource resource,
        CancellationToken cancellationToken)
    {
        var command = CropCommandFromResourceAssembler.ToCommandFromResource(cropId, resource);
        var result = await cropCommandService.Handle(command, cancellationToken);

        return CropActionResultAssembler.ToActionResultFromCropResult(
            this,
            result,
            errorLocalizer,
            problemDetailsFactory,
            changedCrop => Ok(CropResourceFromEntityAssembler.ToResourceFromEntity(changedCrop)));
    }

    [HttpDelete("{cropId:int}")]
    [EndpointSummary("Delete Crop")]
    [EndpointDescription("Delete a crop.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCrop(int cropId, CancellationToken cancellationToken)
    {
        var deleteCropCommand = new DeleteCropCommand(cropId);
        var result = await cropCommandService.Handle(deleteCropCommand, cancellationToken);
        return CropActionResultAssembler.ToActionResultFromCropResult(
            this,
            result,
            errorLocalizer,
            problemDetailsFactory,
            _ => NoContent());
    }
}