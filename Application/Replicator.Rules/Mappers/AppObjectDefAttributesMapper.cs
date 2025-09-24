using Domain.Enums;
using Domain.Enums.Attributes;
using Domain.Enums.DefAttributes;
using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.DTOs;
using Replicator.Rules.Abstractions.Mappers;

namespace Replicator.Rules.Mappers
{
    
    /// <summary>
    /// Реализует логику преобразования "сырых" DTO атрибутов AppObjectDefAttributesDto
    /// в строго типизированную модель AppObjectDefAttributes.
    /// </summary>

    public class AppObjectDefAttributesMapper : IAppObjectDefAttributesMapper
    {
        
        /// <summary>
        /// Группирует DTO по ObjectId и преобразует строковые значения в соответствующие Enums или свойства.
        /// </summary>
        /// <param name="dtos">Коллекция DTO атрибутов определения.</param>
        /// <returns>Строго типизированная модель с атрибутами.</returns>
        public AppObjectDefAttributes Map(IEnumerable<IDefAttributeDto> dtos)
        {
            var items = new List<AppObjectDefAttributesItem>();
            var groupedDtos = dtos.GroupBy(dto => dto.ObjectId);
            
            foreach (var group in groupedDtos)
            {
                var attributesItem = new AppObjectDefAttributesItem
                {
                    ObjectId = group.Key
                };

                foreach (var dto in group)
                {
                    if (!Enum.TryParse<AttrDefCodes>(dto.Code, true, out var attrCode))
                        continue;
                    
                    attributesItem = attrCode switch
                    {
                        AttrDefCodes.DfType when Enum.TryParse<DfTypes>(dto.Value, true, out var dfType) => 
                            attributesItem with { DfType = dfType },
                        AttrDefCodes.SelFieldMethod when Enum.TryParse<SelFieldMethods>(dto.Value, true, out var selFieldMethod) => 
                            attributesItem with { SelFieldMethod = selFieldMethod },
                        AttrDefCodes.LastRunPolicy when Enum.TryParse<LastRunPolicies>(dto.Value, true, out var lastRunPolicy) => 
                            attributesItem with { LastRunPolicy = lastRunPolicy },
                        AttrDefCodes.FirstRunDateCalc when Enum.TryParse<FirstRunDateCalcs>(dto.Value, true, out var firstRunDateCalc) => 
                            attributesItem with { FirstRunDateCalc = firstRunDateCalc },
                        AttrDefCodes.JoinApplyMethod when Enum.TryParse<JoinApplyMethods>(dto.Value, true, out var joinApplyMethod) => 
                            attributesItem with { JoinApplyMethod = joinApplyMethod },
                        AttrDefCodes.FilterApplyMethod when Enum.TryParse<FilterApplyMethods>(dto.Value, true, out var filterApplyMethod) => 
                            attributesItem with { FilterApplyMethod = filterApplyMethod },
                        AttrDefCodes.IncludePk when Enum.TryParse<BoolDirections>(dto.Value, true, out var includePk) => 
                            attributesItem with { IncludePk = includePk },
                        AttrDefCodes.SkipWhenNotExist when Enum.TryParse<BoolDirections>(dto.Value, true, out var skipWhenNotExist) => 
                            attributesItem with { SkipWhenNotExist = skipWhenNotExist },
                        AttrDefCodes.IsBlobSource when Enum.TryParse<BoolDirections>(dto.Value, true, out var isBlobSource) => 
                            attributesItem with { IsBlobSource = isBlobSource },
                        AttrDefCodes.Distinct when Enum.TryParse<BoolDirections>(dto.Value, true, out var distinct) => 
                            attributesItem with { Distinct = distinct },
                        AttrDefCodes.TableSource => 
                            attributesItem with { TableSource = dto.Value ?? string.Empty },
                        AttrDefCodes.Order => 
                            attributesItem with { Order = Convert.ToDecimal(dto.Value) },
                        AttrDefCodes.GenericFilter => 
                            attributesItem with { GenericFilter = dto.Value ?? string.Empty },
                        AttrDefCodes.GenericJoin => 
                            attributesItem with { GenericJoin = dto.Value ?? string.Empty },
                        AttrDefCodes.TableTarget => 
                            attributesItem with { TableTarget = dto.Value ?? string.Empty },
                        AttrDefCodes.UpdateMethod => 
                            attributesItem with { UpdateMethod = dto.Value ?? string.Empty },
                        AttrDefCodes.SearchItem => 
                            attributesItem with { SearchItem = dto.Value ?? string.Empty },
                        AttrDefCodes.CommitEvery when int.TryParse(dto.Value, out var commitEvery) => 
                            attributesItem with { CommitEvery = commitEvery },
                        _ => attributesItem
                    };
                }
                items.Add(attributesItem);
            }
            
            return new AppObjectDefAttributes { Attributes = items };
        }
    }
}