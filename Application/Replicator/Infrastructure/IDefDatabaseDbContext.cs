using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Replicator.Infrastructure;

public interface IDefDatabaseDbContext
{
    public DbSet<EncodedDeptId> EncodedDeptIds { get; }
    public DbSet<DecodedDeptId> DecodedDeptIds { get; }
    
    DbSet<DestDept> DestDepts { get; set; }
}