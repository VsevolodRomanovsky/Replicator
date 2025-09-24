using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Base.DependencyInjection;

public static class DbContextExtensions
{
    public static IServiceCollection AddDbContextWithFactory<TContext>(
        this IServiceCollection services,
        Func<IServiceProvider, string> connectionStringProvider,
        Action<DbContextOptionsBuilder>? optionsAction = null)
        where TContext : DbContext
    {
        services.AddDbContextFactory<TContext>(options =>
        {
            var serviceProvider = services.BuildServiceProvider();
            var connectionString = connectionStringProvider(serviceProvider);
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException("Connection string cannot be null or empty.");
            }

            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure();
            });

            optionsAction?.Invoke(options);
        });

        services.AddScoped<TContext>(provider =>
        {
            var factory = provider.GetRequiredService<IDbContextFactory<TContext>>();
            return factory.CreateDbContext();
        });

        return services;
    }
}