using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Replicator.Rules.ViewModels;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.Common;
using Replicator.Web.Console.DTOs.AppObjectDef;
using Replicator.Web.Console.Mappers.ObjectDetail;
using Replicator.Web.Console.Mappers.ObjectList;
using Replicator.Web.Console.Mappers.ObjectTree;
using Replicator.Web.Console.ViewModels.Application;
using Replicator.Web.Console.ViewModels.Objects;


namespace Replicator.Web.Console.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddWebApiApplicationServices(this IServiceCollection services)
    {
        var thisAssembly = Assembly.GetExecutingAssembly();
        
        services.AddSingleton<IDeterministicGuidGenerator, DeterministicGuidGenerator>();
        services.AddSingleton<IMapperFactory, MapperFactory>();
        
        services.AddSingleton<ObjectTreeKeyResolver>();

        services.AddValidatorsFromAssembly(thisAssembly);
        
        services.AddSingleton<IViewModelToTreeMapper<ApplicationViewModel>, ApplicationMapper>();
        services.AddSingleton<IViewModelToTreeMapper<AppObjectsViewModel>, AppObjectsMapper>();
        services.AddSingleton<IViewModelToTreeMapper<AppObjectsDefViewModel>, AppObjectsDefMapper>();
        services.AddSingleton<IViewModelToTreeMapper<AppObjectDefAttributeViewModel>, AppObjectDefAttributeMapper>();
        services.AddSingleton<IViewModelToTreeMapper<AppObjectDefItemAttributeViewModel>, AppObjectDefAttributeItemMapper>();
        
        services.AddSingleton<IViewModelToListMapper<ApplicationListViewModel>, ApplicationListMapper>();
        services.AddSingleton<IViewModelToListMapper<AppObjectListViewModel>, AppObjectsListMapper>();
        services.AddSingleton<IViewModelToListMapper<AppObjectsDefListViewModel>, AppObjectsDefListMapper>();
        services.AddSingleton<IViewModelToListMapper<AppObjectDefItemAttributesListViewModel>, AppObjectsDefAttributeItemListMapper>();

        services.AddSingleton<IViewModelToDetailMapper, GenericDetailMapper>();
        services.AddSingleton<IViewModelToDetailMapper<AppObjectDefDetailDto>, AppObjectDefDetailMapper>();

        services.AddScoped<IObjectResolver, ObjectResolver>();
        services.AddScoped<IObjectListResolver, ObjectListResolver>();
        services.AddScoped<IObjectDetailResolver, ObjectDetailResolver>();
        
       
        return services;
    }
}