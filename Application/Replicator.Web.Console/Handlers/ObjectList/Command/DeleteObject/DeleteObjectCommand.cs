using MediatR;

namespace Replicator.Web.Console.Handlers.ObjectList.Command.DeleteObject
{
    public class DeleteObjectCommand : IRequest
    {
        public int RefObject { get; set; }
        public Guid ObjectId { get; set; }
    }
}
