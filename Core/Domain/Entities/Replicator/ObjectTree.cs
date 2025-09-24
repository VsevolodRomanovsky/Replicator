using Domain.Enums.ObjectTree;

namespace Domain.Entities.Replicator;

public class ObjectTree
{
    public Guid ObjectTreeId { get; set; }
    public Guid? ParentId { get; set; }
    public string Label { get; set; } = null!;
    public string? AltLabel { get; set; }
    public RefObjectCodes? RefObject { get; set; }
    public RefObjectTypes? RefObjectType { get; set; }
}