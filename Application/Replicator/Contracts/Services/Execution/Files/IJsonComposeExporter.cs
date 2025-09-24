using Replicator.ViewModels;

namespace Replicator.Contracts.Services.Execution.Files;

public interface IJsonComposeExporter
{
    Task SaveComposeAsync(AmsrComposeViewModel composeViewModel, string composeFilePath);
    Task<AmsrComposeViewModel?> ReadComposeAsync(string composeFilePath);
    
}