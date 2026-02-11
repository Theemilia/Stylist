using Common.Enums;

namespace BL.Interface
{
    public interface IUserService
    {
        Task<bool> DeleteUser(int id);
        Task<IEnumerable<User>> GetAllUsers();
        Task<User> GetUserById(int id);
        Task<User> Login(string username, string password);
        Task<bool> Registration(User user);
        Task<IEnumerable<User>> SearchUsersAsync(string searchString, Role? role);
        Task<bool> UpdateUser(User user);
    }
}