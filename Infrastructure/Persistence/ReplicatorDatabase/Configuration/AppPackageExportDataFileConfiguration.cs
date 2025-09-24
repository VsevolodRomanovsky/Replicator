using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppPackageExportDataFileConfiguration: IEntityTypeConfiguration<AppPackageExportDataFile>
{
    public void Configure(EntityTypeBuilder<AppPackageExportDataFile> builder)
    {
            builder.HasKey(e => e.PkgDataFileId);

            builder.ToTable("AppPackageExportDataFile", "Replicator");

            builder.HasIndex(e => e.DataFileId, "FK_AOEDFForAPEDF");

            builder.HasIndex(e => e.PackageId, "FK_AppExportPackageForAPEDF");

            builder.HasIndex(e => e.UpdateSite, "FK_AppPackageExportDataFile_");

            builder.HasIndex(e => new { Packageid = e.PackageId, e.Deleted }, "IDX_Surv_APEDF_AEP");

            builder.HasIndex(e => new { Datafileid = e.DataFileId, e.Deleted }, "IDX_Surv_APEDF_AOEDF");

            builder.HasIndex(e => new { Lastupdated = e.LastUpdated, Updatesite = e.UpdateSite, Packageid = e.PackageId, Datafileid = e.DataFileId, e.Status, e.Deleted }, "IX_Perf_AppPackageExportDataFile");

            builder.Property(e => e.PkgDataFileId)
                .HasColumnName("pkgdatafileid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.DataFileId)
                .HasColumnName("datafileid");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.PackageId)
                .HasColumnName("packageid");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Datafile).WithMany(p => p.AppPackageExportDataFiles)
                .HasForeignKey(d => d.DataFileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AOEDFForAPEDF");

            builder.HasOne(d => d.Package).WithMany(p => p.AppPackageExportDataFiles)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppExportPackageForAPEDF");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppPackageExportDataFiles)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppPackageExportDataFile_");
    }
}