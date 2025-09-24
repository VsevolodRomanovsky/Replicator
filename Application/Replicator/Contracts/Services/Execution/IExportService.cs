namespace Replicator.Contracts.Services.Execution;

public interface IExportService
{
    //DefType = 1, AppSiteCode = "3"
    Task Export(CancellationToken cancellationToken);
}