using Common.Entities;
using DAL.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class LookRepository : BaseRepository<Look>, ILookRepository
    {
        public LookRepository(DbContext context) : base(context)
        {
        }

        public async Task CreateLookAsync(Look Look)
        {
            await base.CreateAsync(Look);
        }

        public async Task UpdateLookAsync(Look Look)
        {
            await base.UpdateAsync(Look);
        }

        public async Task DeleteLookAsync(int id)
        {
            await base.DeleteAsync(id);
        }

        public async Task<Look> GetByIdAsync(int id)
        {
            return await _entities.Include(i => i.LookToCloth).ThenInclude(i => i.Cloth).FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Look>> GetAllByFilterAsync(LookFilterModel filterModel)
        {
            IEnumerable<Look> query = await _entities.Include(c => c.LookToCloth).ThenInclude(i => i.Cloth).ToListAsync();

            if (!string.IsNullOrEmpty(filterModel.Title))
            {
                query = query.Where(c => c.Title.Contains(filterModel.Title, StringComparison.OrdinalIgnoreCase));
            }

            if (filterModel.CreatorId != null)
            {
                query = query.Where(c => c.CreatorId == filterModel.CreatorId);
            }

            return query.ToList();
        }
    }
}

