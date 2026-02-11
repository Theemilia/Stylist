using Common.Enums;
using DAL.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(DbContext context) : base(context)
        {
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await base.GetByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await base.GetAllAsync();
        }

        public async Task CreateUserAsync(User user)
        {
            await base.CreateAsync(user);
        }

        public async Task UpdateUserAsync(User user)
        {
            await base.UpdateAsync(user);
        }

        public async Task DeleteUserAsync(int id)
        {
            await base.DeleteAsync(id);
        }

        public async Task<IEnumerable<User>> SearchUsersAsync(string searchString, Role? role)
        {
            IEnumerable<User> r = _entities;

            if (role != null)
            {
                r = r.Where(u => u.Role == role);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                r = r.Where(u => u.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                           u.Login.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                           u.SecondName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                           u.ThirdName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            return r.ToList();
        }

        public async Task<User> GetByLoginAsync(string login)
        {
            return await _entities
                .Where(u => u.Login.Equals(login))
                .FirstOrDefaultAsync();
        }
    }
}
