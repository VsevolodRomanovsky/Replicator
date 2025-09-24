using Domain.Base;
using Domain.Interfaces;

namespace Domain.Entities.Replicator;

public class AppObjImportTarget: ProcessedEntity
{
    public Guid AppObjImportId { get; set; }

    public Guid AppObjDefId { get; set; }

    public Guid DataFileId { get; set; }

    public decimal Orderno { get; set; }

    public decimal? Updated { get; set; }

    public decimal? Inserted { get; set; }

    public decimal? Failed { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();
    public DateTime? Started { get; set; }

    public DateTime? Finished { get; set; }

    public virtual ICollection<AppObjImportTargetLog> AppObjImportTargetLogs { get; set; } = new List<AppObjImportTargetLog>();

    public virtual AppObjectDef Appobjdef { get; set; } = null!;

    public virtual AppObjectImportDataFile Datafile { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
    public DateTime? Deleted { get; set; }
    public DateTime LastUpdated { get; set; }
    public Guid? UpdateSite { get; set; }
}
