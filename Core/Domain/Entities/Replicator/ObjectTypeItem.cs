namespace Domain.Entities.Replicator;

public class ObjectTypeItem
{
    public Guid ObjTypeItemId { get; set; }

    public Guid ObjectTypeId { get; set; }

    public string ItemCode { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public decimal? Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime LastUpdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual ICollection<AppObjectDefItem> AppObjectDefItems { get; set; } = new List<AppObjectDefItem>();

    public virtual ObjectType Objecttype { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
