using Replicator.Rules.ViewModels;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Mappers.ObjectTree;

public class AppObjectDefAttributeItemMapper(IDeterministicGuidGenerator guidGenerator): IViewModelToTreeMapper<AppObjectDefItemAttributeViewModel>
{
    public ObjectTreeViewModel MapToTree(ObjectTreeDto obj, AppObjectDefItemAttributeViewModel appObject)
    {
        if (appObject.AppObjectDefItemAttributes == null || !appObject.AppObjectDefItemAttributes.Any())
        {
            return new ObjectTreeViewModel { Objects = Enumerable.Empty<ObjectTreeDto>().ToList() };
        }
        
        var objectTreeDtoList = appObject.AppObjectDefItemAttributes
            .Select(app => new ObjectTreeDto
            {
                Key = guidGenerator.Create(obj.ObjectTreeId, app.AppObjDefItemAttrId),
                ObjectTreeId = obj.ObjectTreeId,
                ObjectId = app.AppObjDefItemAttrId,
                ParentId = obj.ParentId,
                Title = app.Value,
                RefObject = obj.RefObject,
                RefObjectType = obj.RefObjectType
            })
            .ToList();
        
        return new ObjectTreeViewModel { Objects = objectTreeDtoList };
    }
}