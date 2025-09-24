using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppSendMessageConfiguration: IEntityTypeConfiguration<AppSendMessage>
{
    public void Configure(EntityTypeBuilder<AppSendMessage> builder)
    {
            builder.HasKey(e => e.MsgId);

            builder.ToTable("AppSendMessage", "Replicator");

            builder.HasIndex(e => e.DestinationSite, "FK_ASM_DestinationSite");

            builder.HasIndex(e => e.ProcessedBy, "FK_ASM_ProcessedBy");

            builder.HasIndex(e => e.PostedBy, "FK_ASM_ReceivedBy");

            builder.HasIndex(e => e.SourceSite, "FK_ASM_SourceSite");

            builder.HasIndex(e => e.UpdateSite, "FK_AppSendMessage_");

            builder.Property(e => e.MsgId)
                .HasColumnName("msgid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.DestinationSite)
                .HasColumnName("destinationsite");
            builder.Property(e => e.Guid)
                .HasMaxLength(36)
                .HasColumnName("guid");
            builder.Property(e => e.Lastupdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Msgtype)
                .HasPrecision(2)
                .HasColumnName("msgtype");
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
            builder.Property(e => e.Serilalizedfile)
                .HasMaxLength(255)
                .HasColumnName("serilalizedfile");
            builder.Property(e => e.SourceSite)
                .HasColumnName("sourcesite");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.Subject)
                .HasMaxLength(255)
                .HasColumnName("subject");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.DestinationsiteNavigation).WithMany(p => p.AppSendMessageDestinationsiteNavigations)
                .HasForeignKey(d => d.DestinationSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ASM_DestinationSite");

            builder.HasOne(d => d.PostedbyNavigation).WithMany(p => p.AppSendMessagePostedbyNavigations)
                .HasForeignKey(d => d.PostedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ASM_ReceivedBy");

            builder.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.AppSendMessageProcessedbyNavigations)
                .HasForeignKey(d => d.ProcessedBy)
                .HasConstraintName("FK_ASM_ProcessedBy");

            builder.HasOne(d => d.SourcesiteNavigation).WithMany(p => p.AppSendMessageSourcesiteNavigations)
                .HasForeignKey(d => d.SourceSite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ASM_SourceSite");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppSendMessages)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppSendMessage_");
    }
}