using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class VersionInfoConfiguration: IEntityTypeConfiguration<VersionInfo>
{
    public void Configure(EntityTypeBuilder<VersionInfo> builder)
    {
            builder.HasKey(e => e.SiteId);

            builder.ToTable("VersionInfo", "Replicator");

            builder.HasIndex(e => e.SiteId, "FK_SiteForVI");

            builder.HasIndex(e => e.Updatesite, "FK_VersionInfo_");

            builder.Property(e => e.SiteId)
                .HasColumnName("siteid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Assignedusid)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("assignedusid");
            builder.Property(e => e.Currentusid)
                .HasMaxLength(36)
                .HasColumnName("currentusid");
            builder.Property(e => e.Dbversion)
                .HasMaxLength(30)
                .HasColumnName("dbversion");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Expirydate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("expirydate");
            builder.Property(e => e.Lastupdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Licensetype)
                .HasPrecision(1)
                .HasDefaultValueSql("'-1'::integer")
                .HasColumnName("licensetype");
            builder.Property(e => e.Nextusid)
                .HasMaxLength(36)
                .HasColumnName("nextusid");
            builder.Property(e => e.Pkmultiplier)
                .HasPrecision(7)
                .HasColumnName("pkmultiplier");
            builder.Property(e => e.Resetdate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("resetdate");
            builder.Property(e => e.Sitetype)
                .HasPrecision(7)
                .HasColumnName("sitetype");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.Updatesite)
                .HasColumnName("updatesite");
            builder.Property(e => e.Upgradedfromversion)
                .HasMaxLength(30)
                .HasColumnName("upgradedfromversion");

            builder.HasOne(d => d.Site).WithOne(p => p.VersionInfoSite)
                .HasForeignKey<VersionInfo>(d => d.SiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SiteForVI");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.VersionInfoUpdatesiteNavigations)
                .HasForeignKey(d => d.Updatesite)
                .HasConstraintName("FK_VersionInfo_");
    }
}