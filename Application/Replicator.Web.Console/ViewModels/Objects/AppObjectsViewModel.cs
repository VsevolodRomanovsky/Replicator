using Replicator.Web.Console.DTOs.AppObject;

namespace Replicator.Web.Console.ViewModels.Objects;

public class AppObjectsViewModel
{
    public IEnumerable<AppObjectDto>? AppObjects { get; set; }
}