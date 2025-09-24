using Domain.Base;

namespace Domain.Entities.Replicator;

public class Application: AuditableEntity
{
    public Guid ApplicationId { get; set; }

    public string Guid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string AppDriverGuid { get; set; } = null!;

    public string? Company { get; set; }

    public string? Description { get; set; }

    public decimal AppType { get; set; }

    public decimal DateTimeKind { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();

    public decimal? Impexpthreshold { get; set; }

    public decimal? Impexpwarningperc { get; set; }

    public decimal? Impexpcolorset { get; set; }

    public virtual ICollection<AppObject> AppObjects { get; set; } = new List<AppObject>();

    public virtual ICollection<ApplicationSite> ApplicationSites { get; set; } = new List<ApplicationSite>();

    public virtual Site? UpdatesiteNavigation { get; set; }
}
