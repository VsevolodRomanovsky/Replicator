using AutoMapper;
using Domain.Models.Attributes;
using Mappings;

namespace Replicator.Dtos.Attributes;

public record PackageMetadataAttributesDto : IMapWith<PackageMetadataAttributesItem>
{
    public Guid LastExportRunDateId { get; init; }
    public string? AppCode { get; init; }
    public string? AppObjectGuid { get; init; }
    public string? AppObjectDefGuid { get; init; }
    public decimal? DefType { get; init; }
    public Guid AppSiteID { get; init; }
    public DateTime ExportStartDate { get; set; }
    public DateTime RunDate { get; set; }
    public Guid AppObjDefId { get; init; }
    public string? AppSiteCode { get; init; }
    public Guid DestinationSite { get; init; }
    public Guid PackageId { get; init; } = Guid.NewGuid();
    public Guid ObjectId { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<PackageMetadataAttributesItem, PackageMetadataAttributesDto>();
}