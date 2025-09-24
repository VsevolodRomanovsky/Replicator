using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class LastExportRunDateConfiguration: IEntityTypeConfiguration<LastExportRunDate>
{
    public void Configure(EntityTypeBuilder<LastExportRunDate> builder)
    {
            builder.HasKey(e => e.LastExpRunDateId);

            builder.ToTable("LastExportRunDate", "Replicator");

            builder.HasIndex(e => e.AppObjDefId, "FK_AppObjectDefForLERD");

            builder.HasIndex(e => e.DestinationSite, "FK_DestinationAppSiteForLERD");

            builder.HasIndex(e => e.UpdateSite, "FK_LastExportRunDate_");

            builder.HasIndex(e => e.SourceSite, "FK_SourceAppSiteForLERD");

            builder.Property(e => e.LastExpRunDateId)
                .HasColumnName("lastexprundateid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.AppObjDefId)
                .HasColumnName("appobjdefid");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.DestinationSite)
                .HasColumnName("destinationsite");
            builder.Property(e => e.DfType)
                .HasPrecision(2)
                .HasColumnName("dftype");
            builder.Property(e => e.Finished)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("finished");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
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

            builder.HasOne(d => d.AppObjDef).WithMany(p => p.LastExportRunDates)
                .HasForeignKey(d => d.AppObjDefId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppObjectDefForLERD");

            builder.HasOne(d => d.DestinationSiteNavigation).WithMany(p => p.LastExportRunDateDestinationsiteNavigations)
                .HasForeignKey(d => d.DestinationSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DestinationAppSiteForLERD");

            builder.HasOne(d => d.SourceSiteNavigation).WithMany(p => p.LastExportRunDateSourcesiteNavigations)
                .HasForeignKey(d => d.SourceSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SourceAppSiteForLERD");

            builder.HasOne(d => d.UpdateSiteNavigation).WithMany(p => p.LastExportRunDates)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_LastExportRunDate_");
    }
}