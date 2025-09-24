using Microsoft.Extensions.DependencyInjection;
using Replicator.Web.Console.Abstractions.Mappers;

namespace Replicator.Web.Console.Abstractions.Common;

public class MapperFactory(IServiceProvider serviceProvider) : IMapperFactory
{
    public IViewModelToTreeMapper<TViewModel> GetTreeMapper<TViewModel>()
    {
        return serviceProvider.GetRequiredService<IViewModelToTreeMapper<TViewModel>>();
    }

    public IViewModelToListMapper<TViewModel> GetListMapper<TViewModel>()
    {
        return serviceProvider.GetRequiredService<IViewModelToListMapper<TViewModel>>();
    }
}