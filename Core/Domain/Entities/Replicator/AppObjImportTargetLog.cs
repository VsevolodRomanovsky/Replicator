using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppObjImportTargetLog: AuditableEntity
{
    public Guid AppObjImportTargetLogId { get; set; }

    public Guid AppObjImptrGId { get; set; }

    public Guid ProcRunLogId { get; set; }

    public decimal Rownumber { get; set; }

    public string? Rowcontent { get; set; }

    public string Errtype { get; set; } = null!;

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();

    public virtual AppObjImportTarget Appobjimptrg { get; set; } = null!;

    public virtual ProcessRunLog Procrunlog { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
