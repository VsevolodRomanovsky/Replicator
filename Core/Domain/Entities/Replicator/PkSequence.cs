namespace Domain.Entities.Replicator;

public class PkSequence
{
    public string ObjectName { get; set; } = null!;

    public decimal Lastsequence { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual Site? UpdatesiteNavigation { get; set; }
}
