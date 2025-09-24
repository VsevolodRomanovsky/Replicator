using Domain.Enums.ObjectTree;
using Replicator.Web.Console.DTOs.ObjectList;

namespace Replicator.Web.Console.ViewModels.ObjectList;

public class ObjectListViewModel
{
    public RefObjectCodes RefObject { get; set; }
    public IEnumerable<ColumnMetadataDto> Columns { get; set; } = new List<ColumnMetadataDto>();
    public IEnumerable<ObjectListRowDto> Rows { get; set; } = new List<ObjectListRowDto>();
}