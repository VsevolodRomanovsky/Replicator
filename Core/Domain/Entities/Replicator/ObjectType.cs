namespace Domain.Entities.Replicator;

public class ObjectType
{
    public Guid ObjectTypeId { get; set; }

    public string Typecode { get; set; } = null!;

    public string Typename { get; set; } = null!;

    public decimal? Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual ICollection<AppObject> AppObjects { get; set; } = new List<AppObject>();

    public virtual ICollection<ObjectTypeItem> ObjectTypeItems { get; set; } = new List<ObjectTypeItem>();

    public virtual Site? UpdatesiteNavigation { get; set; }
}
