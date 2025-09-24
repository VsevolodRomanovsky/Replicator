using System.Text.RegularExpressions;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Replicator.Contracts.Repositories.Def;
using Replicator.Infrastructure;

namespace DefDatabase.Repositories;

public partial class EncodeDeptIdRepository(IDefDatabaseDbContext dbContextFactory) : IEncodeDeptIdRepository
{
    private readonly IDefDatabaseDbContext _dbContextFactory = dbContextFactory ?? throw new ArgumentNullException(nameof(dbContextFactory));

    public async Task<IEnumerable<EncodedDeptId>> EncodeDeptIdsAsync(string tableName, string columnName, CancellationToken cancellationToken)
    {
        if (!IsValidName(tableName))
        {
            throw new ArgumentException("Invalid table name.", nameof(tableName));
        }
        if (!IsValidName(columnName))
        {
            throw new ArgumentException("Invalid column name.", nameof(columnName));
        }

        const string sql = @"SELECT dep_id AS DepartmentId, dep_code AS ExportCode FROM ams.""ARExport""(@tableName, @columnName)";

        //await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var tableNameParameter = new NpgsqlParameter("@tableName", tableName);
        var columnNameParameter = new NpgsqlParameter("@columnName", columnName);

        var result = await _dbContextFactory.EncodedDeptIds.FromSqlRaw(sql, tableNameParameter, columnNameParameter).ToListAsync(cancellationToken);

        return result;
    }
    
    private static bool IsValidName(string name)
    {
        return MyRegex().IsMatch(name);
    }

    [GeneratedRegex(@"^[A-Za-z0-9_]+$")]
    private static partial Regex MyRegex();
}