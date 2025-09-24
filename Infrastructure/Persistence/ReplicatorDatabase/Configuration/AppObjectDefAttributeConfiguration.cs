using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectDefAttributeConfiguration: IEntityTypeConfiguration<AppObjectDefAttribute>
{
    public void Configure(EntityTypeBuilder<AppObjectDefAttribute> builder)
    {
        builder.HasKey(e => e.AppObjDefAttrId).HasName("PK_AppObjectDefAttr");

        builder.ToTable("AppObjectDefAttributes", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_AppObjectDefAttributes_");

        builder.HasIndex(e => e.AppObjDefId, "FK_AppObjectDefHasAttrs");

        builder.Property(e => e.AppObjDefAttrId)
            .HasColumnName("appobjdefattrid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.AppObjDefId)
            .HasColumnName("appobjdefid");
        builder.Property(e => e.Code)
            .HasMaxLength(20)
            .HasColumnName("attrcode");
        builder.Property(e => e.Attrlongvalue).HasColumnName("attrlongvalue");
        builder.Property(e => e.Value)
            .HasMaxLength(2000)
            .HasColumnName("attrvalue");
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.LastUpdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status")
            .HasDefaultValue(0);
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.AppObjDef).WithMany(p => p.AppObjectDefAttributes)
            .HasForeignKey(d => d.AppObjDefId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_AppObjectDefHasAttrs");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjectDefAttributes)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_AppObjectDefAttributes_");
    }
}