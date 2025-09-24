using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class SettingPreferenceConfiguration: IEntityTypeConfiguration<SettingPreference>
{
    public void Configure(EntityTypeBuilder<SettingPreference> builder)
    {
            builder.ToTable("SettingPreference", "Replicator");

            builder.HasIndex(e => e.SettingTypeId, "FK_SettingPreferenceIsOfType");

            builder.HasIndex(e => e.UpdateSite, "FK_SettingPreference_");

            builder.HasIndex(e => e.SettingSectionId, "FK_SettingSectionForSP");

            builder.Property(e => e.SettingPreferenceId)
                .HasColumnName("settingpreferenceid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Lastupdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.ParentId)
                .HasColumnName("parentid");
            builder.Property(e => e.SectionType)
                .HasPrecision(1)
                .HasColumnName("sectiontype");
            builder.Property(e => e.SettingSectionId)
                .HasColumnName("settingsectionid");
            builder.Property(e => e.SettingTypeId)
                .HasColumnName("settingtypeid");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Settingsection).WithMany(p => p.SettingPreferences)
                .HasForeignKey(d => d.SettingSectionId)
                .HasConstraintName("FK_SettingSectionForSP");

            builder.HasOne(d => d.Settingtype).WithMany(p => p.SettingPreferences)
                .HasForeignKey(d => d.SettingTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SettingPreferenceIsOfType");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.SettingPreferences)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_SettingPreference_");
    }
}