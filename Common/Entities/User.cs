using Common.Entities;

namespace Common.Enums
{
    public class User
    {
        /// <summary>
        /// Id Записи
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Фамилия
        /// </summary>
        public required string SecondName { get; set; }

        /// <summary>
        /// Отчество
        /// </summary>
        public string? ThirdName { get; set; }

        /// <summary>
        /// Логин
        /// </summary>
        public required string Login { get; set; }

        /// <summary>
        /// Дата рождения
        /// </summary>
        public DateTime DateOfBirthday { get; set; }

        /// <summary>
        /// Пароль
        /// </summary>
        public required string Password { get; set; }

        /// <summary>
        /// Роль
        /// </summary>
        public Role Role { get; set; }

        /// <summary>
        /// Список одежды, которую загрузил этот юзер
        /// </summary>
        public IEnumerable<Cloth> Clothes { get; set; }

        /// <summary>
        /// Список образов
        /// </summary>
        public IEnumerable<Look> Looks { get; set; }

        /// <summary>
        /// Список заявок (если стилист)
        /// </summary>
        public IEnumerable<ApplicationRequest> ApplicationRequestsStylist { get; set; }

        /// <summary>
        /// Список заявок (если клиент)
        /// </summary>
        public IEnumerable<ApplicationRequest> ApplicationRequestsClients { get; set; }
    }
}
