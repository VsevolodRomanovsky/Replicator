using Infrastructure.Base.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Replicator.Contracts.Factories;
using Replicator.Infrastructure;
using Replicator.Rules.Abstractions.Context;
using Replicator.Rules.Abstractions.Factories;
using ReplicatorDatabase.Common;
using ReplicatorDatabase.Context;
using ReplicatorDatabase.Factories;

namespace ReplicatorDatabase.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddReplicatorDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextWithFactory<ReplicatorDbContext>(
            connectionStringProvider: serviceProvider =>
            {
                var config = serviceProvider.GetRequiredService<IConfiguration>();
                return DbHelper.GetReplicatorConnectionString(config);
            });
        services.AddScoped<IReplicatorDbContext>(provider => provider.GetRequiredService<ReplicatorDbContext>());
        //services.AddScoped<IAttributeContext, AttributeContext>();
        services.AddScoped<IAttributeContextFactory, AttributeContextFactory>();
        services.AddScoped<ISettingContextFactory, SettingContextFactory>();
        return services;
    }
}