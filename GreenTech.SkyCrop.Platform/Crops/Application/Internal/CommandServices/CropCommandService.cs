using GreenTech.SkyCrop.Platform.Crops.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Crops.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Plots.Interfaces.Acl;
using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Shared.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.Crops.Application.Internal.CommandServices;

public class CropCommandService(
    ICropRepository cropRepository, 
    IPlotsContextFacade plots,
    IUnitOfWork unitOfWork) 
    : ICropCommandService
{
    public Task<Result<Crop>> Handle(CreateCropCommand command, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var crop = new Crop(command);
            if (await PlotIsMissingAsync(command.PlotId, cancellationToken))
                return Result<Crop>.Failure(CropErrors.PlotNotFound);
            if (await cropRepository.FindCropByIdAsync(crop.Id, cancellationToken) is not null)
                return Result<Crop>.Failure(CropErrors.CropNotFound);
            await cropRepository.AddAsync(crop, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Crop>.Success(crop);
        });

    public Task<Result<Crop>> Handle(UpdateCropCommand command, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var crop = await cropRepository.FindCropByIdAsync(command.CropId, cancellationToken);
            if (crop is null) return Result<Crop>.Failure(CropErrors.CropNotFound);
            if (command.GrowthStage is null && command.ImageUrl is null && command.IrrigationType is null 
                && command.Name is null && command.Notes is null && command.SoilType is null && command.SowingMethod is null 
                && command.Variety is null && command.IdealHumidityMax is null && command.IdealHumidityMin is null
                && command.PlantedAreaHectares is null && command.PlotId is null)
            {
                return  Result<Crop>.Failure(CropErrors.InvalidCropData);
            }
            if (await PlotIsMissingAsync(command.PlotId, cancellationToken))
                return Result<Crop>.Failure(CropErrors.PlotNotFound);
            crop.Update(command);
            cropRepository.Update(crop);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Crop>.Success(crop);
        });

    public Task<Result<Crop>> Handle(ChangeCropProgressCommand command, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var crop = await cropRepository.FindCropByIdAsync(command.CropId, cancellationToken);
            if (crop is null) return Result<Crop>.Failure(CropErrors.CropNotFound);
            if (command.GrowthStage is null && command.Status is null)
                return Result<Crop>.Failure(CropErrors.InvalidCropData);
            crop.ChangeProgress(command);
            cropRepository.Update(crop);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Crop>.Success(crop);
        });

    public Task<Result<Crop>> Handle(DeleteCropCommand command, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var crop = await cropRepository.FindCropByIdAsync(command.CropId, cancellationToken);
            if (crop is null) return Result<Crop>.Failure(CropErrors.CropNotFound);
            cropRepository.Remove(crop);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Crop>.Success(crop);
        });

    // Asks the Plots context (through its ACL facade) whether the referenced plot exists.
    // Non-positive identifiers are rejected by the aggregate as invalid data instead.
    private async Task<bool> PlotIsMissingAsync(int? plotId, CancellationToken cancellationToken) =>
        plotId is > 0 && !await plots.PlotExistsAsync(plotId.Value, cancellationToken);
    
    private static async Task<Result<T>> Execute<T>(Func<Task<Result<T>>> action)
    {
        try { return await action(); }
        catch (ArgumentException exception)
        {
            return Result<T>.Failure(Error.Validation(CropErrors.InvalidCropData.Code, exception.Message));
        }
        catch (CropStateException exception)
        {
            return Result<T>.Failure(Error.Conflict(CropErrors.InvalidCropOperation.Code, exception.Message));
        }
    }
}