using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectConfiguration : IEntityTypeConfiguration<AppObject>
{
    public void Configure(EntityTypeBuilder<AppObject> builder)
    {
        builder.HasKey(e => e.ObjectId);

        builder.ToTable("AppObject", "Replicator");

        builder.HasIndex(e => e.Versionof, "FK_AppObjectHasParent");

        builder.HasIndex(e => e.ObjectTypeId, "FK_AppObjectIsOfType");

        builder.HasIndex(e => e.UpdateSite, "FK_AppObject_");

        builder.HasIndex(e => e.ApplicationId, "FK_ApplicationForAppObject");

        builder.Property(e => e.ObjectId)
            .HasColumnName("objectid")
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.ApplicationId)
            .HasColumnName("applicationid");
        builder.Property(e => e.Datetimekind)
            .HasPrecision(1)
            .HasColumnName("datetimekind")
            .HasDefaultValue(0);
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
        builder.Property(e => e.ObjectTypeId)
            .HasColumnName("objecttypeid")
            .HasDefaultValue(new Guid("0196ca11-b75c-7120-bfff-08d1f4f4b4e8"));
        builder.Property(e => e.Objstatus)
            .HasPrecision(1)
            .HasColumnName("objstatus")
            .HasDefaultValue(0);
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status")
            .HasDefaultValue(0);
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");
        builder.Property(e => e.Version)
            .HasMaxLength(10)
            .HasColumnName("version")
            .HasDefaultValue(1);
        builder.Property(e => e.Versionof)
            .HasColumnName("versionof");

        builder.HasOne(d => d.Application).WithMany(p => p.AppObjects)
            .HasForeignKey(d => d.ApplicationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ApplicationForAppObject");

        builder.HasOne(d => d.Objecttype).WithMany(p => p.AppObjects)
            .HasForeignKey(d => d.ObjectTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_AppObjectIsOfType");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjects)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_AppObject_");

        builder.HasOne(d => d.VersionofNavigation).WithMany(p => p.InverseVersionofNavigation)
            .HasForeignKey(d => d.Versionof)
            .HasConstraintName("FK_AppObjectHasParent");
    }
}