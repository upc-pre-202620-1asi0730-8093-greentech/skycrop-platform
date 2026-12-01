namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Commands;

public sealed record CancelSubscriptionCommand(int SubscriptionId, int UserId);
