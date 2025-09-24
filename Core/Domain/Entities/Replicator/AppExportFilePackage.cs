using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppExportFilePackage: AuditableEntity
{
    public Guid FilePkgId { get; set; }

    public Guid PackageId { get; set; }

    public string Guid { get; set; } = null!;

    public string Filename { get; set; } = null!;

    public DateTime Created { get; set; }

    public decimal Positionno { get; set; }

    public decimal Status { get; set; }

    //public virtual IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();
    public virtual ICollection<AppExportFilePackageMessage> AppExportFilePackageMessages { get; set; } = new List<AppExportFilePackageMessage>();

    public virtual AppExportPackage Package { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
