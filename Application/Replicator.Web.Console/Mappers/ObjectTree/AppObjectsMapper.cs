using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.Objects;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Mappers.ObjectTree;

public class AppObjectsMapper(IDeterministicGuidGenerator guidGenerator): IViewModelToTreeMapper<AppObjectsViewModel>
{
    public ObjectTreeViewModel MapToTree(ObjectTreeDto obj, AppObjectsViewModel appObject)
    {
        if (appObject.AppObjects == null || !appObject.AppObjects.Any())
        {
            return new ObjectTreeViewModel { Objects = Enumerable.Empty<ObjectTreeDto>().ToList() };
        }
        
        var objectTreeDtoList = appObject.AppObjects
            .Select(app => new ObjectTreeDto
            {
                Key = guidGenerator.Create(obj.ObjectTreeId, app.ObjectId),
                ObjectTreeId = obj.ObjectTreeId,
                ObjectId = app.ObjectId,
                ParentId = obj.ParentId,
                Title = app.Name,
                RefObject = obj.RefObject,
                RefObjectType = obj.RefObjectType
            })
            .ToList();

        return new ObjectTreeViewModel { Objects = objectTreeDtoList };
    }
}