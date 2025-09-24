using Domain.Enums.ObjectTree;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectList;
using Replicator.Web.Console.ViewModels.ObjectList;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Mappers.ObjectList;

public class AppObjectsDefListMapper(IDeterministicGuidGenerator guidGenerator) : IViewModelToListMapper<AppObjectsDefListViewModel>
{
    public ObjectListViewModel MapToList(RefObjectCodes refObject, Guid objectTreeId, 
        AppObjectsDefListViewModel viewModel)
    {
        if (viewModel.AppObjectsDef == null || !viewModel.AppObjectsDef.Any())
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

            Rows = viewModel.AppObjectsDef.Select(app => new ObjectListRowDto
            {
                Key = guidGenerator.Create(objectTreeId, app.AppObjDefId),
                ObjectTreeId = objectTreeId,
                ObjectId = app.AppObjDefId,
                Values = new Dictionary<string, object?>
                {
                    ["name"] = app.Guid,
                    ["description"] = app.Description
                }
            }).ToList()
        };
    }
}