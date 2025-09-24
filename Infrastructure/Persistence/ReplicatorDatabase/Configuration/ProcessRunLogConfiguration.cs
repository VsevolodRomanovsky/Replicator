using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ProcessRunLogConfiguration: IEntityTypeConfiguration<ProcessRunLog>
{
    public void Configure(EntityTypeBuilder<ProcessRunLog> builder)
    {
            builder.HasKey(e => e.ProcRunLogId);

            builder.ToTable("ProcessRunLog", "Replicator");

            builder.HasIndex(e => e.ProcessRunId, "FK_ProcessRunForPRL");

            builder.HasIndex(e => e.UpdateSite, "FK_ProcessRunLog_");

            builder.HasIndex(e => e.LoggedBy, "FK_ProcessRunLog_LoggedBy");

            builder.HasIndex(e => new { Processrunid = e.ProcessRunId, e.Logged, e.Deleted, Logtype = e.LogType }, "IDX_Surv_ProcessRunLog");

            builder.HasIndex(e => e.LoggedBy, "IX_ProcessRunLog_LoggedBy");

            builder.Property(e => e.ProcRunLogId)
                .HasColumnName("procrunlogid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Description).HasColumnName("description");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Logged)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("logged");
            builder.Property(e => e.LoggedBy)
                .HasColumnName("loggedby");
            builder.Property(e => e.LoggedOffSet)
                .HasPrecision(5)
                .HasColumnName("loggedoffset");
            builder.Property(e => e.LogMessage)
                .HasMaxLength(2000)
                .HasColumnName("logmessage");
            builder.Property(e => e.LogType)
                .HasPrecision(2)
                .HasColumnName("logtype");
            builder.Property(e => e.ProcessRunId)
                .HasColumnName("processrunid");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.LoggedbyNavigation).WithMany(p => p.ProcessRunLogs)
                .HasForeignKey(d => d.LoggedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProcessRunLog_LoggedBy");

            builder.HasOne(d => d.Processrun).WithMany(p => p.ProcessRunLogs)
                .HasForeignKey(d => d.ProcessRunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProcessRunForPRL");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.ProcessRunLogs)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_ProcessRunLog_");
    }
}