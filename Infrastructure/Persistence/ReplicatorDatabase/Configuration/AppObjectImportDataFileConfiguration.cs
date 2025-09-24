using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectImportDataFileConfiguration: IEntityTypeConfiguration<AppObjectImportDataFile>
{
    public void Configure(EntityTypeBuilder<AppObjectImportDataFile> builder)
    {
            builder.HasKey(e => e.DataFileId);

            builder.ToTable("AppObjectImportDataFile", "Replicator");

            builder.HasIndex(e => e.DestinationSite, "FK_AOIDF_DestinationSite");

            builder.HasIndex(e => e.PostedBy, "FK_AOIDF_PostedBy");

            builder.HasIndex(e => e.SourceSite, "FK_AOIDF_SourceSite");

            builder.HasIndex(e => e.AppObjDefId, "FK_AppObjectDefForAOIDF");

            builder.HasIndex(e => e.UpdateSite, "FK_AppObjectImportDataFile_");

            builder.HasIndex(e => new { Lastupdated = e.LastUpdated, Updatesite = e.UpdateSite, Appobjdefid = e.AppObjDefId, Sourcesite = e.SourceSite,
                Destinationsite = e.DestinationSite, e.Status, e.Deleted }, "IX_Perf_AppObjectImportDataFile");

            builder.Property(e => e.DataFileId)
                .HasColumnName("datafileid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.AppObjDefId)
                .HasColumnName("appobjdefid");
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
            builder.Property(e => e.Posted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("posted");
            builder.Property(e => e.PostedBy)
                .HasColumnName("postedby");
            builder.Property(e => e.RunDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("rundate");
            builder.Property(e => e.RunDateOffSet)
                .HasPrecision(5)
                .HasColumnName("rundateoffset");
            builder.Property(e => e.SourceSite)
                .HasColumnName("sourcesite");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Appobjdef).WithMany(p => p.AppObjectImportDataFiles)
                .HasForeignKey(d => d.AppObjDefId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppObjectDefForAOIDF");

            builder.HasOne(d => d.DestinationsiteNavigation).WithMany(p => p.AppObjectImportDataFileDestinationsiteNavigations)
                .HasForeignKey(d => d.DestinationSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AOIDF_DestinationSite");

            builder.HasOne(d => d.PostedbyNavigation).WithMany(p => p.AppObjectImportDataFiles)
                .HasForeignKey(d => d.PostedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AOIDF_PostedBy");

            builder.HasOne(d => d.SourcesiteNavigation).WithMany(p => p.AppObjectImportDataFileSourcesiteNavigations)
                .HasForeignKey(d => d.SourceSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AOIDF_SourceSite");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjectImportDataFiles)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppObjectImportDataFile_");
    }
}