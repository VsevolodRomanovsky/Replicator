using Domain.Entities;
using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ApplicationSiteConfiguration: IEntityTypeConfiguration<ApplicationSite>
{
    public void Configure(EntityTypeBuilder<ApplicationSite> builder)
    {
            builder.HasKey(e => e.AppSiteId);

            builder.ToTable("ApplicationSite", "Replicator");

            builder.HasIndex(e => e.ApplicationId, "FK_ApplicationForAS");

            builder.HasIndex(e => e.ParentAppSiteId, "FK_ApplicationSiteHasParent");

            builder.HasIndex(e => e.UpdateSite, "FK_ApplicationSite_");

            builder.HasIndex(e => e.SiteId, "FK_SiteForApplicationSite");

            builder.Property(e => e.AppSiteId)
                .HasColumnName("appsiteid")               
                .HasDefaultValueSql("pg_uuid_v7()")
                .IsRequired();
            builder.Property(e => e.ApplicationId)
                .HasColumnName("applicationid");
            builder.Property(e => e.Appsitecode)
                .HasMaxLength(4000)
                .HasColumnName("appsitecode");
            builder.Property(e => e.Deleted)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted");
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
            builder.Property(e => e.ParentAppSiteId)
                .HasColumnName("parentappsiteid");
            builder.Property(e => e.Remotenextrundate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("remotenextrundate");
            builder.Property(e => e.SiteId)
                .HasColumnName("siteid");
            builder.Property(e => e.Status)
                .HasPrecision(2)
                .HasColumnName("status");
            builder.Property(e => e.UpdateSite)
                .HasColumnName("updatesite");

            builder.HasOne(d => d.Application).WithMany(p => p.ApplicationSites)
                .HasForeignKey(d => d.ApplicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApplicationForAS");

            builder.HasOne(d => d.Parentappsite).WithMany(p => p.InverseParentappsite)
                .HasForeignKey(d => d.ParentAppSiteId)
                .HasConstraintName("FK_ApplicationSiteHasParent");

            builder.HasOne(d => d.Site).WithMany(p => p.ApplicationSiteSites)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SiteForApplicationSite");

            builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.ApplicationSiteUpdatesiteNavigations)
                .HasForeignKey(d => d.UpdateSite)
                .HasConstraintName("FK_ApplicationSite_");
    }
}