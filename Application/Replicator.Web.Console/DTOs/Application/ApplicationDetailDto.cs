using AutoMapper;
using Domain.Enums.ObjectDetail;
using Domain.Enums.ObjectTree;
using Mappings;
using Replicator.Web.Console.Mappers.ObjectDetail;

namespace Replicator.Web.Console.DTOs.Application
{
    [DetailObject(RefObjectCodes.Application, IdPropertyName = nameof(ApplicationId))]
    public class ApplicationDetailDto : IMapWith<Domain.Entities.Replicator.Application>
    {
        public Guid ApplicationId { get; set; }

        [DetailField("GUID", Group = GroupCode.Common, Order = 1, Editable = true, Name = "guid", FieldType = FieldType.Text) ]
        public string Guid { get; set; } = null!;

        [DetailField("Name", Group = GroupCode.Common, Order = 2, Editable = true, Name = "name", FieldType = FieldType.Text)]
        public string? Name { get; set; }

        [DetailField("Company", Group = GroupCode.Common, Order = 3, Editable = true, Name = "company", FieldType = FieldType.Text)]
        public string? Company { get; set; }

        [DetailField("Description", Group = GroupCode.Common, Order = 4, Editable = true, Name = "description", FieldType = FieldType.Text)]
        public string? Description { get; set; }

        [DetailField("Status", Group = GroupCode.Status, Order = 0, Editable = true, Name = "status", FieldType = FieldType.List,
            DropdownUrl = "Status")]
        public decimal Status { get; set; }
        public void Mapping(Profile profile) => profile.CreateMap<Domain.Entities.Replicator.Application, ApplicationDetailDto>();
    }
}
