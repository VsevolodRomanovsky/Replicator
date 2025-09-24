using Domain.Enums.ObjectTree;
using MediatR;

namespace Replicator.Web.Console.Handlers.ObjectDetail.Command
{
    public class ModifyDetailCommandHandler() : IRequestHandler<ModifyDetailCommand>
    {
        public async Task Handle(ModifyDetailCommand request, CancellationToken cancellationToken)
        {
            var refCode = (RefObjectCodes?)request.RefObject;

            switch (refCode)
            {
                case RefObjectCodes.Application:
                    {
                        break;
                    }
                case RefObjectCodes.GeneralRule:
                    {
                        break;
                    }
                case RefObjectCodes.SourceRule:
                    {
                        break;
                    }
                case RefObjectCodes.SourceRuleField:
                    {
                        break;
                    }
            }
        }
    }
}
