using CommandLine;
using Common.Base.OperationReport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Replicator.CommandLine.Contracts;
using Replicator.Contracts.Providers;
using Replicator.Contracts.Services.Execution;
using Replicator.Contracts.Services.Execution.Settings;
using ReplicatorDatabase.Context;

namespace Replicator.CommandLine
{
    /// <summary>
    /// Главный класс приложения, отвечающий за парсинг аргументов и запуск основных операций.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Точка входа в приложение.
        /// </summary>
        public static async Task Main(string[] args)
        {
            var host = HostBuilder.BuildHost(args);
            var parser = new Parser(with => with.EnableDashDash = true);
            await parser.ParseArguments<Options>(args)
                .MapResult(
                    opts => RunCommandAsync(host.Services, opts),
                    errs => Task.FromResult(1)
                );
        }

        /// <summary>
        /// Выполняет основную команду (импорт/экспорт/миграция) на основе предоставленных опций.
        /// </summary>
        private static async Task<int> RunCommandAsync(IServiceProvider services, Options options)
        {
            using var scope = services.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var reportHandler = services.GetRequiredService<IOperationReportHandler>();
            try
            {
                if (!options.Import && !options.Export && !options.MigrateDatabase)
                {
                    reportHandler.OnError("Неверный аргумент. Используйте -i для импорта, -e для экспорта, -m применения миграций.");
                    return 1;
                }
                
                if (options.MigrateDatabase)
                {
                    var dbContextFactory = scopedServices.GetRequiredService<IDbContextFactory<ReplicatorDbContext>>();
                    await using var context = await dbContextFactory.CreateDbContextAsync();
                    reportHandler.OnInformation("Применение миграций к базе данных Replicator...");
                    await context.Database.MigrateAsync();
                    reportHandler.OnInformation("Миграции успешно применены.");
                    return 0;
                }
                
                // Аутентификация
                var authService = scopedServices.GetRequiredService<IAuthentication>();
                if (!await authService.AuthenticateUserAsync())
                {
                    return 1; // Ошибка аутентификации
                }
                
                // Получение и установка настроек
                var settingMappingService = scopedServices.GetRequiredService<ISettingMappingService>();
                var settingContextProvider = scopedServices.GetRequiredService<ISettingContextProvider>();
            
                var dbSettingsContext = await settingMappingService.GetSettingContextAsync(CancellationToken.None, "dataconnections");
                var folderSettingsContext = await settingMappingService.GetSettingContextAsync(CancellationToken.None, "workingfolders");
            
                settingContextProvider.SetSettingContext(dbSettingsContext);
                settingContextProvider.SetSettingContext(folderSettingsContext);
                
                // Запуск основной логики
                if (options.Export)
                {
                    var exportService = scopedServices.GetRequiredService<IExportService>();
                    await exportService.Export(CancellationToken.None);
                }
                else if (options.Import)
                {
                    var importService = scopedServices.GetRequiredService<IImportService>();
                    await importService.Import(CancellationToken.None);
                }

                reportHandler.OnInformation("Операция успешно завершена.");
                return 0;

            }
            catch (Exception ex)
            {
                // Глобальный обработчик ошибок
                reportHandler.OnError($"Произошла непредвиденная ошибка: {ex.Message}");
                // Подробности в лог или консоль для отладки
                Console.WriteLine(ex.ToString()); 
                return 1; // Возвращаем код ошибки
            }
        }
    }
}