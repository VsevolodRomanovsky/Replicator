using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Replicator.Contracts.Services.Execution.EntityTypes;

public interface IEntityTypeService
{
    public Type? EntityType { get; }
    public IEntityType? EntityTypeMetadata { get; }
    string? Schema { get; set; }
    public string? DateField { get; }
    IEnumerable<string> PrimaryKeyFields { get; set; }

    public void Init(DbContext dbContext, string tableSource);
    
}