using Newtonsoft.Json.Linq;

namespace Extensions;

public static class DataRowExtensions
{
    public static void DecodeDepartmentValue(this JObject jsonData, Dictionary<string, long>? encodedDeptIds)
    {
        if (encodedDeptIds == null || !encodedDeptIds.Any()) return;

        // Find the "Data" array within the JSON structure
        var dataArray = jsonData.SelectToken("Data") as JArray;

        if (dataArray != null)
        {
            foreach (var item in dataArray)
            {
                // Check for "DepartamentId" or "DeptId" properties
                var departamentIdProperty = item.SelectToken("DepartamentId");
                var deptIdProperty = item.SelectToken("DeptId");

                // Process "DepartamentId"
                if (departamentIdProperty != null && departamentIdProperty.Type == JTokenType.String)
                {
                    var exportCode = departamentIdProperty.Value<string>();
                    if (TryGetDepartmentId(exportCode, encodedDeptIds, out var departmentId))
                    {
                        item["DepartamentId"] = departmentId;
                    }
                }

                // Process "DeptId" (similar logic)
                if (deptIdProperty != null && deptIdProperty.Type == JTokenType.String)
                {
                    var exportCode = deptIdProperty.Value<string>();
                    if (TryGetDepartmentId(exportCode, encodedDeptIds, out var departmentId))
                    {
                        item["DeptId"] = departmentId;
                    }
                }
            }
        }
    }
    public static object? EncodeDepartmentId(this object? fieldValue, Dictionary<long, string>? encodedDeptIds, string fieldName)
    {
        if (fieldValue == null || encodedDeptIds == null) return null;
        if (!fieldName.Equals("DepartamentId", StringComparison.OrdinalIgnoreCase) &&
            !fieldName.Equals("DeptId", StringComparison.OrdinalIgnoreCase)) return fieldValue;
        var exportCode = encodedDeptIds.FirstOrDefault(t => t.Key == (long)fieldValue).Value;
        return exportCode ?? null;
    }
    
    
    
    public static Dictionary<string, object> FilterRelationalFields(this Dictionary<string, object> row)
    {
        return row.Where(kvp => kvp.Value == null || !kvp.Value.GetType().IsClass || kvp.Value is string)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
    }
    
    private static bool TryGetDepartmentId(string? exportCode, Dictionary<string, long> encodedDeptIds, out long departmentId)
    {
        departmentId = -1;  // Default value
    
        foreach (var kvp in encodedDeptIds.Where(kvp => kvp.Key == exportCode))
        {
            departmentId = kvp.Value;
            return true;
        }
        return false; 
    }
}