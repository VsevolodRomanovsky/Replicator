using AutoMapper;
using Mappings;

namespace Replicator.Dtos.LastExportRunDate;

public class LastExportRunDateDto : IMapWith<Domain.Entities.Replicator.LastExportRunDate>
{
    public Guid Appobjdefid { get; set; }

    public Guid Sourcesite { get; set; }

    public Guid Destinationsite { get; set; }

    public decimal Dftype { get; set; }

    public DateTime Rundate { get; set; }

    public decimal Rundateoffset { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<Domain.Entities.Replicator.LastExportRunDate, LastExportRunDateDto>();
}