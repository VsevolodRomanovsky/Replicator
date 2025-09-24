using AutoMapper;
using MediatR;
using Replicator.Contracts.Repositories.Replicator;
using Replicator.Dtos.Attributes;
using Replicator.ViewModels.ObjectAttribute;

namespace Replicator.Handlers.PackageMetadataAttributes.Query;

public class GetPackageMetadataAttributesQueryHandler(
    IMapper mapper,
    IPackageMetadataRepository packageMetadataRepository)
    : IRequestHandler<GetPackageMetadataAttributesQuery, PackageMetadataAttributesViewModel>
{
    public async Task<PackageMetadataAttributesViewModel> Handle(GetPackageMetadataAttributesQuery request, CancellationToken cancellationToken)
    {
        var entities = await packageMetadataRepository.GetPackageMetadataAsync(cancellationToken);
        var result = mapper.Map<IEnumerable<PackageMetadataAttributesDto>>(entities);
        return  new PackageMetadataAttributesViewModel { PackageMetadataAttributes = result };
    }
}