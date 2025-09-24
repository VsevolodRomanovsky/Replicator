using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace ReplicatorDatabase.Configuration;

public class AppExportPackageConfiguration : IEntityTypeConfiguration<AppExportPackage>
{
    public void Configure(EntityTypeBuilder<AppExportPackage> builder)
    {
            builder.HasKey(e => e.PackageId);

            builder.ToTable("AppExportPackage", "Replicator");

            builder.HasIndex(e => e.DestinationSite, "FK_AEP_DestinationSite");

            builder.HasIndex(e => e.PostedBy, "FK_AEP_PostedBy");

            builder.HasIndex(e => e.ProcessedBy, "FK_AEP_ProcessedBy");

            builder.HasIndex(e => e.SourceSite, "FK_AEP_SourceSite");

            builder.HasIndex(e => e.UpdateSite, "FK_AppExportPackage_");

            builder.HasIndex(e => new { Sourcesite = e.SourceSite, Destinationsite = e.DestinationSite, e.Sequenceno }, "IDX_AEP_SSDSSN")
                .IsDescending(false, false, true)
                .HasNullSortOrder(new[] { NullSortOrder.NullsLast, NullSortOrder.NullsLast, NullSortOrder.NullsLast });

            builder.HasIndex(e => e.SourceSite, "IX_AEP_SourceSite");

            builder.HasIndex(e => new { Lastupdated = e.LastUpdated, Updatesite = e.UpdateSite, Sourcesite = e.SourceSite, Destinationsite = e.DestinationSite }, "IX_PERF_AEP")
                .IsDescending(true, false, false, false)
                .HasNullSortOrder(new[] { NullSortOrder.NullsLast, NullSortOrder.NullsLast, NullSortOrder.NullsLast, NullSortOrder.NullsLast });

            builder.Property(e => e.PackageId)
                .HasColumnName("packageid")               
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Created)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.DestinationSite)
                .HasColumnName("destinationsite");
            builder.Property(e => e.Filename)
                .HasMaxLength(255)
                .HasColumnName("filename");
            builder.Property(e => e.Filesize)
                .HasColumnName("filesize");
            builder.Property(e => e.Guid)
                .HasMaxLength(36)
                .HasColumnName("guid");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Pkgtype)
                .HasPrecision(2)
                .HasDefaultValueSql("'-1'::integer")
                .HasColumnName("pkgtype");
            builder.Property(e => e.PostedBy)
                .HasColumnName("postedby");
            builder.Property(e => e.Prevguid)
                .HasMaxLength(36)
                .HasColumnName("prevguid");
            builder.Property(e => e.Prevpkgfilename)
                .HasMaxLength(255)
                .HasColumnName("prevpkgfilename");
            builder.Property(e => e.Prevpkgno)
                .HasPrecision(15)
                .HasColumnName("prevpkgno");
            builder.Property(e => e.Processed)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("processed");
            builder.Property(e => e.ProcessedBy)
                .HasColumnName("processedby");
            builder.Property(e => e.Sequenceno)
                .HasColumnName("sequenceno");
            builder.Property(e => e.SourceSite)
                .HasColumnName("sourcesite");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.DestinationsiteNavigation).WithMany(p => p.AppExportPackageDestinationsiteNavigations)
                .HasForeignKey(d => d.DestinationSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AEP_DestinationSite");

            builder.HasOne(d => d.PostedbyNavigation).WithMany(p => p.AppExportPackagePostedbyNavigations)
                .HasForeignKey(d => d.PostedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AEP_PostedBy");

            builder.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.AppExportPackageProcessedbyNavigations)
                .HasForeignKey(d => d.ProcessedBy)
                .HasConstraintName("FK_AEP_ProcessedBy");

            builder.HasOne(d => d.SourcesiteNavigation).WithMany(p => p.AppExportPackageSourcesiteNavigations)
                .HasForeignKey(d => d.SourceSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AEP_SourceSite");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppExportPackages)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppExportPackage_");
    }
}