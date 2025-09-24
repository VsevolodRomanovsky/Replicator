using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        builder.ToTable("Setting", "Replicator");

        builder.HasIndex(e => e.SettingSectionId, "FK_SettingSessionForSession");

        builder.HasIndex(e => e.UpdateSite, "FK_Setting_");

        builder.Property(e => e.SettingId)
            .HasColumnName("settingid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.Code)
            .HasMaxLength(30)
            .HasColumnName("code");
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Lastupdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Longvalue).HasColumnName("longvalue");
        builder.Property(e => e.SettingSectionId)
            .HasColumnName("settingsectionid");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");
        builder.Property(e => e.Value)
            .HasMaxLength(2000)
            .HasColumnName("value");

        builder.HasOne(d => d.Settingsection).WithMany(p => p.Settings)
            .HasForeignKey(d => d.SettingSectionId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_SettingSessionForSession");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.Settings)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_Setting_");
    }
}