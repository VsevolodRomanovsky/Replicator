namespace Replicator.Web.Console.DTOs.AppObjectDefItemAttributes
{
    public class AppObjectDefItemAttributesListDto
    {
        public Guid AppObjDefItemId { get; init; }
        public required string Column { get; init; }
        public string? FieldAction { get; init; }
    }
}
