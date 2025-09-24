namespace Replicator.Web.Console.DTOs.ObjectDetail
{
    public class ObjectDetailDto
    {
        public int RefObject { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string Value { get; set; }
        public int Order { get; set; }
        public bool Editable { get; set; }
        public string FieldType { get; set; }
        public string? DropdownUrl { get; set; }
    }
}
