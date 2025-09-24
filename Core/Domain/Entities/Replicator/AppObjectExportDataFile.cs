using Domain.Base;
using Domain.Interfaces;

namespace Domain.Entities.Replicator;

public class AppObjectExportDataFile : ProcessedEntity
{
    public Guid DataFileId { get; set; }

    public Guid AppObjDefId { get; set; }

    public Guid Sourcesite { get; set; }

    public Guid DestinationSite { get; set; }

    public string Guid { get; set; } = null!;

    public string Datafile { get; set; } = null!;

    public Guid PostedBy { get; set; }

    public DateTime Rundate { get; set; }

    public decimal Rundateoffset { get; set; }

    public DateTime Created { get; set; }

    public decimal Items { get; set; }

    public decimal Checksum { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();

    public decimal Dftype { get; set; }

    public decimal Filesize { get; set; }

    public DateTime? Finished { get; set; }

    public virtual ICollection<AppPackageExportDataFile> AppPackageExportDataFiles { get; set; } = new List<AppPackageExportDataFile>();

    public virtual AppObjectDef Appobjdef { get; set; } = null!;

    public virtual ApplicationSite DestinationsiteNavigation { get; set; } = null!;

    public virtual ReplUser PostedbyNavigation { get; set; } = null!;

    public virtual ApplicationSite SourcesiteNavigation { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
    public DateTime? Deleted { get; set; }
    public DateTime LastUpdated { get; set; }
    public Guid? UpdateSite { get; set; }
}
