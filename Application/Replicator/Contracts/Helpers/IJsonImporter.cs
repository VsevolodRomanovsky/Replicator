namespace Replicator.Contracts.Helpers;

public interface IJsonImporter
{
    IAsyncEnumerable<Dictionary<string, object?>> StreamAndRemapData(string dataFilePath, string schemaFilePath);
}