using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectDetail;
using Replicator.Web.Console.ViewModels.ObjectDetail;
using System.Globalization;
using System.Reflection;

namespace Replicator.Web.Console.Mappers.ObjectDetail
{
    public class GenericDetailMapper : IViewModelToDetailMapper
    {
        public ObjectDetailViewModel MapToDetail<TDto>(TDto dto) where TDto : class
        {
            if (dto == null)
                return new ObjectDetailViewModel { Groups = new() };

            var type = dto.GetType();

            var objectAttr = type.GetCustomAttribute<DetailObjectAttribute>()
                ?? throw new InvalidOperationException($"Тип {type.Name} не содержит атрибута [DetailObject].");

            var refObject = (int)objectAttr.RefObject;


            var details = type.GetProperties()
                .Select(p => (Property: p, Attr: p.GetCustomAttribute<DetailFieldAttribute>()))
                .Where(x => x.Attr != null)
                .Select(x =>
                {
                    var raw = x.Property.GetValue(dto);
                    var value = raw switch
                    {
                        null => string.Empty,
                        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                        _ => raw.ToString() ?? string.Empty
                    };

                    return new
                    {
                        x.Attr!.Group,
                        Detail = new ObjectDetailDto
                        {
                            RefObject = refObject,
                            Name = x.Attr.Name ?? x.Property.Name.ToLowerInvariant(),
                            Label = x.Attr.Label,
                            Value = value,
                            Order = x.Attr.Order,
                            Editable = x.Attr.Editable,
                            FieldType = x.Attr.FieldType.ToString(),
                            DropdownUrl = x.Attr.DropdownUrl
                        }
                    };
                })
                .ToList();

            var grouped = details
               .GroupBy(d => d.Group.ToString().ToLowerInvariant())
               .ToDictionary(
                   g => g.Key,
                   g => g.OrderBy(x => x.Detail.Order).Select(x => x.Detail).ToList()
               );

            return new ObjectDetailViewModel
            {
                Groups = grouped
            };
        }
    }
}
