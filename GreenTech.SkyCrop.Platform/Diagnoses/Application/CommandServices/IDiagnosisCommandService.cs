using GreenTech.SkyCrop.Platform.Diagnoses.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Diagnoses.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Shared.Application.Model;

namespace GreenTech.SkyCrop.Platform.Diagnoses.Application.CommandServices;

/// <summary>
/// Defines diagnosis generation and maintenance use cases.
/// </summary>
public interface IDiagnosisCommandService
{
    Task<Result<Diagnosis>> Handle(
        GenerateDiagnosisCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Diagnosis>> Handle(
        UpdateDiagnosisCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Diagnosis>> Handle(
        DeleteDiagnosisCommand command,
        CancellationToken cancellationToken = default);
}