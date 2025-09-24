using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppRcvMessage: ProcessedEntity
{
    public Guid MsgId { get; set; }

    public Guid SourceSite { get; set; }

    public Guid DestinationSite { get; set; }

    public string Guid { get; set; } = null!;

    public string? Subject { get; set; }

    public decimal Msgtype { get; set; }

    public Guid ReceivedBy { get; set; }

    public DateTime Received { get; set; }

    public string Serilalizedfile { get; set; } = null!;

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual ICollection<AppImportFilePackageMessage> AppImportFilePackageMessages { get; set; } = new List<AppImportFilePackageMessage>();

    public virtual ApplicationSite DestinationsiteNavigation { get; set; } = null!;

    public virtual ReplUser ReceivedbyNavigation { get; set; } = null!;

    public virtual ApplicationSite SourcesiteNavigation { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
