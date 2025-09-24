using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectDefItemConfiguration : IEntityTypeConfiguration<AppObjectDefItem>
{
    public void Configure(EntityTypeBuilder<AppObjectDefItem> builder)
    {
        builder.HasKey(e => e.AppObjDefItemId);

        builder.ToTable("AppObjectDefItem", "Replicator");

        builder.HasIndex(e => e.AppObjDefId, "FK_AppObjectDefForAODI");

        builder.HasIndex(e => e.UpdateSite, "FK_AppObjectDefItem_");

        builder.HasIndex(e => e.ObjTypeItemId, "FK_ObjectTypeItemForAODI");

        builder.Property(e => e.AppObjDefItemId)
            .HasColumnName("appobjdefitemid")
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.AppObjDefId)
            .HasColumnName("appobjdefid");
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
        builder.Property(e => e.ObjTypeItemId)
            .HasColumnName("objtypeitemid")
            .HasDefaultValue(new Guid("0196ca12-8091-74d1-a22d-0b6ce6eb6c6e"));
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status")
            .HasDefaultValue(0);
        builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

        builder.HasOne(d => d.Appobjdef).WithMany(p => p.AppObjectDefItems)
            .HasForeignKey(d => d.AppObjDefId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_AppObjectDefForAODI");

        builder.HasOne(d => d.Objtypeitem).WithMany(p => p.AppObjectDefItems)
            .HasForeignKey(d => d.ObjTypeItemId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ObjectTypeItemForAODI");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjectDefItems)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_AppObjectDefItem_");
    }
}