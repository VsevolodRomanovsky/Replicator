using Replicator.Web.Console.DTOs.Application;

namespace Replicator.Web.Console.ViewModels.Application;

public class ApplicationListViewModel
{
    public IEnumerable<ApplicationListDto>?  Applications { get; set; }
}