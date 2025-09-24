using Application.Base.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design.Internal;
using Microsoft.EntityFrameworkCore.Scaffolding;
using Microsoft.EntityFrameworkCore.Scaffolding.Internal;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Npgsql;
using Replicator.Contracts.Builders;
using Replicator.Factories;
using Replicator.Models;
using Replicator.Services.Initial;
using ReplicatorDatabase.Tests.Database;
using Scaffolding;

namespace ReplicatorDatabase.Tests;

[Collection("ScaffoldingTests")]
public class ScaffoldingTests
{
    private readonly Mock<IOperationReporter> _reporterMock;
    private readonly ScaffoldingSettings _validSettings;
    
    public ScaffoldingTests()
    {
        _reporterMock = new Mock<IOperationReporter>();
        _validSettings = new ScaffoldingSettings(new NpgsqlConnectionStringBuilder("Host=localhost;Database=Replicator;Username=Replicator;Password=Replicator"));
    }
    
    [Fact]
    public void Scaffolder_GenerateInMemory_ReturnsCodeFiles_WhenSettingsAreValid()
    {
        // подготовка
        var settings = _validSettings;
        var testFactory = new TestDatabaseModelFactory();
        Action<IServiceCollection>? configureServices = sc => sc.AddSingleton<IDatabaseModelFactory>(testFactory);

        // действие
        var codeFiles = Scaffolder.GenerateInMemory(settings, configureServices);

        // утвержение
        Assert.NotEmpty(codeFiles);
    }
    
    [Fact]
    public void Scaffolder_GenerateInMemory_ThrowsException_WhenSettingsAreNull()
    {
        Assert.Throws<ArgumentNullException>(() => Scaffolder.GenerateInMemory(null!));
    }
    
    [Fact]
    public void DbContextScaffolderService_Execute_CreatesDbContext_WhenValidSettingsProvided()
    {
        var logger = new Logger<DbContextScaffolderService>(new LoggerFactory());
        // подготовка
        var service = new DbContextScaffolderService(logger);

        // действие
        var result = service.Execute(_validSettings);

        // утвержение
        Assert.NotNull(result.DbContextInstance);
        Assert.NotNull(result.CompiledAssembly);
    }
    
    // [Fact]
    // public void DynamicDbContextFactory_CreateDbContext_ReturnsCachedInstance_WhenForceRecompileIsFalse()
    // {
    //     // подготовка
    //     var chainServiceMock = new Mock<IChainService<ScaffoldingSettings, ScaffoldingResult>>();
    //     var settingsBuilderMock = new Mock<IScaffoldingSettingsBuilder>();
    //     var cachedResult = new ScaffoldingResult { DbContextInstance = new Mock<DbContext>().Object };
    //     var factory = new DynamicDbContextFactory(chainServiceMock.Object, settingsBuilderMock.Object);
    //     factory.GetType().GetField("_scaffoldingResult", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
    //         ?.SetValue(factory, cachedResult);
    //
    //     // действие
    //     var dbContext = factory.CreateDbContext(false);
    //
    //     // утвержение
    //     Assert.Same(cachedResult.DbContextInstance, dbContext);
    // }
    //
    // [Fact]
    // public void DynamicDbContextFactory_CreateDbCoсntext_Recompiles_WhenForceRecompileIsTrue()
    // {
    //     // подготовка
    //     var chainServiceMock = new Mock<IChainService<ScaffoldingSettings, ScaffoldingResult>>();
    //     var settingsBuilderMock = new Mock<IScaffoldingSettingsBuilder>();
    //     var newResult = new ScaffoldingResult { DbContextInstance = new Mock<DbContext>().Object };
    //     chainServiceMock.Setup(c => c.Execute(It.IsAny<ScaffoldingSettings>())).Returns(newResult);
    //     settingsBuilderMock.Setup(b => b.Build()).Returns(_validSettings);
    //     var factory = new DynamicDbContextFactory(chainServiceMock.Object, settingsBuilderMock.Object);
    //
    //     // действие
    //     var dbContext = factory.CreateDbContext(true);
    //
    //     // утвержение
    //     Assert.Same(newResult.DbContextInstance, dbContext);
    // }
    
    //[Fact]
    // public void FilteringScaffoldingModelFactory_FiltersTables_WhenFilterTableIsSet()
    // {
    //     // Arrange
    //     var settings = new ScaffoldingSettings(_validSettings.ConnectionStringBuilder)
    //     {
    //         FilterTable = table => table.Name != "IgnoredTable"
    //     };
    //     var factory = new FilteringScaffoldingModelFactory(
    //         settings, _reporterMock.Object, new Mock<ICandidateNamingService>().Object,
    //         new Mock<IPluralizer>().Object, new Mock<ICSharpUtilities>().Object,
    //         new Mock<IScaffoldingTypeMapper>().Object, new Mock<IModelRuntimeInitializer>().Object);
    //     var modelBuilder = new ModelBuilder(new Microsoft.EntityFrameworkCore.Metadata.ConventionSet());
    //     var databaseModel = new DatabaseModel();
    //     databaseModel.Tables.Add(new DatabaseTable { Name = "IgnoredTable" });
    //     databaseModel.Tables.Add(new DatabaseTable { Name = "ValidTable" });
    //
    //     // Act
    //     factory.VisitDatabaseModel(modelBuilder, databaseModel);
    //
    //     // Assert
    //     Assert.Single(databaseModel.Tables);
    //     Assert.Equal("ValidTable", databaseModel.Tables[0].Name);
    // }
    
    [Fact]
    public void RenamingCandidateNamingService_RenamesEntity_WhenRenameEntityIsSet()
    {
        // подготовка
        var settings = new ScaffoldingSettings(_validSettings.ConnectionStringBuilder)
        {
            RenameEntity = (name, _) => name + "Renamed"
        };
        var service = new RenamingCandidateNamingService(settings, _reporterMock.Object);
        var table = new DatabaseTable { Name = "TestTable" };

        // действие
        var result = service.GenerateCandidateIdentifier(table);

        // утвержение
        Assert.Equal("TestTableRenamed", result);
    }
    
    [Fact]
    public void ColumnNameComparer_Compare_SortsColumnsByName()
    {
        // подготовка
        var comparer = new ColumnNameComparer();
        var columnA = new DatabaseColumn { Name = "A" };
        var columnB = new DatabaseColumn { Name = "B" };

        // действие
        var result = comparer.Compare(columnA, columnB);

        // утвержение
        Assert.True(result < 0); // "A" should come before "B"
    }
    
    [Fact]
    public void WorkaroundCSharpUtilities_HandlesIndexOutOfRangeException()
    {
        // подготовка
        var utilities = new WorkaroundCSharpUtilities();
        var identifier = "TestIdentifier";

        // действие
        var result = utilities.GenerateCSharpIdentifier(identifier, null, null, null);

        // утвержение
        Assert.Equal(identifier, result);
    }
    
    [Fact]
    public void ServiceCollectionExtensions_Replace_ReplacesService()
    {
        // подготовка
        var services = new ServiceCollection();
        services.AddSingleton<ICSharpUtilities, CSharpUtilities>();

        // действие
        services.Replace<ICSharpUtilities, WorkaroundCSharpUtilities>();
        var provider = services.BuildServiceProvider();
        var utilities = provider.GetService<ICSharpUtilities>();

        // утвержение
        Assert.IsType<WorkaroundCSharpUtilities>(utilities);
    }
}