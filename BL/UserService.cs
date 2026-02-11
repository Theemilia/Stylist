using BL.Interface;
using Common.Enums;
using DAL.Interface;
using System.ComponentModel.DataAnnotations;

namespace BL
{
    public class UserService : IUserService
    {
        private IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> Login(string username, string password)
        {
            if (!await CheckExistUser(username))
            {
                throw new ValidationException("Такой пользователь не существует");
            }

            var user = await _userRepository.GetByLoginAsync(username);

            if (user.Password != password)
            {
                throw new ValidationException("Пароли не совпадают");
            }

            return user;
        }

        public async Task<bool> Registration(User user)
        {
            ValidateUser(user);

            if (await CheckExistUser(user.Login))
            {
                throw new ValidationException("Такой пользователь уже существует");
            }

            await _userRepository.CreateUserAsync(user);
            return true;
        }

        public async Task<User> GetUserById(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                throw new ValidationException("Такого пользователя не существует");
            }
            else
            {
                await _userRepository.DeleteUserAsync(id);
                return true;
            }
        }

        public async Task<IEnumerable<User>> SearchUsersAsync(string searchString, Role? role)
        {
            return await _userRepository.SearchUsersAsync(searchString, role);
        }

        public async Task<bool> UpdateUser(User user)
        {
            ValidateUser(user);

            await _userRepository.UpdateUserAsync(user);
            return true;
        }

        private async Task<bool> CheckExistUser(string userName)
        {
            var user = await _userRepository.GetByLoginAsync(userName);

            return user != null;
        }

        private void ValidateUser(User user)
        {
            if (user == null)
            {
                throw new ValidationException("Не были переданы данные пользователя");
            }

            if (string.IsNullOrEmpty(user.Login) || string.IsNullOrEmpty(user.Password))
            {
                throw new ValidationException("Логин и пароль не могут быть пустыми");
            }

            if (string.IsNullOrEmpty(user.Name) || string.IsNullOrEmpty(user.SecondName))
            {
                throw new ValidationException("Имя и Фамилия не могут быть пустыми");
            }

            if (user.DateOfBirthday >= DateTime.Now || user.DateOfBirthday <= DateTime.Parse("01.01.1900"))
            {
                throw new ValidationException("Дата рождения введена некорректно");
            }

            if (user.Password.Length < 6 || !user.Password.Any(char.IsUpper) ||
                !user.Password.Any(char.IsDigit))
            {
                throw new ValidationException("Пароль должен содержать не менее 6 символов, " +
                    "содержать хотя бы одну заглавную букву и хотя бы одну цифру");
            }
        }
    }
}
