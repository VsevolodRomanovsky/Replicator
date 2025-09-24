using MediatR;

namespace Replicator.Web.Console.Handlers.ObjectDetail.Command
{
    public class ModifyDetailCommand : IRequest
    {
        public Guid ObjectId { get; set; }
        public int RefObject { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
