using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace Helpers.Contracts;

public class IJsonExportHelper
{
    Task<(JArray, JSchema)> GenerateJsonAndSchema(IEnumerable<dynamic> data,
        GetEncodedDeptIdsViewModel encodedDeptIdsViewModel, string? tableName);
}