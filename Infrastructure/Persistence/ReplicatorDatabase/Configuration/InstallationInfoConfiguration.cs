using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class InstallationInfoConfiguration: IEntityTypeConfiguration<InstallationInfo>
{
    public void Configure(EntityTypeBuilder<InstallationInfo> builder)
    {
            builder.HasKey(e => e.AppGuid);

            builder.ToTable("InstallationInfo", "Replicator");

            builder.HasIndex(e => e.UpdateSite, "FK_InstallationInfo_");

            builder.Property(e => e.AppGuid)
                .HasColumnName("appguid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.Appname)
                .HasMaxLength(100)
                .HasColumnName("appname");
            builder.Property(e => e.Assignedusid)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("assignedusid");
            builder.Property(e => e.Dbversion)
                .HasMaxLength(30)
                .HasColumnName("dbversion");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Installed)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("installed");
            builder.Property(e => e.Lastupdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Minappversionreq)
                .HasMaxLength(30)
                .HasColumnName("minappversionreq");
            builder.Property(e => e.Resetdate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("resetdate");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");
            builder.Property(e => e.Upgradedfromversion)
                .HasMaxLength(30)
                .HasColumnName("upgradedfromversion");
            builder.Property(e => e.Usid)
                .HasMaxLength(36)
                .HasColumnName("usid");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.InstallationInfos)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_InstallationInfo_");
    }
}