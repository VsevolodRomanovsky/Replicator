using Domain.Enums.ObjectTree;
using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;

namespace Replicator.Web.Console.Handlers.ObjectList.Command
{
    public class CreateObjectCommandHandler(IApplicationRepository applicationRepository,
        IAppObjectWebRepository appObjectRepository, IAppObjectDefsWebRepository appObjectDefsRepository,
        IAppObjectDefItemRepository appObjectDefItemRepository) : 
        IRequestHandler<CreateObjectCommand>
    {
        public async Task Handle(CreateObjectCommand request, CancellationToken cancellationToken)
        {
            var refCode = (RefObjectCodes?)request.RefObject;

            switch (refCode)
            {
                case RefObjectCodes.Applications:
                    {
                        var newApp = new Domain.Entities.Replicator.Application
                        {
                            Guid = "_NewApp",
                            Name = "_NewApp"
                        };
                        await applicationRepository.CreateApplicationAsync(newApp, cancellationToken);
                        break;
                    }
                case RefObjectCodes.Rules:
                    {
                        var newAppObject = new Domain.Entities.Replicator.AppObject
                        {
                            ApplicationId = (Guid)request.ObjectId,
                            Guid = "_NewObject",
                            Name = "_NewObject"
                        };
                        await appObjectRepository.CreateAppObjectAsync(newAppObject, cancellationToken);
                        break;
                    }
                case RefObjectCodes.GeneralRule:
                    {
                        var newAppObjectDef = new Domain.Entities.Replicator.AppObjectDef
                        {
                            ObjectId = (Guid)request.ObjectId,
                            Guid = "_NewRule",
                            Name = "_NewRule"
                        };
                        await appObjectDefsRepository.CreateAppObjectDefAsync(newAppObjectDef, cancellationToken);
                        break;
                    }
                case RefObjectCodes.SourceRule:
                    {
                        var newAppObjectDefItem = new Domain.Entities.Replicator.AppObjectDefItem
                        {
                            AppObjDefId = (Guid)request.ObjectId,
                        };
                        await appObjectDefItemRepository.CreateAppObjectDefItemAsync(newAppObjectDefItem, cancellationToken);
                        break;
                    }
            }
        }
    }
}
