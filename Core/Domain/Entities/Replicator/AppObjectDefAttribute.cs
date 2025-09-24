using System.ComponentModel.DataAnnotations.Schema;
using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppObjectDefAttribute: AuditableEntity
{
    public Guid AppObjDefAttrId { get; set; }

    public Guid AppObjDefId { get; set; }

    public string Code { get; set; } = null!;

    public string? Value { get; set; }

    public string? Attrlongvalue { get; set; }

    public decimal Status { get; set; }

    [NotMapped]
    public Guid ObjectId { get; set; }
    [NotMapped]
    public Guid? ParentAppObjDefId { get; set; }
    public virtual AppObjectDef AppObjDef { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
