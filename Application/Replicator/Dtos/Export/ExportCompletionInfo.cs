using Replicator.Dtos.Attributes;
using Replicator.Models;

namespace Replicator.Dtos.Export;

public record ExportCompletionInfo(
    string TempFolderForPackage,
    string ArchiveFolder,
    string PendingFolder,
    
    string AppGuid,
    string SourceSiteCode,
    string DestinationSiteCode,
    
    DateTime ExportTimestamp,
    IEnumerable<AmsrComposeItemModel> ComposeItems,
    IEnumerable<PackageMetadataAttributesDto> UpdatedMetadata);