using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class SettingTypeConfiguration: IEntityTypeConfiguration<SettingType>
{
    public void Configure(EntityTypeBuilder<SettingType> builder)
    {
        builder.ToTable("SettingType", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_SettingType_");

        builder.HasIndex(e => e.Typecode, "IDX_SettingType").IsUnique();

        builder.Property(e => e.SettingTypeId)
            .HasColumnName("settingtypeid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.Applicable)
            .HasPrecision(2)
            .HasColumnName("applicable");
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Lastupdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status");
        builder.Property(e => e.Typecode)
            .HasMaxLength(20)
            .HasColumnName("typecode");
        builder.Property(e => e.Typename)
            .HasMaxLength(30)
            .HasColumnName("typename");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.SettingTypes)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_SettingType_");
    }
}