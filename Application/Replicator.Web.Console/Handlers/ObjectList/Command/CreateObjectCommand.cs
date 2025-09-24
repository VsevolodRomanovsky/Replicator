using MediatR;

namespace Replicator.Web.Console.Handlers.ObjectList.Command
{
    public class CreateObjectCommand : IRequest
    {
        public int RefObject { get; set; }
        public Guid? ObjectId { get; set; }
    }
}
