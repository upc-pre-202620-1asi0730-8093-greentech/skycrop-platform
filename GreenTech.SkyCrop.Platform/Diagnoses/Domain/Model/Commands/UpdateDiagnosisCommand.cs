namespace GreenTech.SkyCrop.Platform.Diagnoses.Domain.Model.Commands;

public sealed record UpdateDiagnosisCommand(int DiagnosisId, string Observations);