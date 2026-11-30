namespace GreenTech.SkyCrop.Platform.Reports.Domain.Model.Commands;

/// <summary>
/// Delete report command
/// </summary>
/// <param name="ReportId">The identifier of the report</param>
public record DeleteReportCommand(int ReportId);