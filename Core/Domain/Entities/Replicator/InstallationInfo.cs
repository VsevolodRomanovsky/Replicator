namespace Domain.Entities.Replicator;

public class InstallationInfo
{
    public Guid AppGuid { get; set; }

    public string Appname { get; set; } = null!;

    public string Dbversion { get; set; } = null!;

    public string Minappversionreq { get; set; } = null!;

    public string? Upgradedfromversion { get; set; }

    public DateTime Installed { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public string? Usid { get; set; }

    public DateTime? Assignedusid { get; set; }

    public DateTime? Resetdate { get; set; }

    public virtual Site? UpdatesiteNavigation { get; set; }
}
