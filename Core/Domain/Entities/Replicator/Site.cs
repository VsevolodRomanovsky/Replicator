namespace Domain.Entities.Replicator;

public class Site
{
    public Guid SiteId { get; set; }

    public string Guid { get; set; } = null!;

    public string SiteName { get; set; } = null!;

    public string? Description { get; set; }

    public string? DefMailAddress { get; set; }

    public DateTime? Initialized { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime LastUpdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public DateTime? Quarantinedate { get; set; }

    public virtual ICollection<AppExportFilePackageMessage> AppExportFilePackageMessages { get; set; } = new List<AppExportFilePackageMessage>();

    public virtual ICollection<AppExportFilePackage> AppExportFilePackages { get; set; } = new List<AppExportFilePackage>();

    public virtual ICollection<AppExportPackage> AppExportPackages { get; set; } = new List<AppExportPackage>();

    public virtual ICollection<AppImportFilePackageMessage> AppImportFilePackageMessages { get; set; } = new List<AppImportFilePackageMessage>();

    public virtual ICollection<AppImportFilePackage> AppImportFilePackages { get; set; } = new List<AppImportFilePackage>();

    public virtual ICollection<AppImportPackage> AppImportPackages { get; set; } = new List<AppImportPackage>();

    public virtual ICollection<AppObjImportTargetLog> AppObjImportTargetLogs { get; set; } = new List<AppObjImportTargetLog>();

    public virtual ICollection<AppObjImportTarget> AppObjImportTargets { get; set; } = new List<AppObjImportTarget>();

    public virtual ICollection<AppObjectAttribute> AppObjectAttributes { get; set; } = new List<AppObjectAttribute>();

    public virtual ICollection<AppObjectDefAttribute> AppObjectDefAttributes { get; set; } = new List<AppObjectDefAttribute>();

    public virtual ICollection<AppObjectDefItemAttribute> AppObjectDefItemAttributes { get; set; } = new List<AppObjectDefItemAttribute>();

    public virtual ICollection<AppObjectDefItem> AppObjectDefItems { get; set; } = new List<AppObjectDefItem>();

    public virtual ICollection<AppObjectDef> AppObjectDefs { get; set; } = new List<AppObjectDef>();

    public virtual ICollection<AppObjectExportDataFile> AppObjectExportDataFiles { get; set; } = new List<AppObjectExportDataFile>();

    public virtual ICollection<AppObjectImportDataFile> AppObjectImportDataFiles { get; set; } = new List<AppObjectImportDataFile>();

    public virtual ICollection<AppObjectInstallation> AppObjectInstallationSenderNavigations { get; set; } = new List<AppObjectInstallation>();

    public virtual ICollection<AppObjectInstallation> AppObjectInstallationUpdatesiteNavigations { get; set; } = new List<AppObjectInstallation>();

    public virtual ICollection<AppObject> AppObjects { get; set; } = new List<AppObject>();

    public virtual ICollection<AppPackageExportDataFile> AppPackageExportDataFiles { get; set; } = new List<AppPackageExportDataFile>();

    public virtual ICollection<AppPackageImportDataFile> AppPackageImportDataFiles { get; set; } = new List<AppPackageImportDataFile>();

    public virtual ICollection<AppRcvMessage> AppRcvMessages { get; set; } = new List<AppRcvMessage>();

    public virtual ICollection<AppSendMessage> AppSendMessages { get; set; } = new List<AppSendMessage>();

    public virtual ICollection<ApplicationSite> ApplicationSiteSites { get; set; } = new List<ApplicationSite>();

    public virtual ICollection<ApplicationSite> ApplicationSiteUpdatesiteNavigations { get; set; } = new List<ApplicationSite>();

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual CurrentSite? CurrentSiteSite { get; set; }

    public virtual ICollection<CurrentSite> CurrentSiteUpdatesiteNavigations { get; set; } = new List<CurrentSite>();

    public virtual ICollection<InstallationInfo> InstallationInfos { get; set; } = new List<InstallationInfo>();

    public virtual ICollection<Site> InverseUpdatesiteNavigation { get; set; } = new List<Site>();

    public virtual ICollection<LastExportRunDate> LastExportRunDates { get; set; } = new List<LastExportRunDate>();

    public virtual ICollection<LastImportRunDate> LastImportRunDates { get; set; } = new List<LastImportRunDate>();

    public virtual ICollection<ObjectTypeItem> ObjectTypeItems { get; set; } = new List<ObjectTypeItem>();

    public virtual ICollection<ObjectType> ObjectTypes { get; set; } = new List<ObjectType>();

    public virtual ICollection<PkSequence> PkSequences { get; set; } = new List<PkSequence>();

    public virtual ICollection<ProcessRunCounter> ProcessRunCounters { get; set; } = new List<ProcessRunCounter>();

    public virtual ICollection<ProcessRunLog> ProcessRunLogs { get; set; } = new List<ProcessRunLog>();

    public virtual ICollection<ProcessRun> ProcessRuns { get; set; } = new List<ProcessRun>();

    public virtual ICollection<ReplUser> ReplUsers { get; set; } = new List<ReplUser>();

    public virtual ICollection<SettingPreference> SettingPreferences { get; set; } = new List<SettingPreference>();

    public virtual ICollection<SettingSection> SettingSections { get; set; } = new List<SettingSection>();

    public virtual ICollection<SettingType> SettingTypes { get; set; } = new List<SettingType>();

    public virtual ICollection<Setting> Settings { get; set; } = new List<Setting>();

    public virtual Site? UpdatesiteNavigation { get; set; }

    public virtual VersionInfo? VersionInfoSite { get; set; }

    public virtual ICollection<VersionInfo> VersionInfoUpdatesiteNavigations { get; set; } = new List<VersionInfo>();
}
