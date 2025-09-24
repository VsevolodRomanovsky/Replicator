namespace Domain.Interfaces;

public interface IAuditableEntity
{
    DateTime? Deleted { get; set; }
    DateTime LastUpdated { get; set; }
    Guid? UpdateSite { get; set; }
}