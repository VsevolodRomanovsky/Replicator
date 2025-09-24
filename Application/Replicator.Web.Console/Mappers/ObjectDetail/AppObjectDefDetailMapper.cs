using Domain.Enums.ObjectDetail;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.AppObjectDef;
using Replicator.Web.Console.DTOs.ObjectDetail;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Mappers.ObjectDetail
{
    public class AppObjectDefDetailMapper : IViewModelToDetailMapper<AppObjectDefDetailDto>
    {
        public ObjectDetailViewModel MapToDetail(AppObjectDefDetailDto def)
        {
            var generic = new GenericDetailMapper();
            var vm = generic.MapToDetail(def); // теперь вернёт Groups вместо Details

            var kv = vm.Groups.FirstOrDefault(g => g.Value.Any(d => d.Name == "TableSourceOrTarger"));
            var tableDetail = kv.Value?.FirstOrDefault(d => d.Name == "TableSourceOrTarger");

            if (tableDetail != null)
            {
                switch (def.Deftype)
                {
                    case 1: 
                        tableDetail.Label = "Table Source";
                        tableDetail.Name = "tableSource";

                        kv.Value.Remove(tableDetail);
                        vm.Groups.GetOrAdd("dataSource", () => new List<ObjectDetailDto>())
                            .Add(tableDetail);
                        break;

                    case 2: 
                        tableDetail.Label = "Table Target";
                        tableDetail.Name = "tableTarget";

                        kv.Value.Remove(tableDetail);
                        vm.Groups.GetOrAdd("dataTarget", () => new List<ObjectDetailDto>())
                            .Add(tableDetail);

                        foreach (var group in vm.Groups.Values)
                            group.RemoveAll(d => d.Name == "GenericFilter");

                        break;
                }
            }

            return vm;
        }
    }
    public static class DictionaryExtensions
    {
        public static TValue GetOrAdd<TKey, TValue>(
            this IDictionary<TKey, TValue> dict,
            TKey key,
            Func<TValue> factory)
        {
            if (!dict.TryGetValue(key, out var value))
            {
                value = factory();
                dict[key] = value;
            }
            return value;
        }
    }

}
