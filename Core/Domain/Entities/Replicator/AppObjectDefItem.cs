using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppObjectDefItem: AuditableEntity
{
    public Guid AppObjDefItemId { get; set; }

    public Guid AppObjDefId { get; set; }

    public Guid ObjTypeItemId { get; set; }

    public decimal Status { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<AppObjectDefItemAttribute> AppObjectDefItemAttributes { get; set; } = new List<AppObjectDefItemAttribute>();

    public virtual AppObjectDef Appobjdef { get; set; } = null!;

    public virtual ObjectTypeItem Objtypeitem { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
