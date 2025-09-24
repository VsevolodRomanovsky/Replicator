using System.Reflection;
using AutoMapper;

namespace Mappings;

public class MappingProfile : Profile
{
    public MappingProfile(Assembly applicationAssembly, Assembly dbContextAssembly)
    {
        ApplyMappingsFromAssembly(applicationAssembly);
        ApplyMappingsFromAssembly(dbContextAssembly);
    }

    private void ApplyMappingsFromAssembly(Assembly assembly)
    {
        var mapWithTypes = assembly.GetExportedTypes()
            .Where(type => type.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMapWith<>)))
            .ToList();

        var mapCommandToTypes = assembly.GetExportedTypes()
            .Where(type => type.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMapCommandTo<>)))
            .ToList();

        foreach (var type in mapWithTypes.Concat(mapCommandToTypes))
        {
            var instance = Activator.CreateInstance(type);
            var methodInfo = type.GetMethod("Mapping");
            methodInfo?.Invoke(instance, new object[] { this });
        }
    }
}