namespace GreenTech.SkyCrop.Platform.Reports.Domain.Model.Commands;

/// <summary>
/// Update report command. Only presentation metadata is editable; the consolidated data is a snapshot.
/// </summary>
/// <param name="ReportId">The identifier of the report</param>
/// <param name="Title">The new title, or null to keep the current one</param>
/// <param name="Owner">The new owner name, or null to keep the current one</param>
public record UpdateReportCommand(int ReportId, string? Title = null, string? Owner = null);