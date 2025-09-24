using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace Scaffolding;

/// <summary>
/// Настройки определяющие, как база данных структурируется в файлы сущностей и контекста.
/// </summary>
[SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
public class ScaffoldingSettings
{
    /// <summary>
    /// Initialize a new instance of the <see cref="ScaffoldingSettings"/> class.
    /// </summary>
    /// <param name="connectionStringBuilder"></param>
    public ScaffoldingSettings(DbConnectionStringBuilder connectionStringBuilder)
    {
        ConnectionStringBuilder = connectionStringBuilder;
    }
    
    public string?  DllName { get; init; }
    
    public string? AssemblyName { get; init; }

    /// <summary>
    /// Конструктор строк подключения к БД
    /// </summary>
    public DbConnectionStringBuilder ConnectionStringBuilder { get; init; }

    /// <summary>
    /// Имя DbContext, которое необходимо сгенерировать.
    /// По умолчанию используется имя базы данных.
    /// </summary>
    public string? ContextName { get; init; }

    /// <summary>
    /// The tables to generate entity types for. Use an empty array to scaffold all available tables.
    /// </summary>
    public IEnumerable<string> Tables { get; init; } = [];

    /// <summary>
    /// The schemas of tables to generate entity types for. Use an empty array to scaffold all available schemas.
    /// </summary>
    public IEnumerable<string> Schemas { get; init; } = [];

    /// <summary>
    /// Пространство имен, используемое для сущностей. Соответствует каталогу по умолчанию
    /// </summary>
    public string? ModelNamespace { get; init; }

    /// <summary>
    /// Пространство имен, используемое в DbContext. Соответствует каталогу по умолчанию.
    /// </summary>
    public string? ContextNamespace { get; init; }

    /// <summary>
    /// The newline string to use for scaffolded files.
    /// Defaults depends on the current platform, i.e. <c>\r\n</c> for non-Unix platforms or <c>\n</c> for Unix platforms.
    /// </summary>
    public string NewLine { get; init; } = Environment.NewLine;

    /// <summary>
    /// A predicate that returns <c>true</c> if the table must be added to the scaffolded model, <c>false</c> otherwise.
    /// Defaults to include all tables in the scaffolded model.
    /// </summary>
    public Predicate<DatabaseTable> FilterTable { get; init; } = _ => true;

    /// <summary>
    /// Функция для потенциального переименования предлагаемого имени сущности.
    /// По умолчанию используется предлагаемое имя сущности.
    /// </summary>
    public Func<string, DatabaseTable, string> RenameEntity { get; init; } = (entityName, _) => entityName;

    /// <summary>
    /// A predicate that returns <c>true</c> if the column must be added to the scaffolded model, <c>false</c> otherwise.
    /// Defaults to include all columns in the scaffolded model.
    /// </summary>
    public Predicate<DatabaseColumn> FilterColumn { get; init; } = _ => true;

    /// <summary>
    /// A function to potentially rename the proposed property name.
    /// Defaults to using the proposed property name.
    /// </summary>
    public Func<string, DatabaseColumn, string> RenameProperty { get; init; } = (propertyName, _) => propertyName;

    /// <summary>
    /// A function to potentially rename the proposed dependent end navigation property name.
    /// Defaults to using the proposed property name.
    /// </summary>
    public Func<string, IReadOnlyForeignKey, string> RenameDependentEndNavigation { get; init; } = (propertyName, _) => propertyName;

    /// <summary>
    /// A function to potentially rename the proposed principal end navigation property name.
    /// Defaults to using the proposed property name.
    /// </summary>
    public Func<string, IReadOnlyForeignKey, string, string> RenamePrincipalEndNavigation { get; init; } = (propertyName, _, _) => propertyName;

    /// <summary>
    /// An optional <see cref="IComparer{T}"/> used to sort columns.
    /// Defaults to <c>null</c>, i.e. the columns are scaffolded in the order they appear in the table.
    /// <para/>
    /// Use <see cref="ColumnNameComparer"/> to sort columns by name.
    /// </summary>
    public IComparer<DatabaseColumn>? SortColumnsComparer { get; init; }

    /// <summary>
    /// Сообщает об операциях по созданию шаблонов.
    /// По умолчанию сообщает об ошибках, предупреждениях и информационных сообщениях на консоли с помощью метода <see cref="Console.WriteLine()"/>.
    /// </summary>
    public IOperationReportHandler ReportHandler { get; init; } = new OperationReportHandler(
        errorHandler: message => Console.WriteLine($"❌ {message}"),
        warningHandler: message => Console.WriteLine($"⚠️ {message}"),
        informationHandler: message => Console.WriteLine($"⚠️ {message}"),
        verboseHandler: message => Console.WriteLine($"💬 {message}")
    );

    /// <summary>
    /// An optional callback to configure EntityFramework Core design-time service collection.
    /// The <see cref="ServiceCollectionExtensions.Replace{TService,TImplementation}"/> method can be used to easily replace an interface with a custom implementation.
    /// </summary>
    public Action<IServiceCollection>? ConfigureServices { get; init; }
}