using Replicator.Dtos.Attributes;

namespace Replicator.Contracts.Services.Execution.Files;

public interface IFileNameGenerator
{
    (string dataFile, string schemaFile) GenerateFileNames(PackageMetadataAttributesDto metadata, string tableSource, string tempFolder, DateTime lastRunDate);
}