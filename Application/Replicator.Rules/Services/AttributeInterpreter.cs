using System.Linq.Expressions;
using Domain.Enums.Attributes;
using Domain.Enums.DefAttributes;
using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.Context;
using Replicator.Rules.Abstractions.Providers;
using Replicator.Rules.Abstractions.Services;

namespace Replicator.Rules.Services;

/// <summary>
/// Реализация <see cref="IAttributeInterpreter"/>.
/// Предоставляет удобные методы для чтения бизнес-правил из <see cref="IAttributeContext"/>.
/// Не знает, как был создан контекст, получая его от <see cref="IAttributeContextProvider"/>.
/// </summary>
public class AttributeInterpreter : IAttributeInterpreter
{
    // Lazy<T> гарантирует, что асинхронная операция по получению контекста
    // будет выполнена только один раз при первом обращении.
    private readonly Lazy<Task<IAttributeContext>> _contextProviderTask;

    /// <summary>
    /// Инициализирует новый экземпляр, который будет работать с указанным типом операции.
    /// </summary>
    /// <param name="contextProvider">Поставщик для получения контекста.</param>
    /// <param name="defType">Тип операции (Import/Export), для которого нужны правила.</param>
    public AttributeInterpreter(IAttributeContextProvider contextProvider, Domain.Enums.DefTypes defType)
    {
        _contextProviderTask = new Lazy<Task<IAttributeContext>>(
            () => contextProvider.GetAttributeContextAsync(defType, CancellationToken.None)
        );
    }
    
    // Приватный метод для удобного доступа к результату ленивой задачи
    private async Task<IAttributeContext> GetContextAsync() => await _contextProviderTask.Value;
    
    // --- Реализация методов ---
    
    public async Task<string> GetTableSourceAsync(Guid objectId)
    {
        var attributeItem = await GetDefAttributeItemAsync(objectId);
        return GetTableName(attributeItem, item => item.TableSource, objectId);
    }

    public async Task<bool> IsTimeFilterRequiredAsync(Guid objectId)
    {
        var context = await GetContextAsync();
        var specificAttribute = context.AppObjectAttributes.Attributes?
            .FirstOrDefault(attr => attr.ObjectId == objectId);
            
        // Правило: фильтр включен по-умолчанию, даже если атрибута нет.
        // Отключается только явным значением 'False'.
        return specificAttribute?.TimeFilter != BoolDirections.False;
    }

    public Task<bool> IsInstFilter(Guid objectId)
    {
        throw new NotImplementedException();
    }

    public async Task<string> GetGenericFilter(Guid objectId)
    {
        var context = await GetContextAsync();
        var specificAttribute = context.AppObjectDefAttributes.Attributes?
            .FirstOrDefault(attr => attr.ObjectId == objectId);
        
        return specificAttribute?.GenericFilter ?? string.Empty;
    }

    public async Task<AppObjectDefItemAttributes> GetDefItemsAttributesAsync(Guid objectId)
    {
        var context = await GetContextAsync();
        var filteredAttributes = context.AppObjectDefItemAttributes.Attributes?
            .Where(itemAttr => itemAttr.ObjectId == objectId)
            .ToList() ?? new List<AppObjectDefItemAttributesItem>();

        return new AppObjectDefItemAttributes { Attributes = filteredAttributes };
    }
    
    public async Task<SelFieldMethods> GetSelectFieldsMethodAsync(Guid objectId)
    {
        var attributeItem = await GetDefAttributeItemAsync(objectId);
        // По-умолчанию - OnlySelected, если не указано иное.
        return attributeItem?.SelFieldMethod == SelFieldMethods.AllExceptExcluded 
            ? SelFieldMethods.AllExceptExcluded 
            : SelFieldMethods.OnlySelected;
    }

    public async Task<JoinApplyMethods> GetJoinApplyMethodsAsync(Guid objectId)
    {
        var attributeItem = await GetDefAttributeItemAsync(objectId);
        return attributeItem?.JoinApplyMethod switch
        {
            JoinApplyMethods.OverwriteDefault => JoinApplyMethods.OverwriteDefault,
            JoinApplyMethods.UseDefault => JoinApplyMethods.UseDefault,
            _ => JoinApplyMethods.JoinWithDefault
        };
    }
    
    public async Task<bool> IsEncodeDeptRequiredAsync(Guid objectId)
    {
        var context = await GetContextAsync();
        return context.AppObjectAttributes.Attributes?
            .Any(attr => attr.ObjectId == objectId && attr.EncodeDept == BoolDirections.True) ?? false;
    }

    public async Task<bool> IsInstFilterRequiredAsync(Guid objectId)
    {
        var context = await GetContextAsync();
        var o = context.AppObjectAttributes.Attributes?
            .FirstOrDefault(attr => attr.ObjectId == objectId);
        return o?.InstFilter != BoolDirections.False;
    }

    public async Task<string> GetTableTargetAsync(Guid objectId)
    {
        var attributeItem = await GetDefAttributeItemAsync(objectId);
        return GetTableName(attributeItem, item => item.TableTarget, objectId);
    }
    
    // --- Приватные хелперы (перенесены из AttributeWorker) ---
    
    private async Task<AppObjectDefAttributesItem?> GetDefAttributeItemAsync(Guid objectId)
    {
        var context = await GetContextAsync();
        return context.AppObjectDefAttributes.Attributes?
            .FirstOrDefault(attr => attr.ObjectId == objectId);
    }
    
    private string GetTableName(
        AppObjectDefAttributesItem? item, 
        Expression<Func<AppObjectDefAttributesItem, string?>> propertySelector, 
        Guid objectId)
    {
        var memberExpression = (MemberExpression)propertySelector.Body;
        var attributeName = memberExpression.Member.Name;
        
        string? fullTableName = (item != null) 
            ? propertySelector.Compile().Invoke(item) 
            : null;

        if (string.IsNullOrEmpty(fullTableName))
        {
            throw new InvalidOperationException($"Атрибут '{attributeName}' не найден или пуст для объекта с ObjectId: {objectId}.");
        }
        
        var parts = fullTableName.Split('.');
        return parts.Length > 1 ? parts[1] : fullTableName;
    }
    
    public async Task<AppObjectDefAttributesItem?> GetRuleDefinitionAsync(Guid objectId)
    {
        // Просто делаем наш внутренний метод публичным под более понятным именем
        return await GetDefAttributeItemAsync(objectId);
    }
}