using Domain.Base;

namespace Domain.Entities.Replicator;

public class ApplicationSite: AuditableEntity
{
    public Guid AppSiteId { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid SiteId { get; set; }

    public Guid? ParentAppSiteId { get; set; }

    public string Appsitecode { get; set; } = null!;

    public DateTime? Installed { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();
    public DateTime? Nextrundate { get; set; }

    public DateTime? Remotenextrundate { get; set; }

    public virtual ICollection<AppExportPackage> AppExportPackageDestinationsiteNavigations { get; set; } = new List<AppExportPackage>();

    public virtual ICollection<AppExportPackage> AppExportPackageSourcesiteNavigations { get; set; } = new List<AppExportPackage>();

    public virtual ICollection<AppImportPackage> AppImportPackageDestinationsiteNavigations { get; set; } = new List<AppImportPackage>();

    public virtual ICollection<AppImportPackage> AppImportPackageSourcesiteNavigations { get; set; } = new List<AppImportPackage>();

    public virtual ICollection<AppObjectExportDataFile> AppObjectExportDataFileDestinationsiteNavigations { get; set; } = new List<AppObjectExportDataFile>();

    public virtual ICollection<AppObjectExportDataFile> AppObjectExportDataFileSourcesiteNavigations { get; set; } = new List<AppObjectExportDataFile>();

    public virtual ICollection<AppObjectImportDataFile> AppObjectImportDataFileDestinationsiteNavigations { get; set; } = new List<AppObjectImportDataFile>();

    public virtual ICollection<AppObjectImportDataFile> AppObjectImportDataFileSourcesiteNavigations { get; set; } = new List<AppObjectImportDataFile>();

    public virtual ICollection<AppObjectInstallation> AppObjectInstallations { get; set; } = new List<AppObjectInstallation>();

    public virtual ICollection<AppRcvMessage> AppRcvMessageDestinationsiteNavigations { get; set; } = new List<AppRcvMessage>();

    public virtual ICollection<AppRcvMessage> AppRcvMessageSourcesiteNavigations { get; set; } = new List<AppRcvMessage>();

    public virtual ICollection<AppSendMessage> AppSendMessageDestinationsiteNavigations { get; set; } = new List<AppSendMessage>();

    public virtual ICollection<AppSendMessage> AppSendMessageSourcesiteNavigations { get; set; } = new List<AppSendMessage>();

    public virtual Application Application { get; set; } = null!;

    public virtual ICollection<ApplicationSite> InverseParentappsite { get; set; } = new List<ApplicationSite>();

    public virtual ICollection<LastExportRunDate> LastExportRunDateDestinationsiteNavigations { get; set; } = new List<LastExportRunDate>();

    public virtual ICollection<LastExportRunDate> LastExportRunDateSourcesiteNavigations { get; set; } = new List<LastExportRunDate>();

    public virtual ICollection<LastImportRunDate> LastImportRunDateDestinationsiteNavigations { get; set; } = new List<LastImportRunDate>();

    public virtual ICollection<LastImportRunDate> LastImportRunDateSourcesiteNavigations { get; set; } = new List<LastImportRunDate>();

    public virtual ApplicationSite? Parentappsite { get; set; }

    public virtual ICollection<ProcessRun> ProcessRunDestinationsiteNavigations { get; set; } = new List<ProcessRun>();

    public virtual ICollection<ProcessRun> ProcessRunSourcesiteNavigations { get; set; } = new List<ProcessRun>();

    public virtual Site Site { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
