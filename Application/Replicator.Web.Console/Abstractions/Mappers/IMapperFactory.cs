namespace Replicator.Web.Console.Abstractions.Mappers;

public interface IMapperFactory
{
    IViewModelToTreeMapper<TViewModel> GetTreeMapper<TViewModel>();
    IViewModelToListMapper<TViewModel> GetListMapper<TViewModel>();
}