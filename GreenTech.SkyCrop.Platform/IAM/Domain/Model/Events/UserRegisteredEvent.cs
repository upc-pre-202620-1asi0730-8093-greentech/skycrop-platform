using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Events;

namespace GreenTech.SkyCrop.Platform.IAM.Domain.Model.Events;

public sealed record UserRegisteredEvent(int UserId, string Email) : IEvent;
