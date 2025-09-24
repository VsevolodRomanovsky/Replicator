using MediatR;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Metadata;
using Replicator.Handlers.PackageMetadataAttributes.Query;
using Replicator.ViewModels.ObjectAttribute;

namespace Replicator.Services.Metadata;

public class MetadataService(IMediator mediator, ILogger<MetadataService> logger) : IMetadataService
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    
    // Получение метаданных через Mediator
    public async Task<PackageMetadataAttributesViewModel> GetMetadataAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Чтение данных для формирования файлов");
        return await _mediator.Send(new GetPackageMetadataAttributesQuery(), cancellationToken);
    }
}