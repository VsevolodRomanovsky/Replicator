namespace Domain.Schema;

public class TableInformation
{
    public required string ColumnName { get; set; }
    public required string DataType { get; set; }
    public required string UdtName { get; set; }
    public string? IsNullable { get; set; }
    public int CharacterMaximumLength { get; set; }
    public int CharacterOctetLength { get; set; }
}