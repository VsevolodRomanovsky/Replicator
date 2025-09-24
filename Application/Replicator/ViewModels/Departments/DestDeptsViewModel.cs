using Replicator.Dtos.Departments;

namespace Replicator.ViewModels.Departments;

public class DestDeptsViewModel
{
    public IEnumerable<DestDeptDto> Departments { get; set; } = new List<DestDeptDto>();
}