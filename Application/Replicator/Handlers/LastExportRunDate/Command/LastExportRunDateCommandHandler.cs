using System.Diagnostics;
using AutoMapper;
using MediatR;
using Domain.Entities.Replicator;
using Replicator.Contracts.Repositories.Replicator;

namespace Replicator.Handlers.LastExportRunDate.Command;

public class LastExportRunDateCommandHandler(IMapper mapper, ILastExportRunDateRepository lastExportRunDateRepository)
    : IRequestHandler<LastExportRunDateCommand>
{
    public async Task Handle(LastExportRunDateCommand request, CancellationToken cancellationToken)
    {
        Domain.Entities.Replicator.LastExportRunDate? existingEntity = null;
        if (request.LastExportRunDateId != Guid.Empty)
        {
            existingEntity = await lastExportRunDateRepository.GetByIdAsync(request.AppObjDefId, request.DestinationSite, cancellationToken);
        }
        
        if (existingEntity != null)
        {
            try
            {
                mapper.Map(request, existingEntity);
                await lastExportRunDateRepository.UpdateAsync(existingEntity, cancellationToken);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
            }
        }
        else
        {
            var newEntity = mapper.Map<Domain.Entities.Replicator.LastExportRunDate>(request);
            await lastExportRunDateRepository.AddAsync(newEntity, cancellationToken);
        }
    }
}