using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class CurrentSiteConfiguration: IEntityTypeConfiguration<CurrentSite>
{
    public void Configure(EntityTypeBuilder<CurrentSite> builder)
    {
        builder.HasKey(e => e.SiteId);

        builder.ToTable("CurrentSite", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_CurrentSite_");

        builder.HasIndex(e => e.SiteId, "FK_SiteToSite");

        builder.Property(e => e.SiteId)
            .HasColumnName("siteid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Installed)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("installed");
        builder.Property(e => e.Lastupdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.Site).WithOne(p => p.CurrentSiteSite)
            .HasForeignKey<CurrentSite>(d => d.SiteId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_SiteToSite");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.CurrentSiteUpdatesiteNavigations)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_CurrentSite_");
    }
}