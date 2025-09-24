using Domain.Enums;
using Domain.Enums.DefAttributesItems;
using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.DTOs;
using Replicator.Rules.Abstractions.Mappers;

namespace Replicator.Rules.Mappers;

public class AppObjectDefItemAttributesMapper: IAppObjectDefItemAttributesMapper
{
    public AppObjectDefItemAttributes Map(IEnumerable<IDefItemAttributeDto> dtos)
    {
        // ГЛАВНОЕ ИЗМЕНЕНИЕ: Группируем по ID ПОЛЯ (AppObjDefItemId), 
        // а не по ID определения объекта.
        var items = dtos
            .GroupBy(dto => dto.AppObjDefItemId) 
            .Select(fieldGroup => // Теперь каждая 'fieldGroup' - это атрибуты ОДНОГО поля.
            {
                // Создаем базовый объект для этого поля
                var item = new AppObjectDefItemAttributesItem
                {
                    // Ключ группы (fieldGroup.Key) - это и есть правильный ID поля.
                    AppObjDefItemId = fieldGroup.Key,
                    
                    // ObjectId будет одинаковым для всех атрибутов одного поля.
                    // Берем его из первого элемента группы.
                    ObjectId = fieldGroup.First().ObjectId 
                };
                
                // С помощью Aggregate "сворачиваем" все атрибуты из группы в наш один объект item.
                return fieldGroup.Aggregate(item, (currentItem, dto) =>
                {
                    if (!Enum.TryParse<AttrDefItemCodes>(dto.Code, true, out var attrCode))
                        return currentItem;

                    return attrCode switch
                    {
                        AttrDefItemCodes.Alias => currentItem with { Alias = dto.Value ?? string.Empty },
                        AttrDefItemCodes.Column => currentItem with { Column = dto.Value ?? string.Empty },
                        AttrDefItemCodes.FieldAction when Enum.TryParse<FieldActions>(dto.Value, true, out var fa) => currentItem with { FieldAction = fa },
                        AttrDefItemCodes.FieldMapAction when Enum.TryParse<FieldMapActions>(dto.Value, true, out var fma) => currentItem with { FieldMapAction = fma },
                        AttrDefItemCodes.GenericField => currentItem with { GenericField = dto.Value ?? string.Empty },
                        AttrDefItemCodes.GenericValue => currentItem with { GenericValue = dto.Value ?? string.Empty },
                        AttrDefItemCodes.ItemName => currentItem with { ItemName = dto.Value ?? string.Empty },
                        _ => currentItem
                    };
                });
            })
            .ToList();

        return new AppObjectDefItemAttributes { Attributes = items };
    }
}