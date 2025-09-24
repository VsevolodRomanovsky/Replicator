namespace Domain.Entities.Replicator;

public class ReplUser
{
    public Guid UserId { get; set; }

    public string LogonId { get; set; } = null!;

    public string? Password { get; set; }

    public string Name { get; set; } = null!;

    public decimal Status { get; set; }

    public DateTime Deleted { get; set; }

    public DateTime? LastUpdated { get; set; }

    public Guid? UpdateSite { get; set; }
    public bool IsRunner { get; set; }
    
    public bool ChangePasswordOnLogon { get; set; }

    public virtual ICollection<AppExportFilePackageMessage> AppExportFilePackageMessagePostedbyNavigations { get; set; } = new List<AppExportFilePackageMessage>();

    public virtual ICollection<AppExportFilePackageMessage> AppExportFilePackageMessageProcessedbyNavigations { get; set; } = new List<AppExportFilePackageMessage>();

    public virtual ICollection<AppExportPackage> AppExportPackagePostedbyNavigations { get; set; } = new List<AppExportPackage>();

    public virtual ICollection<AppExportPackage> AppExportPackageProcessedbyNavigations { get; set; } = new List<AppExportPackage>();

    public virtual ICollection<AppImportFilePackage> AppImportFilePackages { get; set; } = new List<AppImportFilePackage>();

    public virtual ICollection<AppImportPackage> AppImportPackageJoinedbyNavigations { get; set; } = new List<AppImportPackage>();

    public virtual ICollection<AppImportPackage> AppImportPackagePostedbyNavigations { get; set; } = new List<AppImportPackage>();

    public virtual ICollection<AppImportPackage> AppImportPackageProcessedbyNavigations { get; set; } = new List<AppImportPackage>();

    public virtual ICollection<AppObjImportTarget> AppObjImportTargets { get; set; } = new List<AppObjImportTarget>();

    public virtual ICollection<AppObjectExportDataFile> AppObjectExportDataFilePostedbyNavigations { get; set; } = new List<AppObjectExportDataFile>();

    public virtual ICollection<AppObjectExportDataFile> AppObjectExportDataFileProcessedbyNavigations { get; set; } = new List<AppObjectExportDataFile>();

    public virtual ICollection<AppObjectImportDataFile> AppObjectImportDataFiles { get; set; } = new List<AppObjectImportDataFile>();

    public virtual ICollection<AppRcvMessage> AppRcvMessageProcessedbyNavigations { get; set; } = new List<AppRcvMessage>();

    public virtual ICollection<AppRcvMessage> AppRcvMessageReceivedbyNavigations { get; set; } = new List<AppRcvMessage>();

    public virtual ICollection<AppSendMessage> AppSendMessagePostedbyNavigations { get; set; } = new List<AppSendMessage>();

    public virtual ICollection<AppSendMessage> AppSendMessageProcessedbyNavigations { get; set; } = new List<AppSendMessage>();

    public virtual ICollection<ProcessRunLog> ProcessRunLogs { get; set; } = new List<ProcessRunLog>();

    public virtual Site? UpdatesiteNavigation { get; set; }
}
