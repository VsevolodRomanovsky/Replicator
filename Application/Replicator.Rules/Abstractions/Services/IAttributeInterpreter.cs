using Domain.Enums.DefAttributes;
using Domain.Models.Attributes;

namespace Replicator.Rules.Abstractions.Services;

public interface IAttributeInterpreter
{
    Task<string> GetTableSourceAsync(Guid objectId);
    Task<bool> IsTimeFilterRequiredAsync(Guid objectId);
    Task<AppObjectDefItemAttributes> GetDefItemsAttributesAsync(Guid objectId);
    Task<SelFieldMethods> GetSelectFieldsMethodAsync(Guid objectId);
    Task<bool> IsEncodeDeptRequiredAsync(Guid objectId);
    Task<bool> IsInstFilter(Guid objectId);
    Task<string> GetGenericFilter(Guid objectId);
    Task<JoinApplyMethods>  GetJoinApplyMethodsAsync(Guid objectId);
    Task<bool> IsInstFilterRequiredAsync(Guid objectId);
    Task<string> GetTableTargetAsync(Guid objectId);
    Task<Domain.Models.Attributes.AppObjectDefAttributesItem?> GetRuleDefinitionAsync(Guid objectId);

}