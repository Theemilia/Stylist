namespace Common.Entities
{
    public class LookToCloth
    {
        /// <summary>
        /// Id записи
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Id образа
        /// </summary>
        public int LookId { get; set; }

        /// <summary>
        /// Id одежды
        /// </summary>
        public int ClothId { get; set; }

        /// <summary>
        /// Образ
        /// </summary>
        public required Look Look { get; set; }

        /// <summary>
        /// Одежда
        /// </summary>
        public required Cloth Cloth { get; set; }
    }
}
