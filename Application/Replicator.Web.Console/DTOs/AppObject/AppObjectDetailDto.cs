using Domain.Enums.ObjectDetail;
using Domain.Enums.ObjectTree;
using Replicator.Web.Console.Mappers.ObjectDetail;

namespace Replicator.Web.Console.DTOs.AppObject
{
    [DetailObject(RefObjectCodes.GeneralRule, IdPropertyName = nameof(ObjectId))]
    public class AppObjectDetailDto
    {
        public Guid ObjectId { get; set; }

        [DetailField("GUID", Group = GroupCode.Common, Order = 1, Editable = true, Name = "guid", FieldType = FieldType.Text)]
        public string Guid { get; set; } = null!;

        [DetailField("Name", Group = GroupCode.Common, Order = 2, Editable = true, Name = "name", FieldType = FieldType.Text)]
        public string Name { get; set; } = null!;

        [DetailField("Description", Group = GroupCode.Common, Order = 3, Editable = true, Name = "description", 
            FieldType = FieldType.Text)]
        public string? Description { get; set; }

        [DetailField("Status", Group = GroupCode.Status, Order = 0, Editable = true, Name = "status", FieldType = FieldType.List,
            DropdownUrl = "Status")]
        public decimal Status { get; set; }

        [DetailField("Objstatus", Group = GroupCode.Common, Order = 4, Editable = true, Name = "objstatus", 
            FieldType = FieldType.List, DropdownUrl = "Objstatus")]
        public decimal Objstatus { get; set; }

        [DetailField("Version", Group = GroupCode.Common, Order = 5, Editable = false, Name = "version", FieldType = FieldType.Text)]
        public string Version { get; set; } = null!;

        [DetailField("Encode Dept", Group = GroupCode.Common, Order = 6, Editable = true, Name = "encodeDept", FieldType = FieldType.Switch)]
        public string? EncodeDept { get; set; }

        [DetailField("Time Filter", Group = GroupCode.Filter, Order = 7, Editable = true, Name = "timeFilter", FieldType = FieldType.Switch)]
        public string? TimeFilter { get; set; }

        [DetailField("Inst Filter", Group = GroupCode.Filter, Order = 8, Editable = true, Name = "instFilter", FieldType = FieldType.Switch)]
        public string? InstFilter { get; set; }
    }
}
