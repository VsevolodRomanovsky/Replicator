using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppObjectInstallation: AuditableEntity
{
    public Guid AppObjInstId { get; set; }

    public Guid Sender { get; set; }

    public Guid AppSiteId { get; set; }

    public Guid ObjectId { get; set; }

    public DateTime Created { get; set; }

    public decimal Behaviour { get; set; }

    public decimal Direction { get; set; }

    public DateTime? Startupdate { get; set; }

    public DateTime? Installed { get; set; }

    public DateTime? Nextrundate { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();

    public DateTime? Remotenextrundate { get; set; }

    public virtual ApplicationSite Appsite { get; set; } = null!;

    public virtual AppObject Object { get; set; } = null!;

    public virtual Site SenderNavigation { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
