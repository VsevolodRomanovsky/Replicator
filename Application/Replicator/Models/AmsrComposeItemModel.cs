namespace Replicator.Models;

public record AmsrComposeItemModel
{
    public Guid DataFileId { get; set; }
    public required string DataFileName { get; set; }
    public Guid AppObjectId { get; set; }
    public Guid AppObjectDefId { get; set; }
    public DateTime RunDate { get; set; }
    public DateTime Created { get; set; }
    public int RowsCount { get; set; }
}