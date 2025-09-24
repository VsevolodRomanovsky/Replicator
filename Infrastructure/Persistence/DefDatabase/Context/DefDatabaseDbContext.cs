using Domain.Models;
using Domain.Models.Topology;
using Microsoft.EntityFrameworkCore;
using Replicator.Infrastructure;

namespace DefDatabase.Context;

public class DefDatabaseDbContext: DbContext, IDefDatabaseDbContext
{
    public DbSet<EncodedDeptId> EncodedDeptIds { get; set; }
    public DbSet<DecodedDeptId> DecodedDeptIds { get; set; }
    public DbSet<DestDept>  DestDepts { get; set; }

    public DefDatabaseDbContext(
        DbContextOptions<DefDatabaseDbContext> options)
        : base(options)
    {
        Database.SetCommandTimeout(3600);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<EncodedDeptId>(entity =>
        {
            entity.HasNoKey();
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentId");
            entity.Property(e => e.ExportCode).HasColumnName("ExportCode");
        });
        
        modelBuilder.Entity<DecodedDeptId>(entity =>
        {
            entity.HasNoKey();
            entity.Property(e => e.DepartmentId).HasColumnName("departmentid");
        });
        
        modelBuilder.Entity<DestDept>(entity =>
        {
            entity.HasNoKey(); 
            entity.Property(e => e.DeptId).HasColumnName("deptId"); 
        });
    }
}