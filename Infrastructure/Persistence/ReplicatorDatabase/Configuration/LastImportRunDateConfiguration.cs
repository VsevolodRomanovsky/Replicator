using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class LastImportRunDateConfiguration: IEntityTypeConfiguration<LastImportRunDate>
{
    public void Configure(EntityTypeBuilder<LastImportRunDate> builder)
    {
            builder.ToTable("LastImportRunDate", "Replicator");

            builder.HasIndex(e => e.AppObjDefId, "FK_AppObjectDefForLIRD");

            builder.HasIndex(e => e.DestinationSite, "FK_DestinationAppSiteForLIRD");

            builder.HasIndex(e => e.UpdateSite, "FK_LastImportRunDate_");

            builder.HasIndex(e => e.SourceSite, "FK_SourceAppSiteForLIRD");

            builder.Property(e => e.LastImportRunDateId)
                .HasColumnName("lastimportrundateid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.AppObjDefId)
                .HasColumnName("appobjdefid");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.DestinationSite)
                .HasColumnName("destinationsite");
            builder.Property(e => e.Lastupdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Rundate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("rundate");
            builder.Property(e => e.Rundateoffset)
                .HasPrecision(5)
                .HasColumnName("rundateoffset");
            builder.Property(e => e.SourceSite)
                .HasColumnName("sourcesite");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Appobjdef).WithMany(p => p.LastImportRunDates)
                .HasForeignKey(d => d.AppObjDefId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppObjectDefForLIRD");

            builder.HasOne(d => d.DestinationsiteNavigation).WithMany(p => p.LastImportRunDateDestinationsiteNavigations)
                .HasForeignKey(d => d.DestinationSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DestinationAppSiteForLIRD");

            builder.HasOne(d => d.SourcesiteNavigation).WithMany(p => p.LastImportRunDateSourcesiteNavigations)
                .HasForeignKey(d => d.SourceSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SourceAppSiteForLIRD");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.LastImportRunDates)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_LastImportRunDate_");
    }
}