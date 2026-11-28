using GreenTech.SkyCrop.Platform.Crops.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Crops.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Crops.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Shared.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.Crops.Application.Internal.CommandServices;

public class CropCommandService(
    ICropRepository cropRepository, 
    IUnitOfWork unitOfWork) 
    : ICropCommandService
{
    public Task<Result<Crop>> Handle(CreateCropCommand command, CancellationToken cancellationToken) =>
        Execute(async () =>
        {
            var crop = new Crop(command);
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
                && command.PlantedAreaHectares is null)
            {
                return  Result<Crop>.Failure(CropErrors.InvalidCropData);
            }
            crop.Update(command);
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
    
    private static async Task<Result<T>> Execute<T>(Func<Task<Result<T>>> action)
    {
        try { return await action(); }
        catch (ArgumentException exception) { return Result<T>.Failure(CropErrors.InvalidCropData); }
        catch (CropStateException exception)
        {
            return Result<T>.Failure(CropErrors.InvalidCropOperation);
        }
    }
}