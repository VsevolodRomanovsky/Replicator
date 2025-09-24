namespace Domain.Entities.Replicator;

public class LastImportRunDate
{
    public Guid LastImportRunDateId { get; set; }

    public Guid AppObjDefId { get; set; }

    public Guid SourceSite { get; set; }

    public Guid DestinationSite { get; set; }

    public DateTime Rundate { get; set; }

    public decimal Rundateoffset { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual AppObjectDef Appobjdef { get; set; } = null!;

    public virtual ApplicationSite DestinationsiteNavigation { get; set; } = null!;

    public virtual ApplicationSite SourcesiteNavigation { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
