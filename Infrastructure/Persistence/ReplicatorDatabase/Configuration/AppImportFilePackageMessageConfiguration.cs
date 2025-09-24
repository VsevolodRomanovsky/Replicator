using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppImportFilePackageMessageConfiguration: IEntityTypeConfiguration<AppImportFilePackageMessage>
{
    public void Configure(EntityTypeBuilder<AppImportFilePackageMessage> builder)
    {
            builder.HasKey(e => e.FilePackageMsgId);

            builder.ToTable("AppImportFilePackageMessage", "Replicator");

            builder.HasIndex(e => e.UpdateSite, "FK_AppImportFilePackageMessage_");

            builder.HasIndex(e => e.FilePkgId, "FK_AppImportPackageForAIFPM");

            builder.HasIndex(e => e.MsgId, "FK_AppRcvMessageForAIFPM");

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
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Filepkg).WithMany(p => p.AppImportFilePackageMessages)
                .HasForeignKey(d => d.FilePkgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppImportPackageForAIFPM");

            builder.HasOne(d => d.Msg).WithMany(p => p.AppImportFilePackageMessages)
                .HasForeignKey(d => d.MsgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppRcvMessageForAIFPM");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppImportFilePackageMessages)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppImportFilePackageMessage_");
    }
}