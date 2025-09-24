using CommandLine;

namespace Replicator.CommandLine;

public class Options
{
    [Option('i', "import", HelpText = "Perform import operation.")]
    public bool Import { get; set; }

    [Option('e', "export", HelpText = "Perform export operation.")]
    public bool Export { get; set; }
    
    [Option('m', "migrate database", HelpText = "Perform apply migration.")]
    public bool MigrateDatabase { get; set; }
    
    public Options()
    {
    }
    public Options(bool import, bool export, bool migrateDatabase)
    {
        Import = import;
        Export = export;
        MigrateDatabase = migrateDatabase;
    }
}