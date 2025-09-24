using FluentValidation;

namespace Replicator.Handlers.UserFunctions.Queries.GetDestDepts;

public class GetDestDeptsQueryValidator: AbstractValidator<GetDestDeptsQuery>
{
    public GetDestDeptsQueryValidator()
    {
        RuleFor(x => x.TableName)
            .NotEmpty().WithMessage("Имя таблицы не может быть пустым.")
            .Matches("^[A-Za-z0-9_]+$").WithMessage("Имя таблицы содержит неправильные символы");

        RuleFor(x => x.TargetSiteList)
            .NotEmpty().WithMessage("Список сайтов не может быть пустым");
            
        RuleForEach(x => x.TargetSiteList)
            .NotEmpty().WithMessage("Site code в списке не может быть пустым.");
    }
}