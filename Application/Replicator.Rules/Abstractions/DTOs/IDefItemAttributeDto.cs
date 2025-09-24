namespace Replicator.Rules.Abstractions.DTOs;

/// <summary>
/// Маркерный интерфейс для DTO атрибутов определения правила для поля (AppObjectDefItemAttributes).
/// </summary>
public interface IDefItemAttributeDto : IAttributeDto
{
    public Guid AppObjDefItemId { get; init; }
}