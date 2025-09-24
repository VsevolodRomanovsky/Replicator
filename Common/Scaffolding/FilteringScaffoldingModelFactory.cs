using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Design.Internal;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Scaffolding.Internal;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using Scaffolding.Extensions;

namespace Scaffolding;

[SuppressMessage("Avoid uninstantiated internal classes", "CA1812", Justification = "It's instantiated through dependency injection")]
public sealed class FilteringScaffoldingModelFactory : RelationalScaffoldingModelFactory
{
    private readonly IOperationReporter _reporter;
    private readonly ScaffoldingSettings _settings;

    public FilteringScaffoldingModelFactory(
        ScaffoldingSettings settings, 
        IOperationReporter reporter, 
        ICandidateNamingService candidateNamingService, 
        IPluralizer pluralizer, 
        ICSharpUtilities cSharpUtilities, 
        IScaffoldingTypeMapper scaffoldingTypeMapper, 
        IModelRuntimeInitializer modelRuntimeInitializer)
        : base(reporter, candidateNamingService, pluralizer, cSharpUtilities, scaffoldingTypeMapper, modelRuntimeInitializer)
    {
        _settings = settings;
        _reporter = reporter;
    }

    protected override ModelBuilder VisitDatabaseModel(ModelBuilder modelBuilder, DatabaseModel databaseModel)
    {
        for (var i = databaseModel.Tables.Count - 1; i >= 0; i--)
        {
            var table = databaseModel.Tables[i];
            if (_settings.FilterTable(table)) continue;
            databaseModel.Tables.Remove(table);
            _reporter.WriteInformation($"Ignoring table {table.Schema}.{table.Name}");
        }

        if (_settings.SortColumnsComparer == null) return base.VisitDatabaseModel(modelBuilder, databaseModel);
        {
            foreach (var table in databaseModel.Tables)
            {
                _reporter.WriteVerbose($"Sorting columns for table {table.Schema}.{table.Name}");
                table.Columns.Sort(_settings.SortColumnsComparer);
            }
        }

        return base.VisitDatabaseModel(modelBuilder, databaseModel);
    }

    protected override EntityTypeBuilder? VisitTable(ModelBuilder modelBuilder, DatabaseTable table)
    {
        for (var i = table.Columns.Count - 1; i >= 0; i--)
        {
            var column = table.Columns[i];
            if (_settings.FilterColumn(column)) continue;
            table.Columns.Remove(column);
            _reporter.WriteInformation($"Ignoring column {column.Table.Name}.{column.Name}");
        }
        return base.VisitTable(modelBuilder, table);
    }
}