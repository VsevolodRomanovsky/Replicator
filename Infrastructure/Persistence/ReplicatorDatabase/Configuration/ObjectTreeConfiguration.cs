using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReplicatorDatabase.Configuration;

public class ObjectTreeConfiguration: IEntityTypeConfiguration<ObjectTree>
{
    public void Configure(EntityTypeBuilder<ObjectTree> builder)
    {
        builder.ToTable("ObjectTree", "Replicator");
        
        builder.HasKey(t => t.ObjectTreeId);
        
        builder.Property(t => t.ObjectTreeId)
            .IsRequired()
            .ValueGeneratedOnAdd();
        
        builder.Property(t => t.ParentId)
            .IsRequired(false); 
        
        builder.Property(t => t.Label)
            .IsRequired()
            .HasMaxLength(255); 
        
        builder.Property(t => t.AltLabel)
            .IsRequired(false)
            .HasMaxLength(255);
        
        builder.Property(t => t.RefObject)
            .IsRequired(false)
            .HasColumnType("smallint");

        builder.Property(t => t.RefObjectType)
            .IsRequired(false)
            .HasColumnType("smallint");
        
        builder.HasOne<ObjectTree>() 
            .WithMany()
            .HasForeignKey(t => t.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}