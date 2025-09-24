using Application.Base.Factories.Contracts;
using Application.Base.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Builders;
using Replicator.Contracts.Services.Execution.Scaffold;
using Replicator.Models;
using Scaffolding;

namespace Replicator.Factories;

/// <summary>
/// Потокобезопасная фабрика для создания экземпляров динамически скомпилированного DbContext.
/// Выполняет дорогостоящую операцию компиляции только один раз, а затем быстро
/// создает новые экземпляры DbContext для каждого потока.
/// </summary>
public class DynamicDbContextFactory(
    IScaffoldingCache scaffoldingCache,
    IChainService<ScaffoldingSettings, ScaffoldingResult> compilationChain,
    IScaffoldingSettingsBuilder settingsBuilder, 
    ILogger<DynamicDbContextFactory> logger)
    : IDynamicDbContextFactory
{
    private readonly IChainService<ScaffoldingSettings, ScaffoldingResult> _chainService = compilationChain ?? throw new ArgumentNullException(nameof(compilationChain));
    private readonly IScaffoldingSettingsBuilder _settingsBuilder = settingsBuilder ?? throw new ArgumentNullException(nameof(settingsBuilder));
    //private ScaffoldingResult? _scaffoldingResult;
    
    // Кэшируем не сам экземпляр, а "рецепт" для его создания.
    private volatile ScaffoldingRecipe? _recipe;
    private readonly object _lock = new();

    public DbContext? CreateDbContext(bool forceRecompile = false)
    {
        // 1. Пытаемся получить "рецепт" из Singleton-кэша.
        var recipe = scaffoldingCache.GetRecipe();
        
        // 2. Если "рецепта" в кэше нет (самый первый запуск приложения)...
        if (recipe == null)
        {
            logger.LogInformation("Кэш 'рецепта' DbContext пуст. Запуск первичной компиляции...");
            
            var settings = settingsBuilder.Build();
            var scaffoldingResult = compilationChain.Execute(settings);
            
            if (scaffoldingResult.DbContextInstance == null)
                throw new InvalidOperationException("Первичный экземпляр DbContext не был создан.");
            
            // Создаем новый "рецепт".
            recipe = new ScaffoldingRecipe(
                scaffoldingResult.DbContextInstance.GetType(),
                scaffoldingResult.DbContextOptions!
            );
            
            // ...и сохраняем его в Singleton-кэш для всех будущих запросов.
            scaffoldingCache.SetRecipe(recipe);
            logger.LogInformation("Первичная компиляция завершена. 'Рецепт' сохранен в Singleton-кэше.");
            
            // Возвращаем самый первый созданный экземпляр, чтобы не тратить его зря.
            return scaffoldingResult.DbContextInstance;
        }
        
        // 3. Если "рецепт" уже был в кэше, быстро создаем новый экземпляр DbContext.
        logger.LogInformation("Создание нового экземпляра DbContext типа '{ContextTypeName}' из кэшированного 'рецепта'.", recipe.ContextType.Name);
        var instance = (DbContext)Activator.CreateInstance(recipe.ContextType, recipe.Options)!;
        return instance;
    }
}