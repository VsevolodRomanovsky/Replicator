using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectExportDataFileConfiguration: IEntityTypeConfiguration<AppObjectExportDataFile>
{
    public void Configure(EntityTypeBuilder<AppObjectExportDataFile> builder)
    {
            builder.HasKey(e => e.DataFileId);

            builder.ToTable("AppObjectExportDataFile", "Replicator");

            builder.HasIndex(e => e.DestinationSite, "FK_AOEDF_DestinationSite");

            builder.HasIndex(e => e.PostedBy, "FK_AOEDF_PostedBy");

            builder.HasIndex(e => e.ProcessedBy, "FK_AOEDF_ProcessedBy");

            builder.HasIndex(e => e.Sourcesite, "FK_AOEDF_SourceSite");

            builder.HasIndex(e => e.AppObjDefId, "FK_AppObjectDefForAOEDF");

            builder.HasIndex(e => e.UpdateSite, "FK_AppObjectExportDataFile_");

            builder.HasIndex(e => new { Appobjdefid = e.AppObjDefId, e.Sourcesite, Destinationsite = e.DestinationSite, e.Rundate, e.Dftype }, "IDX_AppObjectExportDataFile");

            builder.HasIndex(e => new { e.Processed, e.Sourcesite, Destinationsite = e.DestinationSite, e.Guid, e.Rundate }, "IX_Dashboard_2");

            builder.HasIndex(e => new { e.Deleted, e.Created, e.Status, e.Sourcesite }, "IX_Dashboard_3");

            builder.HasIndex(e => new { Lastupdated = e.LastUpdated, e.UpdateSite, Appobjdefid = e.AppObjDefId, e.Sourcesite,
                Destinationsite = e.DestinationSite, e.Status, e.Deleted }, "IX_Perf_AppObjectExportDataFile");

            builder.Property(e => e.DataFileId)
                .HasColumnName("datafileid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.AppObjDefId)
                .HasColumnName("appobjdefid");
            builder.Property(e => e.Checksum)
                .HasPrecision(15)
                .HasColumnName("checksum");
            builder.Property(e => e.Created)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created");
            builder.Property(e => e.Datafile)
                .HasMaxLength(255)
                .HasColumnName("datafile");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.DestinationSite)
                .HasColumnName("destinationsite");
            builder.Property(e => e.Dftype)
                .HasPrecision(2)
                .HasDefaultValueSql("'-1'::integer")
                .HasColumnName("dftype");
            builder.Property(e => e.Filesize)
                .HasPrecision(15)
                .HasColumnName("filesize");
            builder.Property(e => e.Finished)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("finished");
            builder.Property(e => e.Guid)
                .HasMaxLength(36)
                .HasColumnName("guid");
            builder.Property(e => e.Items)
                .HasPrecision(15)
                .HasColumnName("items");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.PostedBy)
                .HasColumnName("postedby");
            builder.Property(e => e.Processed)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("processed");
            builder.Property(e => e.ProcessedBy)
                .HasColumnName("processedby");
            builder.Property(e => e.Rundate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("rundate");
            builder.Property(e => e.Rundateoffset)
                .HasPrecision(5)
                .HasColumnName("rundateoffset");
            builder.Property(e => e.Sourcesite)
                .HasColumnName("sourcesite");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Appobjdef).WithMany(p => p.AppObjectExportDataFiles)
                .HasForeignKey(d => d.AppObjDefId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppObjectDefForAOEDF");

            builder.HasOne(d => d.DestinationsiteNavigation).WithMany(p => p.AppObjectExportDataFileDestinationsiteNavigations)
                .HasForeignKey(d => d.DestinationSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AOEDF_DestinationSite");

            builder.HasOne(d => d.PostedbyNavigation).WithMany(p => p.AppObjectExportDataFilePostedbyNavigations)
                .HasForeignKey(d => d.PostedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AOEDF_PostedBy");

            builder.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.AppObjectExportDataFileProcessedbyNavigations)
                .HasForeignKey(d => d.ProcessedBy)
                .HasConstraintName("FK_AOEDF_ProcessedBy");

            builder.HasOne(d => d.SourcesiteNavigation).WithMany(p => p.AppObjectExportDataFileSourcesiteNavigations)
                .HasForeignKey(d => d.Sourcesite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AOEDF_SourceSite");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjectExportDataFiles)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppObjectExportDataFile_");
    }
}