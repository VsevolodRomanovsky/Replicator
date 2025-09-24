using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using ReplicatorDatabase.Common;

namespace ReplicatorDatabase.Context;

//нужен для миграций
public class ReplicatorDbContextFactory: IDesignTimeDbContextFactory<ReplicatorDbContext>
{
    public ReplicatorDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        var connectionString = DbHelper.GetReplicatorConnectionString(configuration);

        // Configure DbContextOptions
        var optionsBuilder = new DbContextOptionsBuilder<ReplicatorDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new ReplicatorDbContext(optionsBuilder.Options);
    }
}