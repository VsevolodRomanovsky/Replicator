using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ObjectTypeConfiguration: IEntityTypeConfiguration<ObjectType>
{
    public void Configure(EntityTypeBuilder<ObjectType> builder)
    {
        builder.ToTable("ObjectType", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_ObjectType_");

        builder.HasIndex(e => e.Typecode, "IDX_ObjectType");

        builder.Property(e => e.ObjectTypeId)
            .HasColumnName("objecttypeid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Lastupdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasDefaultValueSql("0")
            .HasColumnName("status");
        builder.Property(e => e.Typecode)
            .HasMaxLength(20)
            .HasColumnName("typecode");
        builder.Property(e => e.Typename)
            .HasMaxLength(30)
            .HasColumnName("typename");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.ObjectTypes)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_ObjectType_");
    }
}