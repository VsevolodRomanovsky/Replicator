using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class AppObjectInstallationConfiguration: IEntityTypeConfiguration<AppObjectInstallation>
{
    public void Configure(EntityTypeBuilder<AppObjectInstallation> builder)
    {
            builder.HasKey(e => e.AppObjInstId);

            builder.ToTable("AppObjectInstallation", "Replicator");

            builder.HasIndex(e => e.ObjectId, "FK_AppObjectForAOI");

            builder.HasIndex(e => e.UpdateSite, "FK_AppObjectInstallation_");

            builder.HasIndex(e => e.AppSiteId, "FK_ApplicationSiteForAOI");

            builder.HasIndex(e => e.Sender, "FK_SiteForAOI");

            builder.Property(e => e.AppObjInstId)
                .HasColumnName("appobjinstid")                
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.AppSiteId)
                .HasColumnName("appsiteid");
            builder.Property(e => e.Behaviour)
                .HasPrecision(1)
                .HasDefaultValueSql("4")
                .HasColumnName("behaviour");
            builder.Property(e => e.Created)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
            builder.Property(e => e.Direction)
                .HasPrecision(2)
                .HasColumnName("direction");
            builder.Property(e => e.Installed)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("installed");
            builder.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastupdated");
            builder.Property(e => e.Nextrundate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("nextrundate");
            builder.Property(e => e.ObjectId)
                .HasColumnName("objectid");
            builder.Property(e => e.Remotenextrundate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("remotenextrundate");
            builder.Property(e => e.Sender)
                .HasColumnName("sender");
            builder.Property(e => e.Startupdate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("startupdate");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Appsite).WithMany(p => p.AppObjectInstallations)
                .HasForeignKey(d => d.AppSiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApplicationSiteForAOI");

            builder.HasOne(d => d.Object).WithMany(p => p.AppObjectInstallations)
                .HasForeignKey(d => d.ObjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppObjectForAOI");

            builder.HasOne(d => d.SenderNavigation).WithMany(p => p.AppObjectInstallationSenderNavigations)
                .HasForeignKey(d => d.Sender)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SiteForAOI");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.AppObjectInstallationUpdatesiteNavigations)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_AppObjectInstallation_");
    }
}