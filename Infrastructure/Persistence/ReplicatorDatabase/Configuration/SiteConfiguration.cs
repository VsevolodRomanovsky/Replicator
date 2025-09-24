using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class SiteConfiguration: IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> builder)
    {
        builder.ToTable("Site", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_Site_");

        builder.Property(e => e.SiteId)
            .HasColumnName("siteid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.DefMailAddress)
            .HasMaxLength(50)
            .HasColumnName("defmailaddress");
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Description)
            .HasMaxLength(255)
            .HasColumnName("description");
        builder.Property(e => e.Guid)
            .HasMaxLength(36)
            .HasColumnName("guid");
        builder.Property(e => e.Initialized)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("initialized");
        builder.Property(e => e.LastUpdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Quarantinedate)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("quarantinedate");
        builder.Property(e => e.SiteName)
            .HasMaxLength(50)
            .HasColumnName("sitename");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.InverseUpdatesiteNavigation)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_Site_");
    }
}