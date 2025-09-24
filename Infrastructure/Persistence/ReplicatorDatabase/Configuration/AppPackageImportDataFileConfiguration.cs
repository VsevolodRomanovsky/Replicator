using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppPackageImportDataFileConfiguration: IEntityTypeConfiguration<AppPackageImportDataFile>
{
    public void Configure(EntityTypeBuilder<AppPackageImportDataFile> builder)
    {
            builder.HasKey(e => e.PkgDataFileId);

            builder.ToTable("AppPackageImportDataFile", "Replicator");

            builder.HasIndex(e => e.Datafileid, "FK_AOIDFForAPIDF");

            builder.HasIndex(e => e.PackageId, "FK_AppImportPackageForAPIDF");

            builder.HasIndex(e => e.UpDateSite, "FK_AppPackageImportDataFile_");

            builder.HasIndex(e => new { Packageid = e.PackageId, e.Deleted }, "IDX_Surv_APIDF_AIP");

            builder.HasIndex(e => new { e.Datafileid, e.Deleted }, "IDX_Surv_APIDF_AOIDF");

            builder.HasIndex(e => new { e.Lastupdated, Updatesite = e.UpDateSite, Packageid = e.PackageId, e.Datafileid, e.Status, e.Deleted }, "IX_Perf_AppPackageImportDataFile");

            builder.Property(e => e.PkgDataFileId)
                .HasColumnName("pkgdatafileid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Datafileid)
                .HasColumnName("datafileid");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Lastupdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.PackageId)
                .HasColumnName("packageid");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpDateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Datafile).WithMany(p => p.AppPackageImportDataFiles)
                .HasForeignKey(d => d.Datafileid)
                .HasConstraintName("FK_AOIDFForAPIDF");

            builder.HasOne(d => d.Package).WithMany(p => p.AppPackageImportDataFiles)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppImportPackageForAPIDF");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppPackageImportDataFiles)
                .HasForeignKey(d => d.UpDateSite)
                .HasConstraintName("FK_AppPackageImportDataFile_");
    }
}