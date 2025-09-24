using Domain.Entities.Replicator;

namespace Domain.Base;

public abstract class ProcessedEntity
{
    public DateTime? Processed { get; set; }
    public Guid? ProcessedBy { get; set; }
    public ReplUser? ProcessedByNavigation { get; set; }
}