using GreenTech.SkyCrop.Platform.Diagnoses.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Diagnoses.Application.IntegrationServices;
using GreenTech.SkyCrop.Platform.Diagnoses.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Diagnoses.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Diagnoses.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Diagnoses.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Shared.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace GreenTech.SkyCrop.Platform.Diagnoses.Application.Internal.CommandServices;

/// <summary>
/// Generates simulated diagnoses, either standalone or from verified monitoring
/// references (plot, flight and images), and maintains existing diagnoses.
/// Persists processing state before analysis and the terminal state afterwards.
/// </summary>
/// <remarks>
/// Plot access (IPlotAccessService) is intentionally not enforced yet: it was
/// disabled until IAM supplies the caller's permissions.
/// </remarks>
public sealed class DiagnosisCommandService(
    IDiagnosisRepository repository,
    IUnitOfWork unitOfWork,
    IMonitoringDataSource monitoring,
    IImageAnalysis analysis,
    TimeProvider clock,
    ILogger<DiagnosisCommandService> logger)
    : IDiagnosisCommandService
{
    public async Task<Result<Diagnosis>> Handle(
        GenerateDiagnosisCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (command is null)
            return Invalid("The request is required.");

        var scenario = command.Scenario?.Trim().ToUpperInvariant();

        if (scenario is not ("HEALTHY" or "WATER_STRESS" or "PEST"))
            return Invalid("Unknown simulation scenario.");

        // Copy caller-owned values before awaiting external operations.
        var plotId = command.PlotId;
        var flightId = command.FlightId;
        var imageIds = command.ImageIds?.ToArray();

        var usesReferences =
            plotId.HasValue || flightId.HasValue || imageIds is not null;

        Diagnosis diagnosis;
        ImageAnalysisInput input;

        if (!usesReferences)
        {
            // Standalone simulation: no plot, flight or image is referenced.
            diagnosis = new Diagnosis(scenario!, clock.GetUtcNow());

            input = new ImageAnalysisInput(
                diagnosis.Scenario,
                "Simulated analysis",
                null,
                null);
        }
        else
        {
            // The references only make sense together.
            if (plotId is not > 0 || flightId is not > 0 ||
                imageIds is null ||
                imageIds.Length is < 1 or > 100 ||
                imageIds.Any(id => id <= 0) ||
                imageIds.Distinct().Count() != imageIds.Length)
            {
                return Invalid(
                    "Provide positive plot and flight identifiers and 1 to 100 " +
                    "unique image identifiers together, or none of them.");
            }

            var monitoringResult = await monitoring.GetAsync(
                plotId.Value,
                flightId.Value,
                imageIds,
                cancellationToken);

            if (monitoringResult.IsFailure)
                return Result<Diagnosis>.Failure(monitoringResult.DomainError);

            var data = monitoringResult.Value!;

            try
            {
                diagnosis = new Diagnosis(
                    data.PlotId,
                    data.FlightId,
                    data.ImageIds,
                    scenario!,
                    data.MonitoredAt,
                    clock.GetUtcNow());
            }
            catch (ArgumentException exception)
            {
                return Invalid(exception.Message);
            }

            input = new ImageAnalysisInput(
                diagnosis.Scenario,
                data.Location,
                data.Latitude,
                data.Longitude);
        }

        diagnosis.StartProcessing();

        await repository.AddAsync(diagnosis, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        try
        {
            var result = await analysis.AnalyzeAsync(input, cancellationToken);

            diagnosis.CompleteSimulated(
                result.Observations,
                result.AverageNdvi,
                result.Anomalies,
                clock.GetUtcNow());
        }
        catch (OperationCanceledException)
        {
            diagnosis.Fail("Analysis was cancelled.");

            using var timeout = new CancellationTokenSource(
                TimeSpan.FromSeconds(10));

            await unitOfWork.CompleteAsync(timeout.Token);
            throw;
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            logger.LogError(
                exception,
                "Analysis failed for diagnosis {DiagnosisId}",
                diagnosis.Id);

            // Do not expose internal exception details in persisted results.
            diagnosis.Fail("Analysis could not be completed.");
        }

        // Finish persistence even if the HTTP caller disconnects after analysis.
        using var completionTimeout = new CancellationTokenSource(
            TimeSpan.FromSeconds(10));

        await unitOfWork.CompleteAsync(completionTimeout.Token);

        return Result<Diagnosis>.Success(diagnosis);
    }

    public async Task<Result<Diagnosis>> Handle(
        UpdateDiagnosisCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (command is null)
            return Invalid("The request is required.");

        if (command.DiagnosisId <= 0)
            return Result<Diagnosis>.Failure(DiagnosisErrors.InvalidDiagnosisId);

        var diagnosis = await repository.FindByIdAsync(
            command.DiagnosisId, cancellationToken);

        if (diagnosis is null)
            return Result<Diagnosis>.Failure(DiagnosisErrors.NotFound);

        try
        {
            diagnosis.UpdateObservations(command.Observations);
        }
        catch (ArgumentException exception)
        {
            return Invalid(exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return Result<Diagnosis>.Failure(
                DiagnosisErrors.InvalidState(exception.Message));
        }

        // The aggregate is tracked: the unit of work persists the change.
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Diagnosis>.Success(diagnosis);
    }

    public async Task<Result<Diagnosis>> Handle(
        DeleteDiagnosisCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (command is null)
            return Invalid("The request is required.");

        if (command.DiagnosisId <= 0)
            return Result<Diagnosis>.Failure(DiagnosisErrors.InvalidDiagnosisId);

        var diagnosis = await repository.FindByIdAsync(
            command.DiagnosisId, cancellationToken);

        if (diagnosis is null)
            return Result<Diagnosis>.Failure(DiagnosisErrors.NotFound);

        try
        {
            diagnosis.EnsureCanBeDeleted();
        }
        catch (InvalidOperationException exception)
        {
            return Result<Diagnosis>.Failure(
                DiagnosisErrors.InvalidState(exception.Message));
        }

        // Anomalies are owned by the diagnosis and are removed with it.
        repository.Remove(diagnosis);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Diagnosis>.Success(diagnosis);
    }

    private static Result<Diagnosis> Invalid(string message) =>
        Result<Diagnosis>.Failure(DiagnosisErrors.InvalidRequest(message));
}