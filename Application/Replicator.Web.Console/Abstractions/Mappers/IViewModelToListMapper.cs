using Domain.Enums.ObjectTree;
using Replicator.Web.Console.ViewModels.ObjectList;

namespace Replicator.Web.Console.Abstractions.Mappers;

public interface IViewModelToListMapper<in TViewModel>
{
    ObjectListViewModel MapToList(RefObjectCodes refObject, Guid objectTreeId, TViewModel viewModel);
}