using Domain.Enums.DefAttributes;
using Domain.Models.Attributes;
using Replicator.Dtos.Attributes;
using Replicator.Services.Query.Options;

namespace Replicator.Dtos.Export;

// DTO для передачи информации о задаче на экспорт одной таблицы
public record ExportTaskInfo(
    PackageMetadataAttributesDto Metadata,
    AppObjectDefItemAttributes FieldsConfiguration,
    string TableSource,
    string QueryFilter,
    JoinApplyMethods QueryFilterMethod,
    bool IsEncodeDeptRequired,
    bool IsInstFilterRequired,
    bool IsTimeFilterRequired,
    SelFieldMethods MethodForSelect,
    IEnumerable<string> FieldsToSelect,
    ExportContext Context
);