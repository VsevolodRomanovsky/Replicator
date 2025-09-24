using Microsoft.AspNetCore.Mvc;
using Replicator.Web.Console.Handlers.ObjectDetail.Command;
using Replicator.Web.Console.Handlers.ObjectList;
using Replicator.Web.Console.Handlers.ObjectList.Command;
using Replicator.Web.Console.Handlers.ObjectList.Command.DeleteObject;
using Replicator.Web.Console.ViewModels.ObjectDetail;
using Replicator.Web.Console.ViewModels.ObjectList;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Replicator.Api.Controllers;

[Route("api/[controller]")]
public class ObjectListController : BaseController
{
    [HttpGet]
    [Route("{objectTreeId:guid}")]
    [ProducesResponseType(typeof(ObjectListViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<ObjectListViewModel>> GetList(Guid objectTreeId, Guid objectId,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetObjectListQuery
        {
            ParentObjectTreeId = objectTreeId,
            ParentObjectId = objectId

        }, cancellationToken);

        if (result == null || !result.Rows.Any())
        {
            return NoContent();
        }

        return Ok(result);
    }

    [HttpPost]
    [Route("CreateObject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> ModifyDetail([FromBody] CreateObjectCommand command, CancellationToken cancellationToken)
    {
        await Mediator?.Send(command, cancellationToken)!;
        return Ok();
    }

    [HttpDelete]
    [Route("DeleteObject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> DeleteObject([FromBody] DeleteObjectCommand command, CancellationToken cancellationToken)
    {
        await Mediator?.Send(command, cancellationToken)!;
        return Ok();
    }
}