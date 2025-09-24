using Microsoft.EntityFrameworkCore;

namespace Application.Base.Factories.Contracts;

public interface IDynamicDbContextFactory
{
    /// <summary>
    /// Создает экземпляр DbContext, при необходимости принудительно выполняя перекомпиляцию.
    /// </summary>
    /// <param name="forceRecompile">Если true, перекомпилирует DbContext, даже если он кэширован.</param>
    /// <returns>Экземпляр DbContext или null, если создание не удалось.</returns>
    DbContext? CreateDbContext(bool forceRecompile = false);
}