using Common.Enums;

namespace DAL.Interface
{
    public interface IUserRepository
    {
        Task CreateUserAsync(User user);
        Task DeleteUserAsync(int id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByIdAsync(int id);
        Task<User> GetByLoginAsync(string login);
        Task<IEnumerable<User>> SearchUsersAsync(string searchString, Role? role);
        Task UpdateUserAsync(User user);
    }
}