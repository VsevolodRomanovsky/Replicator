using AutoMapper;

namespace Mappings;

public interface IMapCommandTo<T>
{
    void Mapping(Profile profile) => profile.CreateMap(GetType(), typeof(T));
}