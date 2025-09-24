using Domain.Enums.ObjectDetail;
using Domain.Enums.ObjectTree;
using Replicator.Web.Console.Mappers.ObjectDetail;

namespace Replicator.Web.Console.DTOs.AppObjectDef
{
    [DetailObject(RefObjectCodes.SourceRule, IdPropertyName = nameof(AppObjDefId))]
    public class AppObjectDefDetailDto
    {
        public Guid AppObjDefId { get; set; }

        [DetailField("GUID", Group = GroupCode.Common, Order = 1, Editable = true, Name = "guid", FieldType = FieldType.Text)]
        public string Guid { get; set; } = null!;

        [DetailField("Name", Group = GroupCode.Common, Order = 2, Editable = true, Name = "name", FieldType = FieldType.Text)]
        public string? Name { get; set; }

        [DetailField("Status", Group = GroupCode.Status, Order = 0, Editable = true, Name = "status", FieldType = FieldType.List,
            DropdownUrl = "Status")]
        public decimal Status { get; set; }

        [DetailField("Target Rule", Group = GroupCode.Common, Order = 3, Editable = false, Name = "parentappobjdef",
            FieldType = FieldType.Text)]
        public Guid? ParentAppObjDefId { get; set; }

        [DetailField("Rule Type", Group = GroupCode.Common, Order = 4, Editable = true, Name = "deftype", FieldType = FieldType.List,
            DropdownUrl = "deftype")]
        public decimal Deftype { get; set; }

        [DetailField("Selection Field Method", Group = GroupCode.Additional, Order = 5, Editable = true, Name = "SelFieldMethod",
            FieldType = FieldType.List, DropdownUrl = "SelFieldMethod")]
        public string? SelFieldMethod { get; set; }

        [DetailField("Order", Group = GroupCode.Additional, Order = 6, Editable = true, Name = "Order", FieldType = FieldType.Number)]
        public string? Order { get; set; }

        [DetailField("", Group = GroupCode.Common, Order = 7, Editable = true, Name = "TableSourceOrTarget",
            FieldType = FieldType.List, DropdownUrl = "AMSTables")]
        public string? TableSourceOrTarget { get; set; }

        [DetailField("Additional Filter", Group = GroupCode.DataSource, Order = 8, Editable = true, Name = "GenericFilter",
            FieldType = FieldType.Modal)]
        public string? GenericFilter { get; set; }

    }
}
