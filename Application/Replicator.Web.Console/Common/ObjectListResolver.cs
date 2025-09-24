using Domain.Enums.ObjectTree;
using MediatR;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.Common.Base;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.Handlers.Application.Queries.GetApplicationList;
using Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjectsList;
using Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDefList;
using Replicator.Web.Console.Handlers.AppObjectDefItemAttributes.Queries.GetAppObjectDefItemAttributesList;
using Replicator.Web.Console.ViewModels.Application;
using Replicator.Web.Console.ViewModels.ObjectList;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Common;

public class ObjectListResolver(IMediator mediator, IMapperFactory mapperFactory)
    : BaseResolver(mediator, mapperFactory), IObjectListResolver
{
    public async Task<ObjectListViewModel?> ResolveAsync(ObjectTreeDto objectTreeDto, CancellationToken cancellationToken)
    {
        var refCode = (RefObjectCodes)objectTreeDto.RefObject!;

        switch (refCode)
        {
            case RefObjectCodes.Applications or RefObjectCodes.Application:
            {
                var viewModel = await SendQueryAsync(new GetApplicationListQuery(), cancellationToken);
                if (viewModel == null) return new ObjectListViewModel(); // Возвращаем пустую модель
                var mapper = mapperFactory.GetListMapper<ApplicationListViewModel>();
                return mapper.MapToList(RefObjectCodes.Application, objectTreeDto.ObjectTreeId, viewModel);
            }

            case RefObjectCodes.GeneralRule:
            {
                var query = new GetAppObjectsListQuery { ApplicationId = (Guid)objectTreeDto.ObjectId! };
                var viewModel = await SendQueryAsync(query, cancellationToken);
                if (viewModel == null) return new ObjectListViewModel();
                var mapper = mapperFactory.GetListMapper<AppObjectListViewModel>();
                return mapper.MapToList(RefObjectCodes.GeneralRule, objectTreeDto.ObjectTreeId, viewModel);
            }

            case RefObjectCodes.SourceRule:
            {
                var query = new GetAppObjectsDefListQuery { ObjectId = (Guid)objectTreeDto.ObjectId! };
                var viewModel = await SendQueryAsync(query, cancellationToken);
                if (viewModel == null) return new ObjectListViewModel();
                var mapper = mapperFactory.GetListMapper<AppObjectsDefListViewModel>();
                return mapper.MapToList(RefObjectCodes.SourceRule, objectTreeDto.ObjectTreeId, viewModel);
            }

            case RefObjectCodes.SourceRuleField:
            {
                var query = new GetAppObjectDefItemAttributesListQuery { AppObjDefId = (Guid)objectTreeDto.ObjectId! };
                var viewModel = await SendQueryAsync(query, cancellationToken);
                if (viewModel == null) return new ObjectListViewModel();
                var mapper = mapperFactory.GetListMapper<AppObjectDefItemAttributesListViewModel>();
                return mapper.MapToList(RefObjectCodes.SourceRuleField, objectTreeDto.ObjectTreeId, viewModel);
            }

            default:
                return new ObjectListViewModel();
        }
    }
}