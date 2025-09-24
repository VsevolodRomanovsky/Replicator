using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ProcessRunCounterConfiguration: IEntityTypeConfiguration<ProcessRunCounter>
{
    public void Configure(EntityTypeBuilder<ProcessRunCounter> builder)
    {
        builder.ToTable("ProcessRunCounter", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_ProcessRunCounter_");

        builder.HasIndex(e => e.ProcessRunId, "FK_ProcessRunForPRC");

        builder.Property(e => e.ProcessRunCounterId)
            .HasColumnName("processruncounterid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.Counter)
            .HasPrecision(38)
            .HasColumnName("counter");
        builder.Property(e => e.Countertype)
            .HasPrecision(6)
            .HasDefaultValueSql("'-1'::integer")
            .HasColumnName("countertype");
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Lastupdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.ProcessRunId)
            .HasColumnName("processrunid");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.Processrun).WithMany(p => p.ProcessRunCounters)
            .HasForeignKey(d => d.ProcessRunId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ProcessRunForPRC");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.ProcessRunCounters)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_ProcessRunCounter_");
    }
}