namespace ReplicatorDatabase.Repositories.Filters;

public class AppObjectDefAttributesQueryFilter
{
    public int DefType { get; set; }
    public string? AppObjectGuid { get; set; }
    public string? AppObjectDefGuid { get; set;}
}