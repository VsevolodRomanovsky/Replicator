using Replicator.Dtos.Attributes;
using Replicator.Models;

namespace Replicator.Dtos.Export;

// DTO для результата обработки
public record ExportResultTable(
    AmsrComposeItemModel ComposeItem,
    PackageMetadataAttributesDto UpdatedMetadata
);