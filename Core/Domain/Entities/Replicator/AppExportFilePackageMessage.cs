using Domain.Base;
using Domain.Interfaces;

namespace Domain.Entities.Replicator;

public class AppExportFilePackageMessage: ProcessedEntity
{
    public Guid FilePackageMsgId { get; set; }

    public Guid FilePkgId { get; set; }

    public Guid PostedBy { get; set; }

    public DateTime Posted { get; set; }

    public Guid? MsgId { get; set; }

    public decimal Status { get; set; }

    public virtual AppExportFilePackage Filepkg { get; set; } = null!;

    public virtual AppSendMessage? Msg { get; set; }

    public virtual ReplUser PostedbyNavigation { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
    public DateTime? Deleted { get; set; }
    public DateTime LastUpdated { get; set; }
    public Guid? UpdateSite { get; set; }
}
