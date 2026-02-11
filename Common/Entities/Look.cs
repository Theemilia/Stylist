using Common.Enums;

namespace Common.Entities
{
    public class Look
    {
        /// <summary>
        /// Идентификатор образа
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор создателя
        /// </summary>
        public int CreatorId { get; set; }

        /// <summary>
        /// Заголовок образа
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Описание образа
        /// </summary>
        public required string Description { get; set; }

        /// <summary>
        /// Дата создания образа
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Пользователь (стилист или клиент из рандома создал образ)
        /// </summary>
        public required User Creator { get; set; }

        /// <summary>
        /// Список одежды
        /// </summary>
        public IEnumerable<LookToCloth> LookToCloth { get; set; }

        /// <summary>
        /// Список заявок
        /// </summary>
        public IEnumerable<LookToApplication> LookToApplication { get; set; }
    }
}
