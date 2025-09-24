using MediatR;
using Replicator.Rules.ViewModels;

namespace Replicator.Rules.Features.AppObjectDefItemAttribute;

public class GetAppObjectDefItemAttributeQuery: IRequest<AppObjectDefItemAttributeViewModel>
{
    public Guid AppObjDefItemAttrId { get; set; }
}