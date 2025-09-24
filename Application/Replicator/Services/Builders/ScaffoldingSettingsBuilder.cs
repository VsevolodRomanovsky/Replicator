using Npgsql;
using Replicator.Contracts.Builders;
using Replicator.Contracts.Providers;
using Scaffolding;

namespace Replicator.Services.Builders;

public class ScaffoldingSettingsBuilder(ISettingContextProvider settingContextProvider) : IScaffoldingSettingsBuilder
{
    //private readonly ISettingContext _settingContext;
    private readonly ISettingContextProvider _settingContextProvider = settingContextProvider ?? throw new ArgumentNullException(nameof(settingContextProvider));

    public ScaffoldingSettings Build()
    {
        var settingContext = _settingContextProvider.GetSettingContext();
        var db = settingContext.Settings.Database;
        var connectionString = $"Host={db.ConnSource};Port={db.ConnPort};Database={db.ConnDatabase};User Id={db.ConnUserId};Password={db.ConnPassword}";
        var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString);

        return new ScaffoldingSettings(connectionStringBuilder)
        {
            ConnectionStringBuilder = connectionStringBuilder,
            DllName = "AmsDatabase.dll", // Hardcoded or could be moved to settings if dynamic
            AssemblyName = "AmsDatabase",
            ContextName = "AmsContext"
        };
    }
}