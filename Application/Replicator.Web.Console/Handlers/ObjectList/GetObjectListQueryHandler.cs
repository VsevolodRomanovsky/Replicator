using MediatR;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Handlers.ObjectList.Queries.GetChildrenObjectList;
using Replicator.Web.Console.Handlers.ObjectTree.Query;
using Replicator.Web.Console.ViewModels.ObjectList;

namespace Replicator.Web.Console.Handlers.ObjectList;

public class GetObjectListQueryHandler(IMediator mediator, IObjectListResolver listResolver) : IRequestHandler<GetObjectListQuery, ObjectListViewModel?>
{
    public async Task<ObjectListViewModel?> Handle(GetObjectListQuery request, CancellationToken cancellationToken)
    {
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
                    var resolvedViewModel = await listResolver.ResolveAsync(parentNode, cancellationToken);
                    return resolvedViewModel;
                }
            // Не требуется resolving, нужно просто найти дочерние узлы в ObjectTree
            default: // Поведение по умолчанию - ищем дочерние узлы
                {
                    return await mediator.Send(
                        new GetChildrenObjectListQuery { 
                            ObjectTreeId = request.ParentObjectTreeId, 
                            ObjectId = request.ParentObjectId
                        }, cancellationToken);
                }
        }
    }
}