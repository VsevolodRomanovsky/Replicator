namespace Domain.Entities.Replicator;

public class Setting
{
    public Guid SettingId { get; set; }

    public Guid SettingSectionId { get; set; }

    public string Code { get; set; } = null!;

    public string? Value { get; set; }

    public string? Longvalue { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual SettingSection Settingsection { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
