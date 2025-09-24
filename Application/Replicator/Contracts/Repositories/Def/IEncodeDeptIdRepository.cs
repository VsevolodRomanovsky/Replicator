using Domain.Models;

namespace Replicator.Contracts.Repositories.Def;

public interface IEncodeDeptIdRepository
{
    public Task<IEnumerable<EncodedDeptId>> EncodeDeptIdsAsync(string tableName, string columnName,  CancellationToken cancellationToken);
}