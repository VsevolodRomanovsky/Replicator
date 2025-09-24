using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjImportTargetConfiguration: IEntityTypeConfiguration<AppObjImportTarget>
{
    public void Configure(EntityTypeBuilder<AppObjImportTarget> builder)
    {
            builder.HasKey(e => e.AppObjImportId);

            builder.ToTable("AppObjImportTarget", "Replicator");

            builder.HasIndex(e => e.DataFileId, "FK_AOIDFAOIT");

            builder.HasIndex(e => e.ProcessedBy, "FK_AOIT_ProcBy");

            builder.HasIndex(e => e.AppObjDefId, "FK_AppObjIm_FK_AppObj_AppObjEC");

            builder.HasIndex(e => e.UpdateSite, "FK_AppObjImportTarget_");

            builder.HasIndex(e => new { Datafileid = e.DataFileId, e.Deleted }, "IDX_Surv_AOIT_AOIDF");

            builder.HasIndex(e => e.DataFileId, "IX_AOIDFAOIT");

            builder.HasIndex(e => e.UpdateSite, "IX_AOIT_UpdateSite");

            builder.HasIndex(e => new { e.Processed, e.Deleted, e.Status }, "IX_Dashboard_1");

            builder.HasIndex(e => new { Lastupdated = e.LastUpdated, Updatesite = e.UpdateSite, Appobjdefid = e.AppObjDefId, Datafileid = e.DataFileId, e.Status, e.Deleted }, "IX_Perf_AOIT");

            builder.Property(e => e.AppObjImportId)
                .HasColumnName("appobjimptrgid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.AppObjDefId)
                .HasColumnName("appobjdefid");
            builder.Property(e => e.DataFileId)
                .HasColumnName("datafileid");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Failed)
                .HasPrecision(15)
                .HasColumnName("failed");
            builder.Property(e => e.Finished)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("finished");
            builder.Property(e => e.Inserted)
                .HasPrecision(15)
                .HasColumnName("inserted");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Orderno)
                .HasPrecision(10)
                .HasColumnName("orderno");
            builder.Property(e => e.Processed)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("processed");
            builder.Property(e => e.ProcessedBy)
                .HasColumnName("processedby");
            builder.Property(e => e.Started)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("started");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.Updated)
                .HasPrecision(15)
                .HasDefaultValueSql("0")
                .HasColumnName("updated");
            builder.Property(e => e.UpdateSite)
                .HasPrecision(15)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Appobjdef).WithMany(p => p.AppObjImportTargets)
                .HasForeignKey(d => d.AppObjDefId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppObjIm_FK_AppObj_AppObjEC");

            builder.HasOne(d => d.Datafile).WithMany(p => p.AppObjImportTargets)
                .HasForeignKey(d => d.DataFileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AOIDFAOIT");

            builder.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.AppObjImportTargets)
                .HasForeignKey(d => d.ProcessedBy)
                .HasConstraintName("FK_AOIT_ProcBy");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjImportTargets)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppObjImportTarget_");
    }
}