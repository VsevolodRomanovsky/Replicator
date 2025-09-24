using Domain.Enums.ObjectTree;

namespace Replicator.Web.Console.Mappers.ObjectDetail
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DetailObjectAttribute : Attribute
    {
        public RefObjectCodes RefObject { get; }
        public string IdPropertyName { get; set; } = "Id";

        public DetailObjectAttribute(RefObjectCodes code) => RefObject = code;
    }
}
