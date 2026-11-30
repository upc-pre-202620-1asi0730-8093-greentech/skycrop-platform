namespace GreenTech.SkyCrop.Platform.Diagnoses.Domain.Model.Commands;

// Scenario only: standalone simulation without external references.
// With PlotId, FlightId and ImageIds (all three) the references are verified
// through IMonitoringDataSource before the simulated analysis runs.
public sealed record GenerateDiagnosisCommand(
    string Scenario,
    int? PlotId = null,
    int? FlightId = null,
    IReadOnlyList<int>? ImageIds = null);