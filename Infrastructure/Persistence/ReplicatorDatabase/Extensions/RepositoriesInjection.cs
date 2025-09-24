using Microsoft.Extensions.DependencyInjection;
using Replicator.Contracts.Repositories.Replicator;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Web.Console.Abstractions.Infrastructure;
using ReplicatorDatabase.Repositories;
using ReplicatorDatabase.Repositories.Application;
using ReplicatorDatabase.Repositories.Attributes;
using ReplicatorDatabase.Repositories.ObjectTree;

namespace ReplicatorDatabase.Extensions;

public static class RepositoriesInjection
{
    public static IServiceCollection AddRepRepositories(this IServiceCollection services)
    {
        services.AddScoped<IAppObjectAttributesRepository, AppObjectAttributesRepository>();
        services.AddScoped<IAppObjectDefAttributesRepository, AppObjectDefAttributesRepository>();
        services.AddScoped<IAppObjectDefItemsAttributesRepository, AppObjectDefItemsAttributesRepository>();
        services.AddScoped<IAppObjectDefItemsAttributesWebRepository, AppObjectDefItemsAttributesRepository>();
        services.AddScoped<ILastExportRunDateRepository, LastExportRunDateRepository>();
        services.AddScoped<IPackageMetadataRepository, PackageMetadataRepository>();
        services.AddScoped<IAuthorizationRepository, AuthorizationRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<ITopologyRepository, TopologyRepository>();
        services.AddScoped<IObjectTreeRepository, ObjectTreeRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<IAppObjectRepository, AppObjectRepository>();
        services.AddScoped<IAppObjectWebRepository, AppObjectRepository>();
        services.AddScoped<IAppObjectDefsRepository, AppObjectDefsRepository>();
        services.AddScoped<IAppObjectDefsWebRepository, AppObjectDefsRepository>();
        services.AddScoped<IAppObjectDefItemRepository, AppObjectDefItemRepository>();
        return services;
    }
}