using Domain.Models;

namespace Replicator.Contracts.Repositories.Def;

public interface IDecodeDeptIdRepository
{
    public Task<IEnumerable<DecodedDeptId>> DecodeDeptIdsAsync(IEnumerable<string> encodedDeptIds, string tableName, CancellationToken cancellationToken);
}