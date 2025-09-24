using Domain.Interfaces;

namespace Domain.Base;

public class AuditableEntity : IAuditableEntity
{
    public DateTime? Deleted { get; set; }
    public DateTime LastUpdated { get; set; }
    public Guid? UpdateSite { get; set; }
}