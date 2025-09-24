namespace Domain.Entities.Replicator;

public class VersionInfo
{
    public Guid SiteId { get; set; }

    public string? Dbversion { get; set; }

    public string? Upgradedfromversion { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? Updatesite { get; set; }

    public decimal Sitetype { get; set; }

    public decimal Licensetype { get; set; }

    public DateTime? Expirydate { get; set; }

    public decimal Pkmultiplier { get; set; }

    public string? Currentusid { get; set; }

    public string? Nextusid { get; set; }

    public DateTime? Assignedusid { get; set; }

    public DateTime? Resetdate { get; set; }

    public virtual Site Site { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
