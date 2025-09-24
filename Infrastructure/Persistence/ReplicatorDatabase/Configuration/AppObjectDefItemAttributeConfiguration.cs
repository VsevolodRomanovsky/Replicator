using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectDefItemAttributeConfiguration: IEntityTypeConfiguration<AppObjectDefItemAttribute>
{
    public void Configure(EntityTypeBuilder<AppObjectDefItemAttribute> builder)
    {
        builder.HasKey(e => e.AppObjDefItemAttrId);

        builder.ToTable("AppObjectDefItemAttributes", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_AppObjectDefItemAttributes_");

        builder.HasIndex(e => e.AppObjDefItemId, "FK_AppObjectDefItemHasAttrs");

        builder.Property(e => e.AppObjDefItemAttrId)
            .HasColumnName("appobjdefitemattrid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.AppObjDefItemId)
            .HasColumnName("appobjdefitemid");
        builder.Property(e => e.Code)
            .HasMaxLength(20)
            .HasColumnName("attrcode");
        builder.Property(e => e.AttrLongValue).HasColumnName("attrlongvalue");
        builder.Property(e => e.Value)
            .HasMaxLength(2000)
            .HasColumnName("attrvalue");
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.LastUpdated)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated")
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status")
            .HasDefaultValue(0);
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.AppObjDefItem).WithMany(p => p.AppObjectDefItemAttributes)
            .HasForeignKey(d => d.AppObjDefItemId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_AppObjectDefItemHasAttrs");

        builder.HasOne(d => d.UpdateSiteNavigation).WithMany(p => p.AppObjectDefItemAttributes)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_AppObjectDefItemAttributes_");
    }
}