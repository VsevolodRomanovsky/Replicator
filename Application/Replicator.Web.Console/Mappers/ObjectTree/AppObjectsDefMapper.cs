using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.ObjectTree;
using AppObjectsDefViewModel = Replicator.Web.Console.ViewModels.Objects.AppObjectsDefViewModel;

namespace Replicator.Web.Console.Mappers.ObjectTree;

public class AppObjectsDefMapper(IDeterministicGuidGenerator guidGenerator): IViewModelToTreeMapper<AppObjectsDefViewModel>
{
    public ObjectTreeViewModel MapToTree(ObjectTreeDto obj, AppObjectsDefViewModel appObject)
    {
        if (appObject.AppObjectsDef == null || !appObject.AppObjectsDef.Any())
        {
            return new ObjectTreeViewModel { Objects = Enumerable.Empty<ObjectTreeDto>().ToList() };
        }
        
        var objectTreeDtoList = appObject.AppObjectsDef
            .Select(app => new ObjectTreeDto
            {
                Key = guidGenerator.Create(obj.ObjectTreeId, app.AppObjDefId),
                ObjectTreeId = obj.ObjectTreeId,
                ObjectId = app.AppObjDefId,
                ParentId = obj.ParentId,
                Title = app.Guid,
                RefObject = obj.RefObject,
                RefObjectType = obj.RefObjectType
            })
            .ToList();

        return new ObjectTreeViewModel { Objects = objectTreeDtoList };
    }
}