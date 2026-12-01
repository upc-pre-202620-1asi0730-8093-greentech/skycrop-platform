namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Commands;

public sealed record CreatePayPalOrderCommand(int UserId, int PlanId);
