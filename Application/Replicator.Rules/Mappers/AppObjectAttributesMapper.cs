using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.Enums;
using Domain.Enums.Attributes;
using Domain.Models.Attributes;
using Logging;
using Replicator.Rules.Abstractions.DTOs;
using Replicator.Rules.Abstractions.Mappers;

namespace Replicator.Rules.Mappers
{
    /// <summary>
    /// Реализует логику преобразования "сырых" DTO атрибутов AppObject
    /// в строго типизированную модель AppObjectAttributes.
    /// </summary>
    public class AppObjectAttributesMapper : IAppObjectAttributesMapper
    {
        /// <summary>
        /// Группирует DTO по ObjectId и преобразует строковые значения в соответствующие Enums.
        /// </summary>
        /// <param name="dtos">Коллекция DTO атрибутов.</param>
        /// <returns>Строго типизированная модель с атрибутами.</returns>
        public AppObjectAttributes Map(IEnumerable<IAttributeDto> dtos)
        {
            var items = new List<AppObjectAttributesItem>();
            var groupedDtos = dtos.GroupBy(dto => dto.ObjectId);

            foreach (var group in groupedDtos)
            {
                var attributesItem = new AppObjectAttributesItem 
                {
                    ObjectId = group.Key
                };

                foreach (var dto in group)
                {
                     if (!Enum.TryParse<AttrCodes>(dto.Code, true, out var attrCode))
                         continue;

                     attributesItem = attrCode switch
                    {
                        AttrCodes.Stamponexp when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { Stamponexp = value },
                        AttrCodes.Parentversionbyguid when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { Parentversionbyguid = value },
                        AttrCodes.UseSmartFilter when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { UseSmartFilter = value },
                        AttrCodes.TimeFilter when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { TimeFilter = value },
                        AttrCodes.UbTimeFilter when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { UbTimeFilter = value },
                        AttrCodes.InstFilter when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { InstFilter = value },
                        AttrCodes.Stamponimp when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { Stamponimp = value },
                        AttrCodes.EncodeDept when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { EncodeDept = value },
                        AttrCodes.HomogenousInstEncode when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { HomogenousInstEncode = value },
                        AttrCodes.AutoHealingEnabled when Enum.TryParse<BoolDirections>(dto.Value, true, out var value) =>
                            attributesItem with { AutoHealingEnabled = value },
                        AttrCodes.InstFilterType when Enum.TryParse<InstFilterTypeDirections>(dto.Value, true,
                            out var instFilterType) => attributesItem with { InstFilterType = instFilterType },
                        AttrCodes.Defbehaviour1 when Enum.TryParse<DefBehaviourDirections>(dto.Value, true,
                            out var defBehaviour1) => attributesItem with { Defbehaviour1 = defBehaviour1 },
                        AttrCodes.Defbehaviour10 when Enum.TryParse<DefBehaviourDirections>(dto.Value, true,
                            out var defBehaviour10) => attributesItem with { Defbehaviour10 = defBehaviour10 },
                        AttrCodes.Defbehaviour100 when Enum.TryParse<DefBehaviourDirections>(dto.Value, true,
                            out var defBehaviour100) => attributesItem with { Defbehaviour100 = defBehaviour100 },
                        AttrCodes.Defdirection1 when Enum.TryParse<DefDirections>(dto.Value, true, out var defDirection1) =>
                            attributesItem with { Defdirection1 = defDirection1 },
                        AttrCodes.Defdirection10 when Enum.TryParse<DefDirections>(dto.Value, true, out var defDirection10)
                            => attributesItem with { Defdirection10 = defDirection10 },
                        AttrCodes.Defdirection100 when Enum.TryParse<DefDirections>(dto.Value, true,
                            out var defDirection100) => attributesItem with { Defdirection100 = defDirection100 },
                        _ => attributesItem
                    };
                }
                items.Add(attributesItem);
            }
            var result = new AppObjectAttributes { Attributes = items };


            return result;
        }
    }
}