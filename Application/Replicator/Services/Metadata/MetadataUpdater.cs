using MediatR;
using Replicator.Contracts.Metadata;
using Replicator.Handlers.LastExportRunDate.Command;
using Replicator.ViewModels.ObjectAttribute;

namespace Replicator.Services.Metadata;

// Реализация интерфейса
public class MetadataUpdater(IMediator mediator) : IMetadataUpdater
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    public async Task UpdateLastExportRunDateAsync(PackageMetadataAttributesViewModel metadata, CancellationToken cancellationToken)
    {
        if (metadata.PackageMetadataAttributes != null)
            foreach (var dto in metadata.PackageMetadataAttributes)
            {
                var command = new LastExportRunDateCommand
                {
                    LastExportRunDateId = dto.LastExportRunDateId,
                    AppObjDefId = dto.AppObjDefId,
                    SourceSite = dto.AppSiteID,
                    DestinationSite = dto.DestinationSite,
                    DfType = 1,
                    RunDate = dto.RunDate,
                    RunDateOffSet = 0,
                    Status = 0
                };
                await _mediator.Send(command, cancellationToken);
            }
    }
}