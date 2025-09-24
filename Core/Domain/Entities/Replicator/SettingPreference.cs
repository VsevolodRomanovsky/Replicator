namespace Domain.Entities.Replicator;

public class SettingPreference
{
    public Guid SettingPreferenceId { get; set; }

    public Guid SettingTypeId { get; set; }

    public decimal SectionType { get; set; }

    public Guid? SettingSectionId { get; set; }

    public Guid? ParentId { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual SettingSection? Settingsection { get; set; }

    public virtual SettingType Settingtype { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
