using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppImportFilePackage: AuditableEntity
{
    public Guid FilePkgId { get; set; }

    public Guid PackageId { get; set; }

    public string Guid { get; set; } = null!;

    public string Filename { get; set; } = null!;

    public DateTime Created { get; set; }

    public decimal Positionno { get; set; }

    public DateTime? Received { get; set; }

    public Guid? ReceivedBy { get; set; }

    public decimal Status { get; set; }
    
    public virtual ICollection<AppImportFilePackageMessage> AppImportFilePackageMessages { get; set; } = new List<AppImportFilePackageMessage>();

    public virtual AppImportPackage Package { get; set; } = null!;

    public virtual ReplUser? ReceivedbyNavigation { get; set; }

    public virtual Site? UpdatesiteNavigation { get; set; }
}
