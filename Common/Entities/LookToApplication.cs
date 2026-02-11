namespace Common.Entities
{
    public class LookToApplication
    {
        /// <summary>
        /// Идентификатор записи
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор образа
        /// </summary>
        public int LookId { get; set; }

        /// <summary>
        /// Идентификатор заявки
        /// </summary>
        public int ApplicationId { get; set; }

        /// <summary>
        /// Образ
        /// </summary>
        public required Look Look { get; set; }

        /// <summary>
        /// Заявка
        /// </summary>
        public required ApplicationRequest Application { get; set; }
    }
}
