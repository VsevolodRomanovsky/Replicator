using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.Application;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Mappers.ObjectTree;

public class ApplicationMapper(IDeterministicGuidGenerator guidGenerator): IViewModelToTreeMapper<ApplicationViewModel>
{
    public ObjectTreeViewModel MapToTree(ObjectTreeDto obj, ApplicationViewModel application)
    {
        if (application.Applications == null || !application.Applications.Any())
        {
            return new ObjectTreeViewModel { Objects = Enumerable.Empty<ObjectTreeDto>().ToList() };
        }
        
        var objectTreeDtoList = application.Applications
            .Select(app => new ObjectTreeDto
            {
                Key = guidGenerator.Create( obj.ObjectTreeId, app.ApplicationId),
                ObjectTreeId = obj.ObjectTreeId,
                ObjectId = app.ApplicationId,
                ParentId = obj.ParentId,
                Title = app.Name,
                RefObject = obj.RefObject,
                RefObjectType = obj.RefObjectType
            })
            .ToList();

        return new ObjectTreeViewModel { Objects = objectTreeDtoList };
    }
}