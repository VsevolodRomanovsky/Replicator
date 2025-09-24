using Domain.Enums.ObjectTree;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.DTOs.ObjectList;
using Replicator.Web.Console.ViewModels.Application;
using Replicator.Web.Console.ViewModels.ObjectList;

namespace Replicator.Web.Console.Mappers.ObjectList;

public class ApplicationListMapper(IDeterministicGuidGenerator guidGenerator) : IViewModelToListMapper<ApplicationListViewModel>
{
    public ObjectListViewModel MapToList(RefObjectCodes refObject, Guid objectTreeId, ApplicationListViewModel viewModel)
    {
        if (viewModel.Applications == null || !viewModel.Applications.Any())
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

            Rows = viewModel.Applications.Select(app => new ObjectListRowDto
            {
                Key = guidGenerator.Create(objectTreeId, app.ApplicationId),
                ObjectTreeId = objectTreeId,
                ObjectId = app.ApplicationId,
                Values = new Dictionary<string, object?>
                {
                    ["name"] = app.Name,
                    ["description"] = app.Description
                }
            }).ToList()
        };
    }
}