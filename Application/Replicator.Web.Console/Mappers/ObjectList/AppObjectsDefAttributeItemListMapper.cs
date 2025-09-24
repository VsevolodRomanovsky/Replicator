using Domain.Enums.ObjectTree;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectList;
using Replicator.Web.Console.ViewModels.ObjectList;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Mappers.ObjectList;

public class AppObjectsDefAttributeItemListMapper(IDeterministicGuidGenerator guidGenerator) : IViewModelToListMapper<AppObjectDefItemAttributesListViewModel>
{
    public ObjectListViewModel MapToList(RefObjectCodes refObject, Guid objectTreeId, 
        AppObjectDefItemAttributesListViewModel viewModel)
    {
        if (viewModel.AppObjectDefItemAttributes == null || !viewModel.AppObjectDefItemAttributes.Any())
        {
            return new ObjectListViewModel();
        }

        return new ObjectListViewModel
        {
            RefObject = refObject,
            Columns = new List<ColumnMetadataDto>
            {
                new() { Field = "name", Title = "Column" },
                new() { Field = "description", Title = "Field Action" }
            },

            Rows = viewModel.AppObjectDefItemAttributes.Select(app => new ObjectListRowDto
            {
                Key = guidGenerator.Create(objectTreeId, app.AppObjDefItemId),
                ObjectTreeId = objectTreeId,
                ObjectId = app.AppObjDefItemId,
                Values = new Dictionary<string, object?>
                {
                    ["name"] = app.Column,
                    ["description"] = app.FieldAction
                }
            }).ToList()
        };
    }
}