namespace Domain.Entities.Replicator;

public class LastExportRunDate
{
    public Guid LastExpRunDateId { get; set; }

    public Guid AppObjDefId { get; set; }

    public Guid SourceSite { get; set; }

    public Guid DestinationSite { get; set; }

    public decimal DfType { get; set; }

    public DateTime RunDate { get; set; }

    public decimal RunDateOffSet { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime LastUpdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public DateTime? Finished { get; set; }

    public virtual AppObjectDef AppObjDef { get; set; } = null!;

    public virtual ApplicationSite DestinationSiteNavigation { get; set; } = null!;

    public virtual ApplicationSite SourceSiteNavigation { get; set; } = null!;

    public virtual Site? UpdateSiteNavigation { get; set; }
}
