using Domain.Entities.Replicator;
using Replicator.Handlers.LastExportRunDate.Command;

namespace Replicator.Contracts.Repositories.Replicator;

public interface ILastExportRunDateRepository
{
    Task<IEnumerable<LastExportRunDate>> GetLastExportRunDateAsync(Guid appObjDefId, CancellationToken cancellationToken);
    Task<LastExportRunDate?> GetByIdAsync(Guid appObjDefId, Guid destinationSite, CancellationToken cancellationToken);
    Task AddAsync(LastExportRunDate lastExportRunDate, CancellationToken cancellationToken);
    Task UpdateAsync(LastExportRunDate lastExportRunDate, CancellationToken cancellationToken);
}