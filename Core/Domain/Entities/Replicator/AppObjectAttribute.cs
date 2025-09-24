using Domain.Base;

namespace Domain.Entities.Replicator;

public sealed class AppObjectAttribute: AuditableEntity
{
    public Guid AppObjAttrId { get; init; }

    public Guid ObjectId { get; init; }

    public string Code { get; init; } = null!;

    public string? Value { get; init; }

    public string? AttrLongValue { get; init; }

    public decimal Status { get; init; }
    
    public AppObject Object { get; init; } = null!;

    public Site? UpdatesiteNavigation { get; init; }
}
