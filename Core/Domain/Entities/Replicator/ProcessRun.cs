namespace Domain.Entities.Replicator;

public class ProcessRun
{
    public Guid ProcessRunId { get; set; }

    public decimal Processtype { get; set; }

    public decimal Processtiming { get; set; }

    public Guid SourceSite { get; set; }

    public Guid DestinationSite { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime Started { get; set; }

    public decimal Startedoffset { get; set; }

    public DateTime? Finished { get; set; }

    public decimal? Finishedoffset { get; set; }

    public decimal Overallresult { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual ApplicationSite DestinationsiteNavigation { get; set; } = null!;

    public virtual ICollection<ProcessRunCounter> ProcessRunCounters { get; set; } = new List<ProcessRunCounter>();

    public virtual ICollection<ProcessRunLog> ProcessRunLogs { get; set; } = new List<ProcessRunLog>();

    public virtual ApplicationSite SourcesiteNavigation { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
