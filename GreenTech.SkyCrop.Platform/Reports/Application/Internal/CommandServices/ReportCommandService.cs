using GreenTech.SkyCrop.Platform.Reports.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Reports.Domain.Model;
using GreenTech.SkyCrop.Platform.Reports.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Reports.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Reports.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Reports.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Shared.Application.Model;
using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Errors;
using GreenTech.SkyCrop.Platform.Shared.Domain.Repositories;

namespace GreenTech.SkyCrop.Platform.Reports.Application.Internal.CommandServices;

/// <summary>
/// Report command service implementation
/// </summary>
public class ReportCommandService(
    IReportRepository reportRepository,
    IUnitOfWork unitOfWork
    ) : IReportCommandService
{
    
    /// <inheritdoc/>
    public async Task<Result<Report>> Handle(CreateReportCommand command, CancellationToken cancellationToken)
    {
        Report report;

        try
        {
            report = new Report(command);
        }
        catch (ArgumentException)
        {
            return Result<Report>.Failure(ReportErrors.InvalidReportData, ReportsError.InvalidReportData);
        }
        await reportRepository.AddAsync(report, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Report>.Success(report);
    }

    /// <inheritdoc/>
    public async Task<Result<Report>> Handle(UpdateReportCommand command, CancellationToken cancellationToken)
    {
        var report = await reportRepository.FindReportByIdAsync(command.ReportId, cancellationToken);
        if (report is null)
            return Result<Report>.Failure(ReportErrors.ReportNotFound, ReportsError.ReportNotFound);

        if (command.Title is null && command.Owner is null)
            return Result<Report>.Failure(ReportErrors.InvalidReportData, ReportsError.InvalidReportData);

        try
        {
            report.Update(command);
        }
        catch (ArgumentException exception)
        {
            // Return the reason (for example, a text that is too long) instead of a generic message.
            return Result<Report>.Failure(
                Error.Validation(ReportErrors.InvalidReportData.Code, exception.Message),
                ReportsError.InvalidReportData);
        }

        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Report>.Success(report);
    }

    /// <inheritdoc/>
    public async Task<Result<Report>> Handle(DeleteReportCommand command, CancellationToken cancellationToken)
    {
        var report = await reportRepository.FindReportByIdAsync(command.ReportId, cancellationToken);
        if (report is null)
            return Result<Report>.Failure(ReportErrors.ReportNotFound, ReportsError.ReportNotFound);

        // The NDVI evolution and plot performance rows are owned by the report and are removed with it.
        reportRepository.Remove(report);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Report>.Success(report);
    }
}