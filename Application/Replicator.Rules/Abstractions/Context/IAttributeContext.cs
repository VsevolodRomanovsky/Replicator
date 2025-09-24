using Domain.Models.Attributes;

namespace Replicator.Rules.Abstractions.Context;

/// <summary>
/// Представляет единую точку доступа к строго типизированным и сгруппированным атрибутам.
/// Этот интерфейс определяет контракт для уровня Application.
/// </summary>
public interface IAttributeContext
{
    AppObjectAttributes AppObjectAttributes { get; }
    AppObjectDefAttributes AppObjectDefAttributes { get; init; }
    AppObjectDefItemAttributes AppObjectDefItemAttributes { get; init; }
}