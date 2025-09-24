using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ReplUserConfiguration: IEntityTypeConfiguration<ReplUser>
{
    public void Configure(EntityTypeBuilder<ReplUser> builder)
    {
        builder.HasKey(e => e.UserId);

        builder.ToTable("ReplUser", "Replicator");

        builder.HasIndex(e => e.UpdateSite, "FK_ReplUser_");

        builder.HasIndex(e => new { Logonid = e.LogonId, e.Status, e.Deleted }, "IDX_ReplUser");

        builder.Property(e => e.UserId)
            .HasColumnName("userid")                
            .HasDefaultValueSql("pg_uuid_v7()")
            .IsRequired();
        builder.Property(e => e.Deleted)
            .HasColumnType("timestamp without time zone")
            .HasColumnName("deleted");
        builder.Property(e => e.LastUpdated)
            .HasDefaultValueSql("(now() AT TIME ZONE 'utc'::text)")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("lastupdated");
        builder.Property(e => e.LogonId)
            .HasMaxLength(20)
            .HasColumnName("logonid");
        builder.Property(e => e.Name)
            .HasMaxLength(30)
            .HasColumnName("name");
        builder.Property(e => e.Password)
            .HasMaxLength(4000)
            .HasColumnName("password");
        builder.Property(e => e.Status)
            .HasPrecision(2)
            .HasColumnName("status");
        builder.Property(e => e.UpdateSite)
            .HasColumnName("updatesite");
        builder.Property(e => e.IsRunner)
            .HasDefaultValue(true)
            .HasColumnName("isrunner");
        builder.Property(e => e.ChangePasswordOnLogon)
            .HasDefaultValue(true)
            .HasColumnName("changepasswordonlogon");

        builder.HasOne(d => d.UpdatesiteNavigation).WithMany(p => p.ReplUsers)
            .HasForeignKey(d => d.UpdateSite)
            .HasConstraintName("FK_ReplUser_");
    }
}