using Application.Base.Dto;

namespace Replicator.Rules.Abstractions.DTOs;

/// <summary>
/// Общий интерфейс для всех DTO атрибутов.
/// </summary>
public interface IAttributeDto: IMapEnumDto
{
    public Guid ObjectId { get; }
}