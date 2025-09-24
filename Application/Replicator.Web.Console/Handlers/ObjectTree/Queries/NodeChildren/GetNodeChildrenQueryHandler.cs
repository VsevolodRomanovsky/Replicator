using MediatR;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Handlers.ObjectTree.Query;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Handlers.ObjectTree.Queries.NodeChildren;

public class GetNodeChildrenQueryHandler(IMediator mediator, IObjectResolver resolver) : IRequestHandler<GetNodeChildrenQuery, ObjectTreeViewModel?>
{
    public async Task<ObjectTreeViewModel?> Handle(GetNodeChildrenQuery request, CancellationToken cancellationToken)
    {
        // Сначала получаем базовый узел, для которого ищем дочерние.

        var parentNodeViewModel = await mediator.Send(
            new GetObjectTreeQuery { ObjectTreeId = request.ParentObjectTreeId }, cancellationToken);

        var parentNode = parentNodeViewModel.Objects?.FirstOrDefault();
        if (parentNode == null)
        {
            return null; // Узел не найден, контроллер вернет 404 или 204.
        }

        parentNode.ObjectId = request.ParentObjectId;

        switch (parentNode.RefObjectType)
        {
            case 1: // Требуется resolving
                {
                    // Вызываем resolver, который вернет уже готовый ViewModel с дочерними элементами.
                    var resolvedViewModel = await resolver.ResolveAsync(parentNode, cancellationToken);
                    return resolvedViewModel;
                }
            // Не требуется resolving, нужно просто найти дочерние узлы в ObjectTree
            default: // Поведение по умолчанию - ищем дочерние узлы
                {
                    foreach (var child in parentNodeViewModel.Objects)
                    {
                        child.ObjectId = request.ParentObjectId;
                    }

                    return parentNodeViewModel;
                }
        }
    }
}