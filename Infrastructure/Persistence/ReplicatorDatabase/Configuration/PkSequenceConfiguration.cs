using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class PkSequenceConfiguration: IEntityTypeConfiguration<PkSequence>
{
    public void Configure(EntityTypeBuilder<PkSequence> builder)
    {
        builder.HasKey(e => e.ObjectName);

        builder.ToTable("PkSequence", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_PkSequence_");

        builder.Property(e => e.ObjectName)
            .HasMaxLength(200)
            .HasColumnName("objectname");
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Lastsequence)
            .HasPrecision(15)
            .HasColumnName("lastsequence");
        builder.Property(e => e.Lastupdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.PkSequences)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_PkSequence_");
    }
}