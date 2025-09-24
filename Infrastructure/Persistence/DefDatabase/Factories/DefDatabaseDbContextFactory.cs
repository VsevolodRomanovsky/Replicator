using DefDatabase.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Replicator.Contracts.Factories.Def;
using Replicator.Contracts.Providers;
using Replicator.Infrastructure;

namespace DefDatabase.Factories;

public class DefDatabaseDbContextFactory(ISettingContextProvider settingContextProvider) : IDefDatabaseDbContextFactory
{
    private readonly ISettingContextProvider _settingContextProvider = settingContextProvider ?? throw new ArgumentNullException(nameof(settingContextProvider));

    /// <summary>
    /// Создает новый экземпляр DefDatabaseDbContext.
    /// </summary>
    /// <returns>Новый экземпляр контекста базы данных.</returns>
    public IDefDatabaseDbContext CreateDbContext()
    {
        var settingContext = _settingContextProvider.GetSettingContext();
        var db = settingContext.Settings.Database;

        if (string.IsNullOrEmpty(db.ConnDatabase))
        {
            throw new InvalidOperationException("Настройки подключения к базе данных (DefDatabase) не были установлены.");
        }
        
        var connectionString = $"Host={db.ConnSource};Port={db.ConnPort};Database={db.ConnDatabase};User Id={db.ConnUserId};Password={db.ConnPassword}";

        var optionsBuilder = new DbContextOptionsBuilder<DefDatabaseDbContext>();
        optionsBuilder.UseNpgsql(connectionString, npgsqlOptions =>
        {
            npgsqlOptions.EnableRetryOnFailure();
        });

        return new DefDatabaseDbContext(optionsBuilder.Options);
    }
}