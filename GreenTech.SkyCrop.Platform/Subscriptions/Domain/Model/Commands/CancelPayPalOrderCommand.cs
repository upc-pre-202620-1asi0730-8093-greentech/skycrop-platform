namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Commands;

public sealed record CancelPayPalOrderCommand(int UserId, string OrderId);
