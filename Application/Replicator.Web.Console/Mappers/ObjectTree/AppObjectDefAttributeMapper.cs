using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.Objects;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Mappers.ObjectTree;

public class AppObjectDefAttributeMapper(IDeterministicGuidGenerator guidGenerator): IViewModelToTreeMapper<AppObjectDefAttributeViewModel>
{
    public ObjectTreeViewModel MapToTree(ObjectTreeDto obj, AppObjectDefAttributeViewModel appObject)
    {
        if (appObject.AppObjectDefAttributes == null || !appObject.AppObjectDefAttributes.Any())
        {
            return new ObjectTreeViewModel { Objects = Enumerable.Empty<ObjectTreeDto>().ToList() };
        }
        
        var objectTreeDtoList = appObject.AppObjectDefAttributes
            .Select(app => new ObjectTreeDto
            {
                Key = guidGenerator.Create(obj.ObjectTreeId, app.AppObjDefAttrId),
                ObjectTreeId = obj.ObjectTreeId,
                ObjectId = app.AppObjDefAttrId,
                ParentId = obj.ParentId,
                Title = app.Code,
                RefObject = obj.RefObject,
                RefObjectType = obj.RefObjectType
            })
            .ToList();

        return new ObjectTreeViewModel { Objects = objectTreeDtoList };
    }
}