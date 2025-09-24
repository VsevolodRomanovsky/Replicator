using DefDatabase.Extension;
using MessageHandling;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Replicator.CommandLine.Contracts;
using Replicator.CommandLine.Services;
using Replicator.Contracts.Providers;
using Replicator.Extensions;
using Replicator.Infrastructure;
using Replicator.Rules.Extensions;
using ReplicatorDatabase.Extensions;
using ReplicatorDatabase.Providers;

namespace Replicator.CommandLine
{
    /// <summary>
    /// Отвечает за конфигурацию и построение хоста приложения, включая настройку DI-контейнера.
    /// </summary>
    public static class HostBuilder
    {
        /// <summary>
        /// Создает и конфигурирует IHost.
        /// </summary>
        public static IHost BuildHost(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration(config =>
                {
                    //config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                    config.AddEnvironmentVariables();
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddLogging(loggingBuilder =>
                    {
                        loggingBuilder.ClearProviders(); // Очистить провайдеров по умолчанию
                        loggingBuilder.AddConsole();     // Добавляем вывод в консоль
                    });
                    
                    // Регистрируем все сервисы в одном месте
                    services.AddSingleton<IAuthentication, Authentication>();
                    services.AddSingleton<IUserInput, ConsoleUserInput>();
                    services.AddSingleton(DefaultOperationReportHandler.CreateConsoleHandler());
                    
                    var replicatorAssembly = typeof(Replicator.Services.ExportService).Assembly;
                    var rulesAssembly = typeof(Replicator.Rules.Extensions.DependencyInjection).Assembly;
                    var dbContextAssembly = typeof(IReplicatorDbContext).Assembly;
                    
                    services.AddMediatR(cfg =>
                    {
                        cfg.RegisterServicesFromAssemblies(replicatorAssembly, rulesAssembly);
                    });
                    services.AddMappings([replicatorAssembly, rulesAssembly], dbContextAssembly);
                    
                    // Добавляем кастомные группы регистраций
                    services.AddReplicatorDatabase(context.Configuration);
                    services.AddDefDatabase(); // Этот метод нужно будет исправить
                    
                    services.AddRepRepositories();
                    services.AddDefRepositories();
                    
                    services.AddApplicationServices();
                    services.AddApplicationRulesServices();
                    
                    services.AddCoreCqrs();
                    
                    // Провайдер настроек должен быть Singleton, чтобы хранить настройки между вызовами.
                    services.AddSingleton<ISettingContextProvider, SettingContextProvider>();

                })
                .Build();
        }
    }
}