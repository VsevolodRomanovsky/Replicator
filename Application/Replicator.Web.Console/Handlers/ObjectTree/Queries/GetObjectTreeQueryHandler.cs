using AutoMapper;
using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Handlers.ObjectTree.Query;

public class GetObjectTreeQueryHandler(
    IMapper mapper,
    IObjectTreeRepository repository) : IRequestHandler<GetObjectTreeQuery, ObjectTreeViewModel>
{
    public async Task<ObjectTreeViewModel> Handle(GetObjectTreeQuery request, CancellationToken cancellationToken)
    {
        var entities = await repository.GetObjectsAsync(request.ObjectTreeId, cancellationToken);
        
        var resultDtos = mapper.Map<IEnumerable<ObjectTreeDto>>(entities);

        return new ObjectTreeViewModel { Objects = resultDtos };
    }
}