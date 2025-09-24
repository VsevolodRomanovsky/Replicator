using Microsoft.AspNetCore.Mvc;
using Replicator.Web.Console.Handlers.ObjectTree.Queries.NodeChildren;
using Replicator.Web.Console.Handlers.ObjectTree.Query;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Api.Controllers;

[Route("api/[controller]")]
public class ObjectController : BaseController
{
    /// <summary>
    /// Получает иерархию Root узлов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [ProducesResponseType(typeof(ObjectTreeViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<ObjectTreeViewModel>> GetAllNodes(CancellationToken cancellationToken)
        => Ok(await Mediator.Send(new GetObjectTreeQuery { ObjectTreeId = null }, cancellationToken));

    /// <summary>
    /// Получает иерархию узлов.
    /// </summary>
    /// <param name="objectTreeId">Необязательный ID для фильтрации по конкретному узлу.</param>
    /// <param name="objectId">Необязательный ID для фильтрации по конкретному узлу.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [Route("{objectTreeId:guid}")] // ID опциональный
    [ProducesResponseType(typeof(ObjectTreeViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<ObjectTreeViewModel>> GetNodes(Guid objectTreeId, Guid? objectId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetNodeChildrenQuery
        {
            ParentObjectTreeId = objectTreeId,
            ParentObjectId = objectId
        }, cancellationToken);

        if (result == null || !result.Objects!.Any())
        {
            return NoContent(); 
        }

        return Ok(result);
    }
       
}