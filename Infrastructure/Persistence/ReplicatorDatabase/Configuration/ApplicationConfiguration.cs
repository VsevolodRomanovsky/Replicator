using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ApplicationConfiguration : IEntityTypeConfiguration<Domain.Entities.Replicator.Application>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Replicator.Application> builder)
    {
        builder.ToTable("Application", "Replicator");
        builder.HasIndex(e => e.UpdateSite, "FK_Application_");
        builder.Property(e => e.ApplicationId)
            .HasColumnName("applicationid")
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.AppDriverGuid)
            .HasMaxLength(36)
            .HasColumnName("appdriverguid")
            .HasDefaultValue("0");
        builder.Property(e => e.AppType)
            .HasPrecision(1)
            .HasColumnName("apptype")
            .HasDefaultValue(0);
        builder.Property(e => e.Company)
            .HasMaxLength(50)
            .HasColumnName("company");
        builder.Property(e => e.DateTimeKind)
            .HasPrecision(1)
            .HasColumnName("datetimekind")
            .HasDefaultValue(1);
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.Description)
            .HasMaxLength(255)
            .HasColumnName("description");
        builder.Property(e => e.Guid)
            .HasMaxLength(36)
            .HasColumnName("guid")
            .HasDefaultValue("NewApp");
        builder.Property(e => e.Impexpcolorset)
            .HasPrecision(1)
            .HasColumnName("impexpcolorset");
        builder.Property(e => e.Impexpthreshold)
            .HasPrecision(8)
            .HasColumnName("impexpthreshold");
        builder.Property(e => e.Impexpwarningperc)
            .HasPrecision(3)
            .HasColumnName("impexpwarningperc");
        builder.Property(e => e.LastUpdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.Name)
            .HasMaxLength(30)
            .HasColumnName("name")
            .HasDefaultValue("_NewApp");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status")
            .HasDefaultValue(0);
        builder.Property(e => e.UpdateSite)
            .HasPrecision(15)
            .HasColumnName("updatesite");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.Applications)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_Application_");
    }
}