using Domain.Enums.ObjectTree;
using MediatR;
using Replicator.Rules.Features.AppObjectDefItemAttribute;
using Replicator.Rules.ViewModels;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.Common.Base;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.Handlers.Application.Queries.GetApplications;
using Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjects;
using Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDef;
using Replicator.Web.Console.ViewModels.Application;
using Replicator.Web.Console.ViewModels.Objects;
using Replicator.Web.Console.ViewModels.ObjectTree;
using AppObjectsDefViewModel = Replicator.Web.Console.ViewModels.Objects.AppObjectsDefViewModel;


namespace Replicator.Web.Console.Common;

public class ObjectResolver(IMediator mediator, IMapperFactory mapperFactory) : BaseResolver(mediator, mapperFactory), IObjectResolver
{
    //         case RefObjectCodes.Application :
    //         case RefObjectCodes.Settings:
    //         case RefObjectCodes.Users:
    //         case RefObjectCodes.Logs:
    //         case RefObjectCodes.Sites:
    //         case RefObjectCodes.Applications:
    //         case RefObjectCodes.Rules:
    //         case RefObjectCodes.DatabaseConnections:
    //         case RefObjectCodes.GeneralRule:
    //         case RefObjectCodes.DatabaseConnection:
    //         case RefObjectCodes.SourceRule:
    //         case RefObjectCodes.DestinationRule:
    //         case RefObjectCodes.SourceRuleField:
    //         case RefObjectCodes.DestinationRuleField:

    public async Task<ObjectTreeViewModel?> ResolveAsync(ObjectTreeDto objectTreeDto, CancellationToken cancellationToken)
    {
        var refCode = (RefObjectCodes?)objectTreeDto.RefObject;
        if (refCode == null) return null;

        switch (refCode)
        {
            case RefObjectCodes.Application:
            {
                // 1. Отправляем конкретный запрос
                var viewModel = await SendQueryAsync(new GetApplicationQuery(), cancellationToken);
                if (viewModel == null) return null;
                // 2. Получаем конкретный маппер
                var mapper = mapperFactory.GetTreeMapper<ApplicationViewModel>();
                // 3. Вызываем маппинг
                return mapper.MapToTree(objectTreeDto, viewModel);
            }
                
            case RefObjectCodes.GeneralRule:
            {
                var viewModel = await SendQueryAsync(new GetAppObjectsQuery { ApplicationId = (Guid)objectTreeDto.ObjectId! }, cancellationToken);
                if (viewModel == null) return null;
                var mapper = mapperFactory.GetTreeMapper<AppObjectsViewModel>();
                return mapper.MapToTree(objectTreeDto, viewModel);
            }

            case RefObjectCodes.SourceRule:
            {
                var viewModel = await SendQueryAsync(new GetAppObjectsDefQuery { ObjectId = (Guid)objectTreeDto.ObjectId! }, cancellationToken);
                if (viewModel == null) return null;
                var mapper = mapperFactory.GetTreeMapper<AppObjectsDefViewModel>();
                return mapper.MapToTree(objectTreeDto, viewModel);
            }

            case RefObjectCodes.SourceRuleField:
            {
                var viewModel = await SendQueryAsync(new GetAppObjectDefItemAttributeQuery { AppObjDefItemAttrId = (Guid)objectTreeDto.ObjectId! }, cancellationToken);
                if (viewModel == null) return null;
                var mapper = mapperFactory.GetTreeMapper<AppObjectDefItemAttributeViewModel>();
                return mapper.MapToTree(objectTreeDto, viewModel);
            }
                
            default:
                return null;
        }
    }
}