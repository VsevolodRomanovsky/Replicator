using AutoMapper;
using Mappings;
using MediatR;

namespace Replicator.Handlers.LastExportRunDate.Command;

public class LastExportRunDateCommand: IRequest, IMapCommandTo<Domain.Entities.Replicator.LastExportRunDate>
{
    public Guid LastExportRunDateId { get; set; }
    public Guid AppObjDefId { get; set; }
    public Guid SourceSite { get; set; }
    public Guid DestinationSite { get; set; }
    public decimal DfType { get; set; }
    public DateTime RunDate { get; set; }
    public decimal RunDateOffSet { get; set; }
    public decimal Status { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<LastExportRunDateCommand, Domain.Entities.Replicator.LastExportRunDate>();
}