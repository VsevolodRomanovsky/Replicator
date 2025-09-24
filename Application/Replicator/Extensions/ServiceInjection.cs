using Application.Base.Factories.Contracts;
using Application.Base.Services.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Querying;
using Replicator.Common.Helpers;
using Replicator.Common.Validators;
using Replicator.Contracts.Builders;
using Replicator.Contracts.Factories;
using Replicator.Contracts.Helpers;
using Replicator.Contracts.Metadata;
using Replicator.Contracts.Providers;
using Replicator.Contracts.Services.Execution;
using Replicator.Contracts.Services.Execution.Encoder;
using Replicator.Contracts.Services.Execution.EntityTypes;
using Replicator.Contracts.Services.Execution.Export;
using Replicator.Contracts.Services.Execution.Files;
using Replicator.Contracts.Services.Execution.Import;
using Replicator.Contracts.Services.Execution.Query;
using Replicator.Contracts.Services.Execution.Scaffold;
using Replicator.Contracts.Services.Execution.Settings;
using Replicator.Contracts.Services.Mappers.SettingMappers;
using Replicator.Factories;
using Replicator.Models;
using Replicator.Services;
using Replicator.Services.Builders;
using Replicator.Services.Encoder;
using Replicator.Services.EntityTypes;
using Replicator.Services.Export;
using Replicator.Services.Files;
using Replicator.Services.Import;
using Replicator.Services.Initial;
using Replicator.Services.Mappers.Settings;
using Replicator.Services.Metadata;
using Replicator.Services.Providers;
using Replicator.Services.Query;
using Replicator.Services.Scaffold;
using Replicator.Services.Settings;
using Scaffolding;

namespace Replicator.Extensions;

public static class ServiceInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // =================================================================================
        // СКАФФОЛДИНГ И ДИНАМИЧЕСКИЙ DB CONTEXT
        // =================================================================================
        
        // 1. Кэш "рецепта" - Singleton. Один на все приложение, хранит состояние.
        services.AddSingleton<IScaffoldingCache, ScaffoldingCache>();

        // 2. Фабрика DbContext - Scoped. Каждый запрос получает свою фабрику,
        //    но все они используют один и тот же Singleton-кэш.
        services.AddScoped<IDynamicDbContextFactory, DynamicDbContextFactory>();

        // 3. Цепочка компиляции и ее участники - Scoped. Они нужны только при первом запуске
        //    для заполнения Singleton-кэша.
        services.AddScoped<IChainService<ScaffoldingSettings, ScaffoldingResult>, DataAccessLayerBuilder>();
        services.AddScoped<IScaffoldingChainService, DbContextScaffolderService>();
        // Добавьте сюда другие ISca_ffoldingChainService, если они у вас есть (SourceCodeGeneratorService, RoslynCompilerService)
        
        services.AddScoped<IScaffoldingSettingsBuilder, ScaffoldingSettingsBuilder>();

        // =================================================================================
        // ОСНОВНЫЕ СЕРВИСЫ ПРИЛОЖЕНИЯ (В основном Scoped)
        // =================================================================================
        
        services.AddScoped<IExportService, ExportService>();
        services.AddScoped<IImportService, ImportService>();
        services.AddScoped<IDirectoryManager, DirectoryManager>();
        services.AddScoped<ISettingMappingService, SettingMappingService>();
        
        services.AddScoped<IQueryExecutor, QueryExecutor>();
        services.AddScoped<IEntityTypeService, EntityTypeService>();
        services.AddScoped<IMetadataService, MetadataService>();
        services.AddScoped<IMetadataUpdater, MetadataUpdater>();
        services.AddScoped<ISiteTopologyProvider, SiteTopologyProvider>();

        // =================================================================================
        // ВСПОМОГАТЕЛЬНЫЕ СЕРВИСЫ И ФАБРИКИ
        // =================================================================================
        
        // Файловые операции
        services.AddScoped<IJsonDataExporter, JsonDataExporter>();
        services.AddScoped<IJsonSchemaExporter, JsonSchemaExporter>();
        services.AddScoped<IJsonComposeExporter, JsonComposeExporter>();
        services.AddScoped<IPackageDistributor, PackageDistributor>();
        services.AddScoped<IFileNameGenerator, FileNameGenerator>();
        services.AddScoped<IJsonImporter, JsonImporter>();

        // Кодировщики
        services.AddScoped<IDepartmentIdEncoder, DepartmentIdEncoder>();

        // Мапперы
        services.AddScoped<ISettingsMapper, SettingsMapper>();

        // Фабрики для объектов, требующих runtime-параметры.
        // Сами фабрики могут быть Transient или Scoped, т.к. они stateless.
        services.AddTransient<IDynamicQueryBuilderFactory<DynamicQueryBuilder>, DynamicQueryBuilderFactory>();
        services.AddTransient<IImportValidatorFactory, ImportValidatorFactory>();
        
        // =================================================================================
        // ВЫСОКОУРОВНЕВЫЕ СЕРВИСЫ ПРОЦЕССОВ
        // =================================================================================
        
        // --- Экспорт ---
        services.AddScoped<IPreparationExportService, PreparationExportService>();
        services.AddScoped<IPreparationExportIteratorService, PreparationExportIteratorService>();
        services.AddScoped<IDataExportProcessor, DataExportProcessor>();
        services.AddScoped<ICompletionExportService, CompletionExportService>();
        services.AddScoped<IExportTasksFactory, ExportTasksFactory>();
        services.AddScoped<IFilterProcessor, FilterProcessor>();
        
        // --- Импорт ---
        services.AddScoped<IPreparationImportService, PreparationImportService>();
        services.AddScoped<IPackageFinderService, PackageFinderService>();
        services.AddScoped<IDataImportProcessor, DataImportProcessor>();
        services.AddScoped<ICompletionImportService, CompletionImportService>();

        return services;
    }
}