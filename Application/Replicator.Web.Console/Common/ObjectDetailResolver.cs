using Domain.Enums.ObjectTree;
using MediatR;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.Common.Base;
using Replicator.Web.Console.Handlers.Application.Queries.GetApplicationDetail;
using Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjectsDetail;
using Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDefDetail;
using Replicator.Web.Console.Handlers.AppObjectDefItemAttributes.Queries.GetAppObjectDefItemAttributesDetail;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Common
{
    public class ObjectDetailResolver(
        IMediator mediator,
        IMapperFactory mapperFactory,
        IViewModelToDetailMapper genericMapper)
        : BaseResolver(mediator, mapperFactory), IObjectDetailResolver
    {
        public async Task<ObjectDetailViewModel?> ResolveAsync(int refObject, Guid objectId,
            CancellationToken cancellationToken)
        {
            var refCode = (RefObjectCodes?)refObject;
            if (refCode == null) return null;

            switch (refCode)
            {
                case RefObjectCodes.Application:
                {
                    var viewModel = await SendQueryAsync(new GetApplicationDetailQuery { ApplicationId = objectId }, cancellationToken);
                    return viewModel?.Application == null ? null : genericMapper.MapToDetail(viewModel.Application);
                }

                case RefObjectCodes.GeneralRule:
                {
                    var viewModel = await SendQueryAsync(new GetAppObjectsDetailQuery { ObjectId = objectId }, cancellationToken);
                    return viewModel?.AppObject == null ? null : genericMapper.MapToDetail(viewModel.AppObject);
                }

                case RefObjectCodes.SourceRule:
                {
                    var viewModel = await SendQueryAsync(new GetAppObjectDefDetailQuery { AppObjDefId = objectId }, cancellationToken);
                    return viewModel?.AppObjectDef == null ? null : genericMapper.MapToDetail(viewModel.AppObjectDef);
                }
                    
                case RefObjectCodes.SourceRuleField:
                {
                    var viewModel = await SendQueryAsync(new GetAppObjectDefItemAttributesDetailQuery { AppObjDefItemId = objectId }, cancellationToken);
                    return viewModel?.AppObjectDefItemAttribute == null ? null : genericMapper.MapToDetail(viewModel.AppObjectDefItemAttribute);
                }

                default:
                    return null;
            }
        }
    }
}
