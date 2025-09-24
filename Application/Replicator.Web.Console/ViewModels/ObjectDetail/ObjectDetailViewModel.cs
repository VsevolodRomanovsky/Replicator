using Replicator.Web.Console.DTOs.ObjectDetail;

namespace Replicator.Web.Console.ViewModels.ObjectDetail
{
    public class ObjectDetailViewModel
    {
        public Dictionary<string, List<ObjectDetailDto>> Groups { get; set; } = new();
    }
}
