using AutoMapper;
using MediatR;
using Replicator.Contracts.Repositories.Def;
using Replicator.Dtos.Departments;
using Replicator.ViewModels.Departments;

namespace Replicator.Handlers.UserFunctions.Queries.GetDestDepts;

public class GetDestDeptsQueryHandler(
    IMapper mapper, 
    IDepartmentRepository departmentRepository)
    : IRequestHandler<GetDestDeptsQuery, DestDeptsViewModel>
{
    public async Task<DestDeptsViewModel> Handle(GetDestDeptsQuery request, CancellationToken cancellationToken)
    {
        var result = await departmentRepository.GetDestDeptsAsync(request.TargetSiteList, request.TableName, cancellationToken);
        
        // 2. Маппим результат в DTO
        var dtos = mapper.Map<IEnumerable<DestDeptDto>>(result);
        
        // 3. Возвращаем ViewModel
        return new DestDeptsViewModel { Departments = dtos };
    }
}