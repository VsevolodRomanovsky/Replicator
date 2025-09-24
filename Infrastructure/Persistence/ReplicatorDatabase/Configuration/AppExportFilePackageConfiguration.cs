using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppExportFilePackageConfiguration : IEntityTypeConfiguration<AppExportFilePackage>
{
    public void Configure(EntityTypeBuilder<AppExportFilePackage> builder)
    {
            builder.HasKey(e => e.FilePkgId);

            builder.ToTable("AppExportFilePackage", "Replicator");

            builder.HasIndex(e => e.UpdateSite, "FK_AppExportFilePackage_");

            builder.HasIndex(e => e.PackageId, "FK_AppExportPackageHasFiles");

            builder.HasIndex(e => e.Filename, "IDX_AppExportFilePackage");

            builder.HasIndex(e => new { Packageid = e.PackageId, e.Deleted }, "IDX_Surv_AEFP_AEP");

            builder.Property(e => e.FilePkgId)
               .HasColumnName("filepkgid")
               .HasDefaultValueSql("pg_uuid_v7()")
               .IsRequired();
            builder.Property(e => e.Created)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Filename)
                .HasMaxLength(255)
                .HasColumnName("filename");
            builder.Property(e => e.Guid)
                .HasMaxLength(36)
                .HasColumnName("guid");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.PackageId)
                .HasColumnName("packageid");
            builder.Property(e => e.Positionno)
                .HasPrecision(5)
                .HasColumnName("positionno");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasPrecision(15)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Package).WithMany(p => p.AppExportFilePackages)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppExportPackageHasFiles");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppExportFilePackages)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppExportFilePackage_");
    }
}