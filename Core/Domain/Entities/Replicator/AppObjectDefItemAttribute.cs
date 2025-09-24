using System.ComponentModel.DataAnnotations.Schema;
using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppObjectDefItemAttribute: AuditableEntity
{
    public Guid AppObjDefItemAttrId { get; init; }

    public Guid AppObjDefItemId { get; init; }

    public string Code { get; init; } = null!;

    public string? Value { get; init; }

    public string? AttrLongValue { get; init; }

    public decimal Status { get; init; }
    
    [NotMapped]
    public Guid AppObjDefId { get; init; }

    [NotMapped]
    public Guid ObjectId { get; init; }

    [NotMapped]
    public string? Description { get; init; }

    public virtual AppObjectDefItem AppObjDefItem { get; init; } = null!;

    public virtual Site? UpdateSiteNavigation { get; init; }
}
