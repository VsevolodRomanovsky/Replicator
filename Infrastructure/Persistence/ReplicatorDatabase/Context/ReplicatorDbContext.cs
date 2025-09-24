using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Replicator.Infrastructure;

namespace ReplicatorDatabase.Context;

public sealed class ReplicatorDbContext : DbContext, IReplicatorDbContext
{
    public DbSet<AppExportFilePackage> AppExportFilePackages { get; set; }

    public DbSet<AppExportFilePackageMessage> AppExportFilePackageMessages { get; set; }

    public DbSet<AppExportPackage> AppExportPackages { get; set; }

    public DbSet<AppImportFilePackage> AppImportFilePackages { get; set; }

    public DbSet<AppImportFilePackageMessage> AppImportFilePackageMessages { get; set; }

    public DbSet<AppImportPackage> AppImportPackages { get; set; }

    public DbSet<AppObjImportTarget> AppObjImportTargets { get; set; }

    public DbSet<AppObjImportTargetLog> AppObjImportTargetLogs { get; set; }

    public DbSet<AppObject> AppObjects { get; set; }

    public DbSet<AppObjectAttribute> AppObjectAttributes { get; set; }

    public DbSet<AppObjectDef> AppObjectDefs { get; set; }

    public DbSet<AppObjectDefAttribute> AppObjectDefAttributes { get; set; }

    public DbSet<AppObjectDefItem> AppObjectDefItems { get; set; }

    public DbSet<AppObjectDefItemAttribute> AppObjectDefItemAttributes { get; set; }

    public DbSet<AppObjectExportDataFile> AppObjectExportDataFiles { get; set; }

    public DbSet<AppObjectImportDataFile> AppObjectImportDataFiles { get; set; }

    public DbSet<AppObjectInstallation> AppObjectInstallations { get; set; }

    public DbSet<AppPackageExportDataFile> AppPackageExportDataFiles { get; set; }

    public DbSet<AppPackageImportDataFile> AppPackageImportDataFiles { get; set; }

    public DbSet<AppRcvMessage> AppRcvMessages { get; set; }

    public DbSet<AppSendMessage> AppSendMessages { get; set; }

    public DbSet<Domain.Entities.Replicator.Application> Applications { get; set; }

    public DbSet<ApplicationSite> ApplicationSites { get; set; }

    public DbSet<CurrentSite> CurrentSites { get; set; }

    public DbSet<InstallationInfo> InstallationInfos { get; set; }

    public DbSet<LastExportRunDate> LastExportRunDates { get; set; }

    public DbSet<LastImportRunDate> LastImportRunDates { get; set; }
    
    public DbSet<ObjectTree> ObjectTree { get; set; }

    public DbSet<ObjectType> ObjectTypes { get; set; }

    public DbSet<ObjectTypeItem> ObjectTypeItems { get; set; }

    public DbSet<PkSequence> PkSequences { get; set; }

    public DbSet<ProcessRun> ProcessRuns { get; set; }

    public DbSet<ProcessRunCounter> ProcessRunCounters { get; set; }

    public DbSet<ProcessRunLog> ProcessRunLogs { get; set; }

    public DbSet<ReplUser> ReplUsers { get; set; }

    public DbSet<Setting> Settings { get; set; }

    public DbSet<SettingPreference> SettingPreferences { get; set; }

    public DbSet<SettingSection> SettingSections { get; set; }

    public DbSet<SettingType> SettingTypes { get; set; }

    public DbSet<Site> Sites { get; set; }

    public DbSet<VersionInfo> VersionInfos { get; set; }
    public ReplicatorDbContext(
        DbContextOptions<ReplicatorDbContext> options)
        : base(options)
    { ;
        Database.SetCommandTimeout(3600);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Replicator");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReplicatorDbContext).Assembly);
    }
}
