using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Domain.Enums;
using Domain.Enums.Attributes;
using Domain.Enums.DefAttributes;
using Domain.Enums.DefAttributesItems;
using Domain.Enums.Settings;
using Domain.Models.Attributes;
using Replicator.Dtos.Attributes;
using Replicator.Dtos.Export;
using Replicator.ViewModels.Topology;

namespace Replicator.Common.Helpers;

// ===> ОСНОВНЫЕ АТРИБУТЫ <===
// Мы "объявляем" все типы, которые нужно будет сериализовать.
// JsonSerializer будет искать свойства этих типов и рекурсивно включать их.
[JsonSerializable(typeof(ExportConfiguration))] 
[JsonSerializable(typeof(SiteTopologyViewModel))]
[JsonSerializable(typeof(List<ExportConfiguration>))] // Добавляем и список тоже
[JsonSerializable(typeof(ExportTaskInfo))]

[JsonSerializable(typeof(PackageMetadataAttributesDto))] 
[JsonSerializable(typeof(PackageMetadataAttributesItem))] 
        
[JsonSerializable(typeof(AppObjectAttributes))] 
[JsonSerializable(typeof(AppObjectAttributesItem))] 

[JsonSerializable(typeof(AppObjectDefAttributes))]
[JsonSerializable(typeof(AppObjectDefAttributesItem))]

[JsonSerializable(typeof(AppObjectDefItemAttributes))]
[JsonSerializable(typeof(AppObjectDefItemAttributesItem))]

[JsonSerializable(typeof(DfTypes))]
[JsonSerializable(typeof(FilterApplyMethods))]
[JsonSerializable(typeof(FirstRunDateCalcs))]
[JsonSerializable(typeof(JoinApplyMethods))]
[JsonSerializable(typeof(LastRunPolicies))]
[JsonSerializable(typeof(FieldActions))]
[JsonSerializable(typeof(FieldMapActions))]

[JsonSerializable(typeof(DatabaseSettingsCode))]
[JsonSerializable(typeof(FolderSettingsCode))]

        [JsonSerializable(typeof(AttrCodes))]
        [JsonSerializable(typeof(AttrDefCodes))]
        [JsonSerializable(typeof(AttrDefItemCodes))]
        [JsonSerializable(typeof(DefTypes))]

[JsonSerializable(typeof(BoolDirections))]
[JsonSerializable(typeof(DefBehaviourDirections))]
[JsonSerializable(typeof(DefDirections))]
[JsonSerializable(typeof(InstFilterTypeDirections))]
// Также включаем типы Enum, если используем JsonStringEnumConverter
[JsonSerializable(typeof(SelFieldMethods))]
public partial class DebugJsonSerializerContext : JsonSerializerContext
{

}