using Domain.Enums.ObjectDetail;
using Domain.Enums.ObjectTree;
using Replicator.Web.Console.Mappers.ObjectDetail;

namespace Replicator.Web.Console.DTOs.AppObjectDefItemAttributes
{
    [DetailObject(RefObjectCodes.SourceRuleField)]
    public class AppObjectDefItemAttributeDetailDto
    {

        [DetailField("Column", Group = GroupCode.Common, Order = 1, Editable = true, Name = "column", FieldType = FieldType.Text)]
        public string? Column { get; set; }

        [DetailField("Action", Group = GroupCode.Common, Order = 2, Editable = true, Name = "action", FieldType = FieldType.List,
            DropdownUrl = "Action")]
        public string? Action { get; set; }

        [DetailField("Value", Group = GroupCode.Common, Order = 3, Editable = true, Name = "value", FieldType = FieldType.Text)]
        public string? Value { get; set; }
    }
}
