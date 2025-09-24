using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjImportTargetLogConfiguration: IEntityTypeConfiguration<AppObjImportTargetLog>
{
    public void Configure(EntityTypeBuilder<AppObjImportTargetLog> builder)
    {
            builder.HasKey(e => e.AppObjImportTargetLogId);

            builder.ToTable("AppObjImportTargetLog", "Replicator");

            builder.HasIndex(e => e.AppObjImptrGId, "FK_AppObjImportTargetForAOITE");

            builder.HasIndex(e => e.UpdateSite, "FK_AppObjImportTargetLog_");

            builder.HasIndex(e => e.ProcRunLogId, "FK_ProcessRunLogForAOITE");

            builder.Property(e => e.AppObjImportTargetLogId)
                .HasColumnName("appobjimptrglogid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.AppObjImptrGId)
                .HasColumnName("appobjimptrgid");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Errtype)
                .HasMaxLength(50)
                .HasColumnName("errtype");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.ProcRunLogId)
                .HasColumnName("procrunlogid");
            builder.Property(e => e.Rowcontent).HasColumnName("rowcontent");
            builder.Property(e => e.Rownumber)
                .HasPrecision(15)
                .HasColumnName("rownumber");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Appobjimptrg).WithMany(p => p.AppObjImportTargetLogs)
                .HasForeignKey(d => d.AppObjImptrGId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppObjImportTargetForAOITE");

            builder.HasOne(d => d.Procrunlog).WithMany(p => p.AppObjImportTargetLogs)
                .HasForeignKey(d => d.ProcRunLogId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProcessRunLogForAOITE");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjImportTargetLogs)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppObjImportTargetLog_");
    }
}