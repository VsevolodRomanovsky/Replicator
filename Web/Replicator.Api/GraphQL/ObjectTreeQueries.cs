using MediatR;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.Handlers.ObjectTree.Query;

namespace Replicator.Api.GraphQL;

[GraphQLDescription("Запросы для получения иерархии узлов.")]
public class ObjectTreeQueries
{
    /// <summary>
    /// Получает список узлов дерева объектов.
    /// Если `parentId` не указан, возвращает корневые узлы.
    /// Если `parentId` указан, возвращает дочерние узлы для этого родителя.
    /// </summary>
    [GraphQLDescription("Получает список узлов дерева объектов.")]
    // `IEnumerable<ObjectTreeDto>` - это тип, который вернется клиенту.
    // Hot Chocolate поймет, что это список объектов типа ObjectTreeDto.
    public async Task<IEnumerable<ObjectTreeDto>> GetObjectTree(
        Guid? parentId, // <-- Аргумент в GraphQL. Имя 'id' из контроллера заменено на 'parentId' для ясности.
        [Service] IMediator mediator, // <-- Внедрение MediatR прямо в метод!
        CancellationToken cancellationToken)
    {
        // 1. Мы отправляем тот же самый MediatR-запрос, что и в контроллере.
        // `parentId` из GraphQL напрямую мапится на `Id` в CQRS-запросе.
        var viewModel = await mediator.Send(new GetObjectTreeQuery { ObjectTreeId = parentId }, cancellationToken);

        // 2. Возвращаем чистые данные. 
        // GraphQL не нуждается в 'конверте' ViewModel, мы отдаем ему саму коллекцию.
        return viewModel.Objects ?? throw new InvalidOperationException();
    }
}