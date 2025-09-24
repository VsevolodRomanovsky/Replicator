using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ProcessRunConfiguration: IEntityTypeConfiguration<ProcessRun>
{
    public void Configure(EntityTypeBuilder<ProcessRun> builder)
    {
            builder.ToTable("ProcessRun", "Replicator");

            builder.HasIndex(e => e.DestinationSite, "FK_DestinationAppSiteForPR");

            builder.HasIndex(e => e.UpdateSite, "FK_ProcessRun_");

            builder.HasIndex(e => e.SourceSite, "FK_SourceAppSiteForPR");

            builder.Property(e => e.ProcessRunId)
                .HasColumnName("processrunid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Description)
                .HasMaxLength(2000)
                .HasColumnName("description");
            builder.Property(e => e.DestinationSite)
                .HasColumnName("destinationsite");
            builder.Property(e => e.Finished)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("finished");
            builder.Property(e => e.Finishedoffset)
                .HasPrecision(5)
                .HasColumnName("finishedoffset");
            builder.Property(e => e.Lastupdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            builder.Property(e => e.Overallresult)
                .HasPrecision(2)
                .HasColumnName("overallresult");
            builder.Property(e => e.Processtiming)
                .HasPrecision(2)
                .HasColumnName("processtiming");
            builder.Property(e => e.Processtype)
                .HasPrecision(4)
                .HasColumnName("processtype");
            builder.Property(e => e.SourceSite)
                .HasColumnName("sourcesite");
            builder.Property(e => e.Started)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("started");
            builder.Property(e => e.Startedoffset)
                .HasPrecision(5)
                .HasColumnName("startedoffset");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.DestinationsiteNavigation).WithMany(p => p.ProcessRunDestinationsiteNavigations)
                .HasForeignKey(d => d.DestinationSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DestinationAppSiteForPR");

            builder.HasOne(d => d.SourcesiteNavigation).WithMany(p => p.ProcessRunSourcesiteNavigations)
                .HasForeignKey(d => d.SourceSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SourceAppSiteForPR");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.ProcessRuns)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_ProcessRun_");
    }
}