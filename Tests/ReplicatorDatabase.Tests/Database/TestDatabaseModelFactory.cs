using System.Data.Common;
using Microsoft.EntityFrameworkCore.Scaffolding;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;

namespace ReplicatorDatabase.Tests.Database;

public class TestDatabaseModelFactory: IDatabaseModelFactory
{
    public DatabaseModel Create(string connectionString, DatabaseModelFactoryOptions options)
    {
        var databaseModel = new DatabaseModel();

        // Table: Users
        var usersTable = new DatabaseTable { Schema = "public", Name = "Users" };
        usersTable.Columns.Add(new DatabaseColumn { Name = "Id", Table = usersTable, StoreType = "int", IsNullable = false });
        usersTable.Columns.Add(new DatabaseColumn { Name = "Name", Table = usersTable, StoreType = "text", IsNullable = true });
        databaseModel.Tables.Add(usersTable);

        // Table: Orders
        var ordersTable = new DatabaseTable { Schema = "public", Name = "Orders" };
        ordersTable.Columns.Add(new DatabaseColumn { Name = "Id", Table = ordersTable, StoreType = "int", IsNullable = false });
        ordersTable.Columns.Add(new DatabaseColumn { Name = "UserId", Table = ordersTable, StoreType = "int", IsNullable = false });
        ordersTable.Columns.Add(new DatabaseColumn { Name = "Amount", Table = ordersTable, StoreType = "decimal", IsNullable = true });
        databaseModel.Tables.Add(ordersTable);

        return databaseModel;
    }

    public DatabaseModel Create(DbConnection connection, DatabaseModelFactoryOptions options)
    {
        throw new NotImplementedException();
    }
}