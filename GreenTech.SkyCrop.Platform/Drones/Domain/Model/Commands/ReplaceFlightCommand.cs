namespace GreenTech.SkyCrop.Platform.Drones.Domain.Model.Commands;

public sealed record ReplaceFlightCommand(int FlightId, int DroneId, int FlightRouteId, int PlotId);