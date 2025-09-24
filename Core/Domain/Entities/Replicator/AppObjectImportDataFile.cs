using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppObjectImportDataFile: AuditableEntity
{
    public Guid DataFileId { get; set; }

    public Guid AppObjDefId { get; set; }

    public Guid SourceSite { get; set; }

    public Guid DestinationSite { get; set; }

    public string Guid { get; set; } = null!;

    public string Datafile { get; set; } = null!;

    public DateTime RunDate { get; set; }

    public decimal RunDateOffSet { get; set; }

    public DateTime Created { get; set; }

    public Guid PostedBy { get; set; }

    public DateTime Posted { get; set; }

    public decimal Items { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();
    public decimal Dftype { get; set; }

    public decimal Filesize { get; set; }

    public DateTime? Finished { get; set; }

    public virtual ICollection<AppObjImportTarget> AppObjImportTargets { get; set; } = new List<AppObjImportTarget>();

    public virtual ICollection<AppPackageImportDataFile> AppPackageImportDataFiles { get; set; } = new List<AppPackageImportDataFile>();

    public virtual AppObjectDef Appobjdef { get; set; } = null!;

    public virtual ApplicationSite DestinationsiteNavigation { get; set; } = null!;

    public virtual ReplUser PostedbyNavigation { get; set; } = null!;

    public virtual ApplicationSite SourcesiteNavigation { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
