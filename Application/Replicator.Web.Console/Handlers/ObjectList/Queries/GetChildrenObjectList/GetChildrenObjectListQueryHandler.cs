using AutoMapper;
using MediatR;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.ObjectList;
using Replicator.Web.Console.ViewModels.ObjectList;

namespace Replicator.Web.Console.Handlers.ObjectList.Queries.GetChildrenObjectList
{
    public class GetChildrenObjectListQueryHandler(
        IObjectTreeRepository repository, IDeterministicGuidGenerator guidGenerator) : IRequestHandler<GetChildrenObjectListQuery, ObjectListViewModel>
    {
        public async Task<ObjectListViewModel> Handle(GetChildrenObjectListQuery request, CancellationToken cancellationToken)
        {
            var entities = await repository.GetObjectsAsync(request.ObjectTreeId, cancellationToken);

            if (!entities.Any())
                return new ObjectListViewModel();

            return new ObjectListViewModel
            {
                RefObject = entities.First().RefObject ?? default,
                Columns = new List<ColumnMetadataDto>
                {
                    new() { Field = "name", Title = "Name" },
                    new() { Field = "description", Title = "Description" }
                },
                Rows = entities.Select(tree => new ObjectListRowDto
                {
                    Key = guidGenerator.Create(
                        tree.ParentId ?? Guid.Empty, 
                        tree.ObjectTreeId
                    ),
                    ObjectTreeId = tree.ObjectTreeId,
                    ObjectId = request.ObjectId,
                    Values = new Dictionary<string, object?>
                    {
                        ["name"] = tree.Label,
                        ["description"] = tree.AltLabel
                    }
                }).ToList()
            };
        }
    }
}
