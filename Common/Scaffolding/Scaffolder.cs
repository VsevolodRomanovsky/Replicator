using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Scaffolding;
using Microsoft.EntityFrameworkCore.Scaffolding.Internal;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL.Design.Internal;

namespace Scaffolding;

/// <summary>
/// Создает класс EntityFramework Core DbContext и связанные с ним сущности из существующей базы данных.
/// </summary>
public static class Scaffolder
{
    [SuppressMessage("Avoid uninstantiated internal classes", "CA1812", Justification = "It's instantiated through dependency injection")]
    private sealed class DesignTimeServices : IDesignTimeServices
    {
        [ThreadStatic]
        [SuppressMessage("ReSharper", "InconsistentNaming")]
        public static ScaffoldingSettings? CurrentSettings;

        public void ConfigureDesignTimeServices(IServiceCollection serviceCollection)
        {
            if (CurrentSettings == null)
                throw new InvalidOperationException("The current settings must not be null");

            serviceCollection.AddSingleton(CurrentSettings);
            serviceCollection.AddFiltering();
            //serviceCollection.AddRenaming();
            serviceCollection.AddWorkarounds();
            CurrentSettings.ConfigureServices?.Invoke(serviceCollection);

            CurrentSettings = null;
        }
    }
    
    /// <summary>
    /// Генерирует DbContext и код сущностей в памяти на основе предоставленных настроек.
    /// </summary>
    /// <param name="settings">Параметры скафолдинга.</param>
    /// <param name="configureServices">параметр для разрешения внедрения спцифичного для тестов DatabaseModelFactory></param>
    /// <returns>Список сгенерированных строк кода.</returns>
    public static IEnumerable<string> GenerateInMemory(ScaffoldingSettings settings, Action<IServiceCollection>? configureServices = null)
    {
        ArgumentNullException.ThrowIfNull(settings);
        
        // Настраиваем коллекцию сервисов
        var serviceCollection = new ServiceCollection()
            .AddEntityFrameworkDesignTimeServices(); // Основные службы времени проектирования EF
        
        // Добавление специфичных служб времени проектирования для Npgsql 
        var npgsqlDesignTimeServices = new NpgsqlDesignTimeServices();
        npgsqlDesignTimeServices.ConfigureDesignTimeServices(serviceCollection);
        
        serviceCollection
            .AddSingleton<IScaffoldingModelFactory, FilteringScaffoldingModelFactory>()
            .AddSingleton<ICandidateNamingService, RenamingCandidateNamingService>()
            .AddSingleton<ICSharpUtilities, WorkaroundCSharpUtilities>()
            .AddSingleton(settings); // Регистрация настроек для DesignTimeServices
        
        // Разрешить тестам переопределять службы, например, IDatabaseModelFactory
        configureServices?.Invoke(serviceCollection);

        // Build the service provider
        var serviceProvider = serviceCollection.BuildServiceProvider();
        var scaffolder = serviceProvider.GetRequiredService<IReverseEngineerScaffolder>();

        var modelNamespace = settings.AssemblyName;
        var contextNamespace = settings.AssemblyName;

        // Текущие настройки для DesignTimeServices
        DesignTimeServices.CurrentSettings = settings;
        var scaffoldedModel = scaffolder.ScaffoldModel(
            connectionString: settings.ConnectionStringBuilder.ConnectionString,
            databaseOptions: new DatabaseModelFactoryOptions(tables: settings.Tables, schemas: settings.Schemas),
            modelOptions: new ModelReverseEngineerOptions
            {
                UseDatabaseNames = true,
                NoPluralize = true
            },
            codeOptions: new ModelCodeGenerationOptions
            {
                ContextName = settings.ContextName ?? "AppDbContext",
                ModelNamespace = modelNamespace,
                ContextNamespace = contextNamespace,
                UseDataAnnotations = false,
                SuppressConnectionStringWarning = true
            }
        );

        // Collect all generated code into a list
        var codeFiles = new List<string> { scaffoldedModel.ContextFile.Code };
        codeFiles.AddRange(scaffoldedModel.AdditionalFiles.Select(f => f.Code));

        DesignTimeServices.CurrentSettings = null;
        return codeFiles;
    }
}