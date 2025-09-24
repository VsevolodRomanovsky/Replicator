using Replicator.Infrastructure;

namespace Replicator.Contracts.Factories.Def;

public interface IDefDatabaseDbContextFactory
{
    IDefDatabaseDbContext CreateDbContext();
}