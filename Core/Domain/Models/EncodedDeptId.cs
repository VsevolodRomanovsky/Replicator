namespace Domain.Models;

public class EncodedDeptId
{
    public long DepartmentId { get; set; }
    public required string ExportCode { get; set; }
}