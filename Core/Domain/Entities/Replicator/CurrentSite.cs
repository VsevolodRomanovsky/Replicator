namespace Domain.Entities.Replicator;

public class CurrentSite
{
    public Guid SiteId { get; set; }

    public DateTime Installed { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual Site Site { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
