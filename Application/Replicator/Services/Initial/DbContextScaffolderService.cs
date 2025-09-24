using System.Linq.Dynamic.Core;
using System.Reflection;
using Application.Base.Services.Contracts;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using Replicator.Contracts.Services.Execution.Scaffold;
using Replicator.Models;
using Scaffolding;

namespace Replicator.Services.Initial;

public class DbContextScaffolderService(ILogger<DbContextScaffolderService> logger) : IScaffoldingChainService
{
    private IChainService<ScaffoldingSettings, ScaffoldingResult>? _nextService;

    public void SetNext(IChainService<ScaffoldingSettings, ScaffoldingResult> nextService)
    {
        _nextService = nextService;
    }

    public ScaffoldingResult Execute(ScaffoldingSettings settings)
    {
        // Step 1: Generate scaffolding code in memory
        var codeFiles = Scaffolder.GenerateInMemory(settings);

        // Step 2: Compile the code in memory
        var syntaxTrees = codeFiles.Select(code => CSharpSyntaxTree.ParseText(code)).ToList();
        var references = GetMetadataReferences();
        var compilation = CSharpCompilation.Create(
            settings.AssemblyName ?? "ScaffoldedAssembly",
            syntaxTrees,
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        using var ms = new MemoryStream();
        var result = compilation.Emit(ms);
        if (!result.Success)
        {
            var errors = string.Join(Environment.NewLine,
                result.Diagnostics
                    .Where(d => d.IsWarningAsError || d.Severity == DiagnosticSeverity.Error)
                    .Select(d => $"{d.Id}: {d.GetMessage()}"));
            throw new InvalidOperationException($"Компиляция не удалась:\n{errors}");
        }

        // Step 3: Load the assembly and create DbContext
        ms.Seek(0, SeekOrigin.Begin);
        var assembly = Assembly.Load(ms.ToArray());
        var (dbContext, dbContextOptions) = CreateDbContextInstance(assembly, settings);

        // Step 4: Build and return the result
        var scaffoldingResult = new ScaffoldingResult
        {
            CompiledAssembly = assembly,
            DbContextInstance = dbContext,
            DbContextOptions = dbContextOptions 
        };

        logger.LogInformation("✅ База данных сформирована и скомпилирована в памяти.");
        return _nextService?.Execute(settings) ?? scaffoldingResult;
    }

    private static (DbContext, DbContextOptions) CreateDbContextInstance(Assembly assembly, ScaffoldingSettings settings)
    {
        var contextFullName = $"{settings.AssemblyName}.{settings.ContextName ?? "AppDbContext"}";
        var contextType = assembly.GetType(contextFullName)
                          ?? throw new InvalidOperationException($"DbContext '{contextFullName}' не найден.");

        var optionsBuilderType = typeof(DbContextOptionsBuilder<>).MakeGenericType(contextType);
        var optionsBuilder = Activator.CreateInstance(optionsBuilderType);

        var useNpgsqlMethod = typeof(NpgsqlDbContextOptionsBuilderExtensions)
                                  .GetMethod("UseNpgsql", [optionsBuilderType, typeof(string), typeof(Action<NpgsqlDbContextOptionsBuilder>)])
                              ?? throw new InvalidOperationException("Could not find UseNpgsql method.");

        useNpgsqlMethod.Invoke(null, [optionsBuilder, settings.ConnectionStringBuilder.ConnectionString, null]);

        var optionsProperty = optionsBuilderType.GetProperty("Options", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                              ?? throw new InvalidOperationException("Не удалось найти метод UseNpgsql.");
        
        // Получаем значение опций
        var options = (DbContextOptions)optionsProperty.GetValue(optionsBuilder)!;

        // Создаем экземпляр DbContext
        var dbContextInstance = (DbContext)Activator.CreateInstance(contextType, options)!;

        if(dbContextInstance == null)
            throw new InvalidOperationException("Не удалось создать экземпляр DbContext.");
            
        // Возвращаем и экземпляр, и опции
        return (dbContextInstance, options);
    }

    private static IEnumerable<MetadataReference> GetMetadataReferences()
    {
        var assemblies = new[]
        {
            typeof(object).Assembly,               // System.Private.CoreLib.dll
            Assembly.Load("System.Runtime"),       // System.Runtime
            Assembly.Load("System.Data.Common"),
            Assembly.Load("System.Linq.Expressions"),
            Assembly.Load("Microsoft.EntityFrameworkCore.Abstractions"), 
            typeof(Console).Assembly,              // System.Console.dll
            typeof(Enumerable).Assembly,           // System.Linq.dll
            typeof(Uri).Assembly,                  // System.Private.Uri.dll
            typeof(DbContext).Assembly,            // Microsoft.EntityFrameworkCore.dll
            typeof(RelationalQueryableExtensions).Assembly,
            typeof(NpgsqlModelBuilderExtensions).Assembly,
            typeof(NpgsqlDbContextOptionsBuilder).Assembly,
            typeof(DynamicQueryableExtensions).Assembly
        };

        return assemblies.Select(a => MetadataReference.CreateFromFile(a.Location));
    }
}