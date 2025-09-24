using Replicator.Web.Console.DTOs.Application;

namespace Replicator.Web.Console.ViewModels.Application;

public class ApplicationViewModel
{
    public IEnumerable<ApplicationDto>?  Applications { get; set; }
}