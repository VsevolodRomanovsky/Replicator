namespace Domain.Entities.Replicator;

public class SettingSection
{
    public Guid SettingSectionId { get; set; }

    public Guid SettingTypeId { get; set; }

    public decimal SectionType { get; set; }

    public decimal? ParentId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime LastUpdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual ICollection<SettingPreference> SettingPreferences { get; set; } = new List<SettingPreference>();

    public virtual ICollection<Setting> Settings { get; set; } = new List<Setting>();

    public virtual SettingType Settingtype { get; set; } = null!;

    public virtual Site? UpdatesiteNavigation { get; set; }
}
