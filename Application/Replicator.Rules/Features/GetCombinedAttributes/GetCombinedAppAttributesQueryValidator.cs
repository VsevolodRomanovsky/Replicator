using FluentValidation;

namespace Replicator.Rules.Features.GetCombinedAttributes;

public class GetCombinedAppAttributesQueryValidator:  AbstractValidator<GetCombinedAppAttributesQuery>
{
    public GetCombinedAppAttributesQueryValidator()
    {
        RuleFor(x => x.DefType).NotEmpty().NotNull().WithMessage("DefType должен быть определен");
    }
}