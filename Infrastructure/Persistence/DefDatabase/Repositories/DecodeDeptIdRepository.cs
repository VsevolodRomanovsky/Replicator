using DefDatabase.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Replicator.Contracts.Repositories.Def;
using Replicator.Infrastructure;

namespace DefDatabase.Repositories;

public class DecodeDeptIdRepository(IDefDatabaseDbContext dbContextFactory) : IDecodeDeptIdRepository
{
    public async Task<IEnumerable<DecodedDeptId>> DecodeDeptIdsAsync(IEnumerable<string> encodedDeptIds, string tableName, CancellationToken cancellationToken)
    {
        //SELECT ams."GetSharing"(ams."Code2DeptID"( '203/01', '/' ), 'Naryad')
        var results = new List<DecodedDeptId>();
        //await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        foreach (var encodedDeptId in encodedDeptIds)
        {
            var sql = $@"SELECT ams.""GetSharing""(ams.""Code2DeptID""( @deptId, '/' ), @tableName)  as DepartmentId";
        
            var deptId = await dbContextFactory.DecodedDeptIds
                .FromSqlRaw(sql, 
                    new NpgsqlParameter("@deptId", encodedDeptId), 
                    new NpgsqlParameter("@tableName", tableName))
                .FirstOrDefaultAsync(cancellationToken);
        
            results.Add(new DecodedDeptId { DepartmentId = deptId?.DepartmentId});
        }
        return results;
    }
}