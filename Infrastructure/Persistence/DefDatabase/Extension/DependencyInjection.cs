using DefDatabase.Factories;
using Microsoft.Extensions.DependencyInjection;
using Replicator.Contracts.Factories.Def;
using Replicator.Infrastructure;

namespace DefDatabase.Extension;

public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует DefDatabaseDbContext и его фабрику в DI-контейнере.
    /// </summary>
    public static IServiceCollection AddDefDatabase(this IServiceCollection services)
    {
        //services.AddSingleton<ISettings, Settings>();
        services.AddScoped<IDefDatabaseDbContextFactory, DefDatabaseDbContextFactory>();
        
        services.AddScoped<IDefDatabaseDbContext>(provider =>
        {
            var factory = provider.GetRequiredService<IDefDatabaseDbContextFactory>();
            return factory.CreateDbContext();
        });
        return services;
    }
}