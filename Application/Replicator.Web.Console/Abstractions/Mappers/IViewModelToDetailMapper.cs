using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Abstractions.Mappers
{
    public interface IViewModelToDetailMapper
    {
        ObjectDetailViewModel MapToDetail<TDto>(TDto dto) where TDto : class;
    }
    public interface IViewModelToDetailMapper<in TViewModel>
    {
        ObjectDetailViewModel MapToDetail(TViewModel viewModel);
    }
}
