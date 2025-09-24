using Domain.Base;

namespace Domain.Entities.Replicator;

public class AppObjectDef: AuditableEntity
{
    public Guid AppObjDefId { get; set; }

    public Guid ObjectId { get; set; }

    public Guid? ParentAppObjDefId { get; set; }

    public string Guid { get; set; } = null!;

    public decimal Deftype { get; set; }

    public decimal OrderNo { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal Status { get; set; }

    //public IAuditableEntity AuditableInfo { get; set; } = new AuditableEntity();
    public decimal? Parentveraodefid { get; set; }

    public virtual ICollection<AppObjImportTarget> AppObjImportTargets { get; set; } = new List<AppObjImportTarget>();

    public virtual ICollection<AppObjectDefAttribute> AppObjectDefAttributes { get; set; } = new List<AppObjectDefAttribute>();

    public virtual ICollection<AppObjectDefItem> AppObjectDefItems { get; set; } = new List<AppObjectDefItem>();

    public virtual ICollection<AppObjectExportDataFile> AppObjectExportDataFiles { get; set; } = new List<AppObjectExportDataFile>();

    public virtual ICollection<AppObjectImportDataFile> AppObjectImportDataFiles { get; set; } = new List<AppObjectImportDataFile>();

    public virtual ICollection<AppObjectDef> InverseParentappobjdef { get; set; } = new List<AppObjectDef>();

    public virtual ICollection<LastExportRunDate> LastExportRunDates { get; set; } = new List<LastExportRunDate>();

    public virtual ICollection<LastImportRunDate> LastImportRunDates { get; set; } = new List<LastImportRunDate>();

    public virtual AppObject Object { get; set; } = null!;

    public virtual AppObjectDef? ParentAppObjDef { get; set; }

    public virtual Site? UpdatesiteNavigation { get; set; }
}
