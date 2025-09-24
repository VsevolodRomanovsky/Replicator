namespace Domain.Entities.Replicator;

public class SettingType
{
    public Guid SettingTypeId { get; set; }

    public string Typecode { get; set; } = null!;

    public string Typename { get; set; } = null!;

    public decimal Applicable { get; set; }

    public decimal Status { get; set; }

    public DateTime? Deleted { get; set; }

    public DateTime Lastupdated { get; set; }

    public Guid? UpdateSite { get; set; }

    public virtual ICollection<SettingPreference> SettingPreferences { get; set; } = new List<SettingPreference>();

    public virtual ICollection<SettingSection> SettingSections { get; set; } = new List<SettingSection>();

    public virtual Site? UpdatesiteNavigation { get; set; }
}
