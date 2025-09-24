using DefDatabase.Extension;
using Replicator.Contracts.Providers;
using Replicator.Extensions;
using Replicator.Rules.Extensions;
using ReplicatorDatabase.Extensions;
using ReplicatorDatabase.Providers;
using Replicator.Api.GraphQL;
using Replicator.Infrastructure;
using Replicator.Web.Console.Extensions;


var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;

services
    .AddGraphQLServer()
    .AddQueryType<ObjectTreeQueries>();
var configuration = builder.Configuration;


services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

// === 1. ПОЛУЧАЕМ ССЫЛКИ НА ВСЕ НУЖНЫЕ СБОРКИ ===
var replicatorAssembly = typeof(Replicator.Services.ExportService).Assembly;
var rulesAssembly = typeof(Replicator.Rules.Extensions.DependencyInjection).Assembly;
var webApiAppAssembly = typeof(Replicator.Web.Console.Extensions.DependencyInjection).Assembly;
var dbContextAssembly = typeof(IReplicatorDbContext).Assembly;

// === 2. ЦЕНТРАЛИЗОВАННАЯ РЕГИСТРАЦИЯ MediatR ===
services.AddMediatR(cfg =>
{
    // Сканируем ВСЕ слои приложения на наличие хендлеров
    cfg.RegisterServicesFromAssemblies(replicatorAssembly, rulesAssembly, webApiAppAssembly);
});

// === 3. ЦЕНТРАЛИЗОВАННАЯ РЕГИСТРАЦИЯ AutoMapper ===
services.AddMappings([replicatorAssembly, rulesAssembly, webApiAppAssembly], dbContextAssembly);

// === 4. ВЫЗОВ ОСТАЛЬНЫХ МЕТОДОВ РАСШИРЕНИЯ ===
//Слой инфраструктуры
services.AddReplicatorDatabase(configuration);
services.AddDefDatabase(); 
services.AddRepRepositories();
services.AddDefRepositories();

// Слои "ядерного" приложения (теперь они регистрируют только валидаторы и др.)
services.AddApplicationServices();
services.AddApplicationRulesServices();
services.AddCoreCqrs(); 

// Слой приложения для API
services.AddWebApiApplicationServices();

services.AddSingleton<ISettingContextProvider, SettingContextProvider>();


var app = builder.Build();

// --- 3. КОНФИГУРАЦИЯ КОНВЕЙЕРА (Middleware) ---

app.UseSwagger();
app.UseSwaggerUI();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.MapGraphQL();
app.MapControllers();
app.MapFallbackToFile("index.html");
app.Run();