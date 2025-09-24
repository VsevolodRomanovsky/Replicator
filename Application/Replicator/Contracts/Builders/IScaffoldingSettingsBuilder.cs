using Scaffolding;

namespace Replicator.Contracts.Builders;

public interface IScaffoldingSettingsBuilder
{
    /// <summary>
    /// Создает настройки скафолдинга на основе предоставленных параметров.
    /// </summary>
    ScaffoldingSettings Build();
}