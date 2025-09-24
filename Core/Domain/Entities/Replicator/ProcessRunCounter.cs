namespace Domain.Entities.Replicator;

public class ProcessRunCounter
{
    public Guid ProcessRunCounterId { get; set; }

    public Guid ProcessRunId { get; set; }

    public decimal Countertype { get; set; }

    public decimal Counter { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual ProcessRun Processrun { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
