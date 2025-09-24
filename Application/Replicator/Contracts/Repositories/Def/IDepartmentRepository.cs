using Domain.Models;

namespace Replicator.Contracts.Repositories.Def;

public interface IDepartmentRepository
{
    Task<IEnumerable<DestDept>> GetDestDeptsAsync(string[] targetSiteList, string tableName, CancellationToken cancellationToken);
}