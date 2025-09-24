using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Abstractions.Mappers;

/// <summary TViewModel="в ObjectTreeViewModel.">
/// Определяет контракт для маппера, который преобразует
/// конкретный ViewModel
/// </summary>
/// <typeparam name="TViewModel">Тип исходного ViewModel.</typeparam>
public interface IViewModelToTreeMapper<in TViewModel>
{
    /// <summary>
    /// Выполняет преобразование.
    /// </summary>
    /// <param name="parentNode">Родительский узел дерева.</param>
    /// <param name="viewModel">ViewModel с данными для дочерних узлов.</param>
    /// <returns>ViewModel, представляющий дочерние узлы дерева.</returns>
    ObjectTreeViewModel MapToTree(ObjectTreeDto parentNode, TViewModel viewModel);
}