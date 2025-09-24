using Microsoft.EntityFrameworkCore.Metadata;

namespace Replicator.Contracts.Services.Execution.Files;

public interface IJsonSchemaExporter
{
    public Task SaveSchemaAsync(
        IEntityType entityTypeMetadata,
        Guid dataFileGuid,
        string schemaFilePath,
        Dictionary<string, string> aliasMap,
        IEnumerable<string> includedKeys);
}