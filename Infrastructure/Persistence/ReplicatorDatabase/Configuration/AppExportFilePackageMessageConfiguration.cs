using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppExportFilePackageMessageConfiguration : IEntityTypeConfiguration<AppExportFilePackageMessage>
{
    public void Configure(EntityTypeBuilder<AppExportFilePackageMessage> builder)
    {
            builder.HasKey(e => e.FilePackageMsgId);

            builder.ToTable("AppExportFilePackageMessage", "Replicator");

            builder.HasIndex(e => e.PostedBy, "FK_AEFPM_PostedBy");

            builder.HasIndex(e => e.FilePkgId, "FK_AppExportFilePackageHasMSGS");

            builder.HasIndex(e => e.UpdateSite, "FK_AppExportFilePackageMessage_");

            builder.HasIndex(e => e.MsgId, "FK_AppSendMessageForAEFPM");

            builder.Property(e => e.FilePackageMsgId)
                .HasColumnName("filepackagemsgid")               
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.FilePkgId)
                .HasColumnName("filepkgid");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.MsgId)
                .HasColumnName("msgid");
            builder.Property(e => e.Posted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("posted");
            builder.Property(e => e.PostedBy)
                .HasColumnName("postedby");
            builder.Property(e => e.Processed)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("processed");
            builder.Property(e => e.ProcessedBy)
                .HasColumnName("processedby");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Filepkg).WithMany(p => p.AppExportFilePackageMessages)
                .HasForeignKey(d => d.FilePkgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppExportFilePackageHasMSGS");

            builder.HasOne(d => d.Msg).WithMany(p => p.AppExportFilePackageMessages)
                .HasForeignKey(d => d.MsgId)
                .HasConstraintName("FK_AppSendMessageForAEFPM");

            builder.HasOne(d => d.PostedbyNavigation).WithMany(p => p.AppExportFilePackageMessagePostedbyNavigations)
                .HasForeignKey(d => d.PostedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AEFPM_PostedBy");

            builder.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.AppExportFilePackageMessageProcessedbyNavigations)
                .HasForeignKey(d => d.ProcessedBy)
                .HasConstraintName("FK_AEFPM_ProcessedBy");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppExportFilePackageMessages)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppExportFilePackageMessage_");
    }
}