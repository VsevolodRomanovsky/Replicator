using Domain.Base;
using Domain.Interfaces;

namespace Domain.Entities.Replicator;

public class AppImportPackage: ProcessedEntity
{
    public Guid PackageId { get; set; }

    public Guid SourceSite { get; set; }

    public Guid DestinationSite { get; set; }

    public string Guid { get; set; } = null!;

    public string Filename { get; set; } = null!;

    public decimal Sequenceno { get; set; }

    public string? Prevguid { get; set; }

    public DateTime Created { get; set; }

    public DateTime Posted { get; set; }

    public Guid PostedBy { get; set; }

    public DateTime? Joined { get; set; }

    public Guid? JoinedBy { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();
    public decimal Pkgtype { get; set; }

    public decimal? Prevpkgno { get; set; }

    public string? Prevpkgfilename { get; set; }

    public decimal Filesize { get; set; }

    public virtual ICollection<AppImportFilePackage> AppImportFilePackages { get; set; } = new List<AppImportFilePackage>();

    public virtual ICollection<AppPackageImportDataFile> AppPackageImportDataFiles { get; set; } = new List<AppPackageImportDataFile>();

    public virtual ApplicationSite DestinationsiteNavigation { get; set; } = null!;

    public virtual ReplUser? JoinedbyNavigation { get; set; }

    public virtual ReplUser PostedbyNavigation { get; set; } = null!;

    public virtual ApplicationSite SourcesiteNavigation { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
    public DateTime? Deleted { get; set; }
    public DateTime LastUpdated { get; set; }
    public Guid? UpdateSite { get; set; }
}
