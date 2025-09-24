using Microsoft.EntityFrameworkCore.Metadata;

namespace Replicator.Contracts.Services.Execution.Encoder;

public interface IDepartmentIdEncoder
{
    Task<List<Dictionary<string, object?>>> EncodeDepartmentIdAsync(
        List<Dictionary<string, object?>> data,
        string tableSource,
        IEntityType entityType,
        CancellationToken cancellationToken);
}