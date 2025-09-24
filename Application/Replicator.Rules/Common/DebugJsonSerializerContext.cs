using System.Text.Json.Serialization;
using Domain.Enums;
using Domain.Enums.Attributes;
using Domain.Enums.DefAttributes;
using Domain.Enums.DefAttributesItems;
using Domain.Enums.Settings;
using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.Context;
using Replicator.Rules.DTOs;

namespace Replicator.Common.Helpers;

// ===> ОСНОВНЫЕ АТРИБУТЫ <===
// "объявляем" все типы, которые нужно будет сериализовать.
// JsonSerializer будет искать свойства этих типов и рекурсивно включать их.
[JsonSerializable(typeof(AppObjectAttributesDto))] 
[JsonSerializable(typeof(AppObjectDefAttributesDto))]

[JsonSerializable(typeof(AppObjectDefItemAttributesDto))]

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
[JsonSerializable(typeof(IAttributeContext))]
// Также включаем типы Enum, если используем JsonStringEnumConverter
[JsonSerializable(typeof(SelFieldMethods))]
public partial class DebugJsonSerializerContext : JsonSerializerContext
{

}