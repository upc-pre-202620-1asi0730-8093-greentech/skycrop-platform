namespace GreenTech.SkyCrop.Platform.Drones.Domain.Model.Commands;

public sealed record ChangeFlightStatusCommand(int FlightId, string Status);