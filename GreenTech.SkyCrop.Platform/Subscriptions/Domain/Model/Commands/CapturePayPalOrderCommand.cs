namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Commands;

public sealed record CapturePayPalOrderCommand(int UserId, string OrderId);
