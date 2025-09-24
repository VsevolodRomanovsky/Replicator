using AutoMapper;
using MediatR;
using Replicator.Contracts.Repositories.Def;
using Replicator.Dtos.UserFunctions;
using Replicator.ViewModels.UserFunction;

namespace Replicator.Handlers.UserFunctions.Queries.EncodeDeptId;

public class GetEncodedDeptIdsQueryHandler(IMapper mapper, IEncodeDeptIdRepository encodeDeptIdRepository)
    : IRequestHandler<GetEncodedDeptIdsQuery, EncodedDeptIdsViewModel>
{
    public async Task<EncodedDeptIdsViewModel> Handle(GetEncodedDeptIdsQuery request, CancellationToken cancellationToken)
    {
        var result = await encodeDeptIdRepository.EncodeDeptIdsAsync(request.TableName, request.ColumnName, cancellationToken);
        var dtos = mapper.Map<IEnumerable<EncodedDeptIdDto>>(result);
        
        return new EncodedDeptIdsViewModel { EncodedDeptIds = dtos };
    }
}