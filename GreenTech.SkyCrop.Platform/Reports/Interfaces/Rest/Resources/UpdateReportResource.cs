using System.Text.Json.Serialization;

namespace GreenTech.SkyCrop.Platform.Reports.Interfaces.Rest.Resources;

/// <summary>
/// Resource used to update the editable metadata of a report
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UpdateReportResource(string? Title = null, string? Owner = null);