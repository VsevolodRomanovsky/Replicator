using MediatR;
using Replicator.Contracts.Repositories.Def;
using Replicator.Dtos.UserFunctions;
using Replicator.ViewModels.UserFunction;

namespace Replicator.Handlers.UserFunctions.Queries.DecodeDeptId;

public class GeyDecodedDeptIdsQueryHandler(IDecodeDeptIdRepository decodeDeptIdRepository)
    : IRequestHandler<GeyDecodedDeptIdsQuery, DecodedDeptViewModel>
{
    public async Task<DecodedDeptViewModel> Handle(GeyDecodedDeptIdsQuery request, CancellationToken cancellationToken)
    {
        var result = await decodeDeptIdRepository.DecodeDeptIdsAsync(request.EncodedDeptIds, request.TableName, cancellationToken);
        
        var dtos = result.Zip(request.EncodedDeptIds, (decoded, encoded) => new DecodedDeptIdDto 
        { 
            DepartmentId = decoded.DepartmentId ?? -1,
            EncodedDepartmentId = encoded 
        });
        
        return new DecodedDeptViewModel { DecodedDeptIds = dtos };
    }
}