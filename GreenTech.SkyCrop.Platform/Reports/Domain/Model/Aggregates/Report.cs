using GreenTech.SkyCrop.Platform.Reports.Domain.Model.Commands;
using GreenTech.SkyCrop.Platform.Reports.Domain.Model.Events;
using GreenTech.SkyCrop.Platform.Reports.Domain.Model.ValueObjects;
using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Aggregates;

namespace GreenTech.SkyCrop.Platform.Reports.Domain.Model.Aggregates;

/// <summary>
/// Report aggregate root
/// </summary>
public partial class Report : AggregateRoot
{
    public ReportId Id { get; }
    public ReportTitle Title { get; private set; }
    public DateTimeOffset  GeneratedAt { get; private set; }
    public ReportSeason Season { get; private set; }
    public int Year { get; private set; }
    public PersonName Owner { get; private set; }
    public DroneName GeneratedBy { get; private set; }
    public ReportType Type { get; private set; }
    public ReportMetrics ReportMetrics { get; private set; }
    public List<NdviEvolutionItem> NdviEvolution { get; private set; }
    public List<ReportPerformanceItem> Performance { get; private set; }
    
    public Report(CreateReportCommand command)
    {
        Title = new ReportTitle(command.Title);
        GeneratedAt = DateTimeOffset.Parse(command.GeneratedAt);
        if (Enum.TryParse<ReportSeason>(command.Season, true, out var season)) Season = season;
        Year = command.Year;
        Owner = new PersonName(command.Owner);
        GeneratedBy = new DroneName(command.GeneratedBy);
        if (Enum.TryParse<ReportType>(command.Type, true, out var type)) Type = type;
        ReportMetrics = new ReportMetrics(command.Flights, command.Alerts, command.AverageNdvi, command.AreaHectares);
        NdviEvolution = command.NdviEvolution.Select(item => NdviEvolutionItem.FromDictionary(item)).ToList();
        Performance = command.Performance.Select(item => ReportPerformanceItem.FromDictionary(item)).ToList();
        
        AddDomainEvent(() => new ReportCreatedEvent(Id));
    }

    public Report()
    {
        Title = null!;
        Owner = null!;
        GeneratedBy = null!;
        ReportMetrics = null!;
        NdviEvolution = null!;
        Performance = null!;
    }

    /// <summary>
    /// Updates the presentation metadata of the report. Null means "keep the current value".
    /// Season, year, type, metrics and series are a snapshot of the monitoring data and cannot change.
    /// </summary>
    public void Update(UpdateReportCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        // Validate the full proposed state before touching the aggregate.
        var title = command.Title is null ? Title : new ReportTitle(command.Title);
        var owner = command.Owner is null ? Owner : new PersonName(command.Owner);

        Title = title;
        Owner = owner;
    }
}