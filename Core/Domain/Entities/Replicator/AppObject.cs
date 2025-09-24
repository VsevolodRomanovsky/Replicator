using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppObject: AuditableEntity
{
    public Guid ObjectId { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid ObjectTypeId { get; set; }

    public Guid? Versionof { get; set; }

    public string Version { get; set; } = null!;

    public string Guid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Objstatus { get; set; }

    public string? Description { get; set; }

    public decimal Datetimekind { get; set; }

    public decimal Status { get; set; }

    public virtual ICollection<AppObjectAttribute> AppObjectAttributes { get; set; } = new List<AppObjectAttribute>();

    public virtual ICollection<AppObjectDef> AppObjectDefs { get; set; } = new List<AppObjectDef>();

    public virtual ICollection<AppObjectInstallation> AppObjectInstallations { get; set; } = new List<AppObjectInstallation>();

    public virtual Application Application { get; set; } = null!;

    public virtual ICollection<AppObject> InverseVersionofNavigation { get; set; } = new List<AppObject>();

    public virtual ObjectType Objecttype { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }

    public virtual AppObject? VersionofNavigation { get; set; }
}
