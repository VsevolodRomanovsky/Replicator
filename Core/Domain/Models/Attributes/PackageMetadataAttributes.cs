namespace Domain.Models.Attributes;

public record PackageMetadataAttributes
{
    public List<PackageMetadataAttributesItem> MetadataAttributes { get; init; } = [];
}