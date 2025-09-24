using Domain.Enums.ObjectTree;
using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;

namespace Replicator.Web.Console.Handlers.ObjectList.Command.DeleteObject
{
    public class DeleteObjectCommandHandler(IApplicationRepository applicationRepository,
        IAppObjectWebRepository appObjectRepository, IAppObjectDefsWebRepository appObjectDefsRepository,
        IAppObjectDefItemRepository appObjectDefItemRepository) :
        IRequestHandler<DeleteObjectCommand>
    {
        public async Task Handle(DeleteObjectCommand request, CancellationToken cancellationToken)
        {
            var refCode = (RefObjectCodes?)request.RefObject;

            switch (refCode)
            {
                case RefObjectCodes.Application:
                    {
                        await applicationRepository.DeleteApplicationAsync(request.ObjectId, cancellationToken);
                        break;
                    }
                case RefObjectCodes.GeneralRule:
                    {
                        await appObjectRepository.DeleteAppObjectAsync(request.ObjectId, cancellationToken);
                        break;
                    }
                case RefObjectCodes.SourceRule:
                    {
                        await appObjectDefsRepository.DeleteAppObjectDefAsync(request.ObjectId, cancellationToken);
                        break;
                    }
                case RefObjectCodes.SourceRuleField:
                    {
                        await appObjectDefItemRepository.DeleteAppObjectDefItemsAsync(request.ObjectId, cancellationToken);
                        break;
                    }
            }
        }
    }
}
