using Microsoft.AspNetCore.Mvc;
using Replicator.Web.Console.Handlers.ObjectDetail.Command;
using Replicator.Web.Console.Handlers.ObjectDetail.Queries;
using Replicator.Web.Console.ViewModels.ObjectDetail;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Replicator.Api.Controllers;

[Route("api/[controller]")]
public class ObjectDetailController : BaseController
{
    [HttpGet]
    [Route("{objectId:guid}/{refObject:int}")]
    [ProducesResponseType(typeof(ObjectDetailViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<ObjectDetailViewModel>> GetDetail(Guid objectId, int refObject,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetObjectDetailQuery
        {
            ObjectId = objectId,
            RefObject = refObject

        }, cancellationToken);

        if (result == null)
        {
            return NoContent();
        }

        var response = result.Groups.ToDictionary(
            kv => kv.Key,
            kv => (object)kv.Value
        );

        return Ok(response);
    }

    [HttpPost]
    [Route("ModifyDetail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> ModifyDetail(ModifyDetailCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator?.Send(command, cancellationToken)!;
        return Ok();
    }
}

