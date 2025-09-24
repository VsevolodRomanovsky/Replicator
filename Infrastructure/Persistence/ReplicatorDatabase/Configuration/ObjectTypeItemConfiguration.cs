using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ObjectTypeItemConfiguration: IEntityTypeConfiguration<ObjectTypeItem>
{
    public void Configure(EntityTypeBuilder<ObjectTypeItem> builder)
    {
        builder.HasKey(e => e.ObjTypeItemId);

        builder.ToTable("ObjectTypeItem", "Replicator");

        builder.HasIndex(e => e.ObjectTypeId, "FK_ObjectTypeForOTI");

        builder.HasIndex(e => e.UpdateSite, "FK_ObjectTypeItem_");

        builder.HasIndex(e => e.ItemCode, "IDX_ObjectTypeItem");

        builder.Property(e => e.ObjTypeItemId)
            .HasColumnName("objtypeitemid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.ItemCode)
            .HasMaxLength(20)
            .HasColumnName("itemcode");
        builder.Property(e => e.ItemName)
            .HasMaxLength(30)
            .HasColumnName("itemname");
        builder.Property(e => e.LastUpdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.ObjectTypeId)
            .HasColumnName("objecttypeid");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasDefaultValueSql("0")
            .HasColumnName("status");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.Objecttype).WithMany(p => p.ObjectTypeItems)
            .HasForeignKey(d => d.ObjectTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ObjectTypeForOTI");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.ObjectTypeItems)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_ObjectTypeItem_");
    }
}