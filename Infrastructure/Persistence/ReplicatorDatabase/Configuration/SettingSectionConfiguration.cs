using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class SettingSectionConfiguration: IEntityTypeConfiguration<SettingSection>
{
    public void Configure(EntityTypeBuilder<SettingSection> builder)
    {
            builder.ToTable("SettingSection", "Replicator");

            builder.HasIndex(e => e.SettingTypeId, "FK_SettingSectionIsOfType");

            builder.HasIndex(e => e.UpdateSite, "FK_SettingSection_");

            builder.Property(e => e.SettingSectionId)
                .HasColumnName("settingsectionid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            builder.Property(e => e.ParentId)
                .HasColumnName("parentid");
            builder.Property(e => e.SectionType)
                .HasPrecision(1)
                .HasColumnName("sectiontype");
            builder.Property(e => e.SettingTypeId)
                .HasColumnName("settingtypeid");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Settingtype).WithMany(p => p.SettingSections)
                .HasForeignKey(d => d.SettingTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SettingSectionIsOfType");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.SettingSections)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_SettingSection_");
    }
}