namespace Replicator.Contracts.Services.Execution;

public interface IImportService
{
    Task Import(CancellationToken cancellationToken);
}