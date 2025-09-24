using System.Text.RegularExpressions;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Replicator.Contracts.Repositories.Def;
using Replicator.Infrastructure;

namespace DefDatabase.Repositories;

public partial class DepartmentRepository(IDefDatabaseDbContext dbContextFactory): IDepartmentRepository
{

    
    public async Task<IEnumerable<DestDept>> GetDestDeptsAsync(string[] targetSiteList, string tableName, CancellationToken cancellationToken)
    {
        if (!IsValidTableName(tableName))
        {
            throw new ArgumentException("Invalid table name provided.", nameof(tableName));
        }

        // 1. SQL-запрос для вызова функции
        const string sql = @"SELECT ""deptId"" AS DeptId FROM ams.""ARGetDestDepts""(@targetSiteList, @tableName)";

        // 2. Создаем параметры. Npgsql автоматически обработает массив string[].
        var siteListParameter = new NpgsqlParameter("@targetSiteList", targetSiteList);
        var tableNameParameter = new NpgsqlParameter("@tableName", tableName);
        
        // 3. Вызываем FromSqlRaw.
        // EF Core ожидает, что в `_dbContext` есть DbSet<DestDept>, 
        // который будет использован для материализации результата.
        var result = await dbContextFactory.DestDepts
            .FromSqlRaw(sql, siteListParameter, tableNameParameter)
            .ToListAsync(cancellationToken);

        return result;
    }
    
    private static bool IsValidTableName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && MyRegex().IsMatch(name);
    }

    [GeneratedRegex(@"^[A-Za-z0-9_]+$")]
    private static partial Regex MyRegex();
}