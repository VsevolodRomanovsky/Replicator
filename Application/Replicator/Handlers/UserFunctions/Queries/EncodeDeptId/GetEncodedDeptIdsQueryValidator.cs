using FluentValidation;

namespace Replicator.Handlers.UserFunctions.Queries.EncodeDeptId;

public class GetEncodedDeptIdsQueryValidator : AbstractValidator<GetEncodedDeptIdsQuery>
{
    public GetEncodedDeptIdsQueryValidator()
    {
       // RuleFor(x => x.TableName).NotNull().NotEmpty();
    }
}