using Common.Enums;

namespace Common.Entities
{
    public class ApplicationRequest
    {
        /// <summary>
        /// Идентификатор заявки
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Заголовок
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Описание
        /// </summary>
        public required string Description { get; set; }

        /// <summary>
        /// Идентификатор клиента, который сделал заявку
        /// </summary>
        public int ClientId { get; set; }

        /// <summary>
        /// Идентификатор стилиста, взявшего заявку
        /// </summary>
        public int? StylistId { get; set; }

        /// <summary>
        /// Статус
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// Дата создания заявки
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Список образов
        /// </summary>
        public IEnumerable<LookToApplication>? LookToApplication { get; set; }

        /// <summary>
        /// Пользователь (стилист)
        /// </summary>
        public User? Stylist { get; set; }

        /// <summary>
        /// Пользователь (клиент)
        /// </summary>
        public required User Client { get; set; }
    }
}
