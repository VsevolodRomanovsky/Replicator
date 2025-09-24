using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace ReplicatorDatabase.Configuration;

public class AppImportPackageConfiguration: IEntityTypeConfiguration<AppImportPackage>
{
    public void Configure(EntityTypeBuilder<AppImportPackage> builder)
    {
            builder.HasKey(e => e.PackageId);

            builder.ToTable("AppImportPackage", "Replicator");

            builder.HasIndex(e => e.DestinationSite, "FK_AIP_DestinationSite");

            builder.HasIndex(e => e.JoinedBy, "FK_AIP_JoinedBy");

            builder.HasIndex(e => e.PostedBy, "FK_AIP_PostedBy");

            builder.HasIndex(e => e.ProcessedBy, "FK_AIP_ProcessedBy");

            builder.HasIndex(e => e.SourceSite, "FK_AIP_SourceSite");

            builder.HasIndex(e => e.UpdateSite, "FK_AppImportPackage_");

            builder.HasIndex(e => new { Sourcesite = e.SourceSite, Destinationsite = e.DestinationSite, e.Sequenceno }, "IDX_AIP_SSDSSN")
                .IsDescending(false, false, true)
                .HasNullSortOrder(new[] { NullSortOrder.NullsLast, NullSortOrder.NullsLast, NullSortOrder.NullsLast });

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
                .HasPrecision(15)
                .HasColumnName("filesize");
            builder.Property(e => e.Guid)
                .HasMaxLength(36)
                .HasColumnName("guid");
            builder.Property(e => e.Joined)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("joined");
            builder.Property(e => e.JoinedBy)
                .HasColumnName("joinedby");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Pkgtype)
                .HasPrecision(2)
                .HasDefaultValueSql("'-1'::integer")
                .HasColumnName("pkgtype");
            builder.Property(e => e.Posted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("posted");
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
                .HasPrecision(15)
                .HasColumnName("sequenceno");
            builder.Property(e => e.SourceSite)
                .HasColumnName("sourcesite");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.DestinationsiteNavigation).WithMany(p => p.AppImportPackageDestinationsiteNavigations)
                .HasForeignKey(d => d.DestinationSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIP_DestinationSite");

            builder.HasOne(d => d.JoinedbyNavigation).WithMany(p => p.AppImportPackageJoinedbyNavigations)
                .HasForeignKey(d => d.JoinedBy)
                .HasConstraintName("FK_AIP_JoinedBy");

            builder.HasOne(d => d.PostedbyNavigation).WithMany(p => p.AppImportPackagePostedbyNavigations)
                .HasForeignKey(d => d.PostedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIP_PostedBy");

            builder.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.AppImportPackageProcessedbyNavigations)
                .HasForeignKey(d => d.ProcessedBy)
                .HasConstraintName("FK_AIP_ProcessedBy");

            builder.HasOne(d => d.SourcesiteNavigation).WithMany(p => p.AppImportPackageSourcesiteNavigations)
                .HasForeignKey(d => d.SourceSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIP_SourceSite");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppImportPackages)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppImportPackage_");
    }
}