using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppImportFilePackageConfiguration: IEntityTypeConfiguration<AppImportFilePackage>
{
    public void Configure(EntityTypeBuilder<AppImportFilePackage> builder)
    {
            builder.HasKey(e => e.FilePkgId);

            builder.ToTable("AppImportFilePackage", "Replicator");

            builder.HasIndex(e => e.ReceivedBy, "FK_AIFP_ProcessedBy");

            builder.HasIndex(e => e.UpdateSite, "FK_AppImportFilePackage_");

            builder.HasIndex(e => e.PackageId, "FK_AppImportPackageForAIFP");

            builder.HasIndex(e => new { Packageid = e.PackageId, e.Deleted }, "IDX_Surv_AIFP_AIP");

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
            builder.Property(e => e.Received)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("received");
            builder.Property(e => e.ReceivedBy)
                .HasColumnName("receivedby");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Package).WithMany(p => p.AppImportFilePackages)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppImportPackageForAIFP");

            builder.HasOne(d => d.ReceivedbyNavigation).WithMany(p => p.AppImportFilePackages)
                .HasForeignKey(d => d.ReceivedBy)
                .HasConstraintName("FK_AIFP_ProcessedBy");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppImportFilePackages)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppImportFilePackage_");
    }
}