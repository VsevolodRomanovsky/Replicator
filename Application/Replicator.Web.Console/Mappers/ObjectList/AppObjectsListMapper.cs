using Domain.Enums.ObjectTree;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectList;
using Replicator.Web.Console.ViewModels.ObjectList;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Mappers.ObjectList;

public class AppObjectsListMapper(IDeterministicGuidGenerator guidGenerator) : IViewModelToListMapper<AppObjectListViewModel>
{
    public ObjectListViewModel MapToList(RefObjectCodes refObject, Guid objectTreeId, AppObjectListViewModel viewModel)
    {
        if (viewModel.AppObjects == null || !viewModel.AppObjects.Any())
        {
            return new ObjectListViewModel();
        }

        return new ObjectListViewModel
        {
            RefObject = refObject,
            Columns = new List<ColumnMetadataDto>
            {
                new() { Field = "name", Title = "Name" },
                new() { Field = "description", Title = "Description" }
            },

            Rows = viewModel.AppObjects.Select(app => new ObjectListRowDto
            {
                Key = guidGenerator.Create(objectTreeId, app.ObjectId),
                ObjectTreeId = objectTreeId,
                ObjectId = app.ObjectId,
                Values = new Dictionary<string, object?>
                {
                    ["name"] = app.Name,
                    ["description"] = app.Description
                }
            }).ToList()
        };
    }
}