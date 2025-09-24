namespace Domain.Entities.Replicator;

public class AppPackageImportDataFile
{
    public Guid PkgDataFileId { get; set; }

    public Guid PackageId { get; set; }

    public Guid? Datafileid { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpDateSite { get; set; }

    public virtual AppObjectImportDataFile? Datafile { get; set; }

    public virtual AppImportPackage Package { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
