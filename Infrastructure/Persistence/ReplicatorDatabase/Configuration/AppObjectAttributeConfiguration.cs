using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectAttributeConfiguration: IEntityTypeConfiguration<AppObjectAttribute>
{
    public void Configure(EntityTypeBuilder<AppObjectAttribute> builder)
    {
        builder.HasKey(e => e.AppObjAttrId);

        builder.ToTable("AppObjectAttributes", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_AppObjectAttributes_");

        builder.HasIndex(e => e.ObjectId, "FK_AppObjectHasAttrs");

        builder.Property(e => e.AppObjAttrId)
            .HasColumnName("appobjattrid")               
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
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
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.ObjectId)
            .HasColumnName("objectid");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status")
            .HasDefaultValue(0);
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.Object).WithMany(p => p.AppObjectAttributes)
            .HasForeignKey(d => d.ObjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_AppObjectHasAttrs");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjectAttributes)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_AppObjectAttributes_");
    }
}