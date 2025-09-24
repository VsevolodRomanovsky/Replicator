using AutoMapper;
using Domain.Entities.Replicator;
using Mappings;
using Replicator.Contracts.Dto;

namespace Replicator.Dtos.Settings;

public record SettingsDto: IMapWith<Setting>, ISettingDto
{
    public required string Code { get; init; }
    public string? Value { get; init; }
    
    public void Mapping(Profile profile) => profile.CreateMap<Setting, SettingsDto>();
}