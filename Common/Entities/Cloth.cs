using Common.Enums;

namespace Common.Entities
{
    /// <summary>
    /// Одежда
    /// </summary>
    public class Cloth
    {
        /// <summary>
        /// Id записи
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Фотографии
        /// </summary>
        public required string Images { get; set; }

        /// <summary>
        /// Категория одежды
        /// </summary>
        public Category Category { get; set; }

        /// <summary>
        /// Для какого поля одежда
        /// </summary>
        public ClothSex ClothSex { get; set; }

        /// <summary>
        /// Id пользователя (кто загрузил)
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Уровень доступа
        /// </summary>
        public AccessLayer AccessLayer { get; set; }

        /// <summary>
        /// Список образов
        /// </summary>
        public IEnumerable<LookToCloth> LookToCloth { get; set; }

        /// <summary>
        /// Пользователя (кто загрузил)
        /// </summary>
        public required User User { get; set; }
    }
}
