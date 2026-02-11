using Common.Entities;
using DAL.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ClothRepository : BaseRepository<Cloth>, IClothRepository
    {
        public ClothRepository(DbContext context) : base(context)
        {
        }

        public async Task CreateClothAsync(Cloth cloth)
        {
            await base.CreateAsync(cloth);
        }

        public async Task UpdateClothAsync(Cloth cloth)
        {
            await base.UpdateAsync(cloth);
        }

        public async Task DeleteClothAsync(int id)
        {
            await base.DeleteAsync(id);
        }

        public async Task<Cloth> GetByIdAsync(int id)
        {
            return await base.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Cloth>> GetAllByFilterAsync(ClothFilterModel filterModel)
        {
            var query = await base.GetAllAsync();

            if (!string.IsNullOrEmpty(filterModel.Title))
            {
                query = query.Where(c => c.Title.Contains(filterModel.Title, StringComparison.OrdinalIgnoreCase));
            }

            if (filterModel.Category != null)
            {
                query = query.Where(c => c.Category == filterModel.Category);
            }

            if (filterModel.ClothSex != null)
            {
                query = query.Where(c => c.ClothSex == filterModel.ClothSex);
            }

            return query.ToList();
        }
    }
}
