namespace Replicator.Web.Console.DTOs.ObjectList;

public class ObjectListRowDto
{
    public Guid Key { get; init; }
    public Guid ObjectTreeId { get; set; }
    public Guid ObjectId { get; set; }
    public Dictionary<string, object?> Values { get; set; } = new();
}