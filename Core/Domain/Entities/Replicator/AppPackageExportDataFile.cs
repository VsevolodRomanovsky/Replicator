using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppPackageExportDataFile: AuditableEntity
{
    public Guid PkgDataFileId { get; set; }

    public Guid PackageId { get; set; }

    public Guid DataFileId { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();

    public virtual AppObjectExportDataFile Datafile { get; set; } = null!;

    public virtual AppExportPackage Package { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
