using Domain.Schema;

namespace Replicator.Contracts.Repositories.Def;

public interface IInformationSchemaRepository
{
    Task<IEnumerable<TableInformation>> GetColumnInformation(string tableName, List<string> columnNames);
}