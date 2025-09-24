using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectDefConfiguration : IEntityTypeConfiguration<AppObjectDef>
{
    public void Configure(EntityTypeBuilder<AppObjectDef> builder)
    {
        builder.HasKey(e => e.AppObjDefId);
        builder.ToTable("AppObjectDef", "Replicator");
        builder.HasIndex(e => e.ParentAppObjDefId, "FK_AppObjectDefHasParent");
        builder.HasIndex(e => e.UpdateSite, "FK_AppObjectDef_");
        builder.HasIndex(e => e.ObjectId, "FK_AppObjectHasDefs");
        builder.HasIndex(e => e.AppObjDefId, "IX_AppObjectDef_appobjdefid").IsUnique();
        builder.Property(e => e.AppObjDefId)
            .HasColumnName("appobjdefid")
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.Deftype)
            .HasPrecision(1)
            .HasDefaultValueSql("1")
            .HasColumnName("deftype");
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Description)
            .HasMaxLength(255)
            .HasColumnName("description");
        builder.Property(e => e.Guid)
            .HasMaxLength(36)
            .HasColumnName("guid");
        builder.Property(e => e.LastUpdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Name)
            .HasMaxLength(50)
            .HasColumnName("name");
        builder.Property(e => e.ObjectId)
            .HasColumnName("objectid");
        builder.Property(e => e.OrderNo)
            .HasPrecision(10)
            .HasColumnName("orderno")
        .HasDefaultValue(0);
        builder.Property(e => e.ParentAppObjDefId)
                .HasColumnName("parentappobjdefid");
        builder.Property(e => e.Parentveraodefid)
            .HasPrecision(15)
            .HasColumnName("parentveraodefid");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status")
            .HasDefaultValue(0);
        builder.Property(e => e.UpdateSite)
            .HasPrecision(15)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.Object).WithMany(p => p.AppObjectDefs)
            .HasForeignKey(d => d.ObjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_AppObjectHasDefs");

        builder.HasOne(d => d.ParentAppObjDef).WithMany(p => p.InverseParentappobjdef)
            .HasForeignKey(d => d.ParentAppObjDefId)
            .HasConstraintName("FK_AppObjectDefHasParent");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjectDefs)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_AppObjectDef_");
    }
}