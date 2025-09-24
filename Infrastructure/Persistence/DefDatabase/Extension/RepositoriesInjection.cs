using DefDatabase.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Replicator.Contracts.Repositories.Def;

namespace DefDatabase.Extension;

public static class RepositoriesInjection
{
    public static IServiceCollection AddDefRepositories(this IServiceCollection services)
    {
        services.AddScoped<IEncodeDeptIdRepository, EncodeDeptIdRepository>();
        services.AddScoped<IDecodeDeptIdRepository, DecodeDeptIdRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        return services;
    }
}