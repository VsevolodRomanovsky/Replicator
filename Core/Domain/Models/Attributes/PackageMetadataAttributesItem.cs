namespace Domain.Models.Attributes;

public class PackageMetadataAttributesItem
{
    public Guid? LastExportRunDateId { get; init; }
    public string? AppCode { get; init; }
    public string? AppObjectGuid { get; init; }
    public string? AppObjectDefGuid { get; init; }
    public decimal DefType { get; init; }
    public Guid? AppSiteId { get; init; }
    public DateTime RunDate { get; init; }
    public Guid AppObjDefId { get; init; }
    public string? AppSiteCode { get; init; }
    public Guid? DestinationSite { get; init; }
    // public Guid PackageId { get; set; } = Guid.NewGuid();
    // public DateTime ExportStartDate { get; set; }
    public Guid? ObjectId { get; init; }
}