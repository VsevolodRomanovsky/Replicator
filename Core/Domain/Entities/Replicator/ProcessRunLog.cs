namespace Domain.Entities.Replicator;

public class ProcessRunLog
{
    public Guid ProcRunLogId { get; set; }

    public Guid ProcessRunId { get; set; }

    public string LogMessage { get; set; } = null!;

    public string? Description { get; set; }

    public decimal LogType { get; set; }

    public DateTime Logged { get; set; }

    public decimal LoggedOffSet { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime LastUpdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public Guid LoggedBy { get; set; }

    public virtual ICollection<AppObjImportTargetLog> AppObjImportTargetLogs { get; set; } = new List<AppObjImportTargetLog>();

    public virtual ReplUser LoggedbyNavigation { get; set; } = null!;

    public virtual ProcessRun Processrun { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
