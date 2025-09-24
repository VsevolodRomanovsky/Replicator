namespace Replicator.Models;

public class ExportMetadata
{
   
    public Guid DataFileGuid { get; set; }
    public string? AppCode { get; set; }
    public string? AppObjectGuid { get; set; }
    public string? AppObjectDefGuid { get; set; }
    public int defType { get; set; } = 1;
    public DateTime RunDate { get; set; }
    public DateTime Created { get; set; }
    public DateTime Finished { get; set; }
}