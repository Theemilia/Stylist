using Common.Entities;
using Common.Filters;
using DAL.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class LookToClothRepository : BaseRepository<LookToCloth>, ILookToClothRepository
    {
        public LookToClothRepository(DbContext context) : base(context)
        {
        }

        public async Task<LookToCloth> GetByIdAsync(int id)
        {
            return await base.GetByIdAsync(id);
        }

        public async Task<IEnumerable<LookToCloth>> GetAllByFilterAsync(LookToClothFilterModel filterModel)
        {
            var query = await base.GetAllAsync();

            if (filterModel.LookId != null)
            {
                query = query.Where(ltc => ltc.LookId == filterModel.LookId);
            }

            if (filterModel.ClothId != null)
            {
                query = query.Where(ltc => ltc.ClothId == filterModel.ClothId);
            }

            return query.ToList();
        }

        public async Task CreateLookToClothAsync(LookToCloth lookToCloth)
        {
            await base.CreateAsync(lookToCloth);
        }

        public async Task UpdateLookToClothAsync(LookToCloth lookToCloth)
        {
            await base.UpdateAsync(lookToCloth);
        }

        public async Task DeleteLookToClothAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
