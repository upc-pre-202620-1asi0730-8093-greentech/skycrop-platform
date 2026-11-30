namespace GreenTech.SkyCrop.Platform.Crops.Domain.Model.Errors;

public sealed class CropStateException(string message) : Exception(message);