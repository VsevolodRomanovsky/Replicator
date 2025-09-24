using Domain.Enums.ObjectDetail;

namespace Replicator.Web.Console.Mappers.ObjectDetail
{
    /// <summary>
    /// Атрибут для декорирования свойств ViewModel, чтобы описать,
    /// как они должны быть представлены в ObjectDetailDto.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class DetailFieldAttribute : Attribute
    {
        /// <summary>
        /// Заголовок поля для отображения в UI (например, "GUID", "Company Name").
        /// </summary>
        public string Label { get; }

        /// <summary>
        /// Группа, к которой принадлежит это поле.
        /// </summary>
        public GroupCode Group { get; set; } = GroupCode.Common;

        /// <summary>
        /// Порядок сортировки поля внутри его группы.
        /// </summary>
        public int Order { get; set; } = 99;

        /// <summary>
        /// Указывает, можно ли редактировать это поле в UI.
        /// </summary>
        public bool Editable { get; set; } = true;

        /// <summary>
        /// Тип поля
        /// </summary>
        public FieldType FieldType { get; set; } = FieldType.Text;

        /// <summary>
        /// Название сущности для тип поля list
        /// </summary>
        public string? DropdownUrl { get; set; }

        /// <summary>
        /// (Опционально) Если имя свойства в C# отличается от технического имени
        /// (Name), которое нужно передать в UI, можно указать его здесь.
        /// </summary>
        public string? Name { get; set; }

        public DetailFieldAttribute(string label)
        {
            Label = label;
        }
    }
}
