using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppImportFilePackageMessage: AuditableEntity
{
    public Guid FilePackageMsgId { get; set; }

    public Guid FilePkgId { get; set; }

    public Guid MsgId { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();

    public virtual AppImportFilePackage Filepkg { get; set; } = null!;

    public virtual AppRcvMessage Msg { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
