using Common.Entities;
using Common.Filters;
using DAL.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class LookToApplicationRepository : BaseRepository<LookToApplication>, ILookToApplicationRepository
    {
        public LookToApplicationRepository(DbContext context) : base(context)
        {
        }

        public async Task<LookToApplication> GetByIdAsync(int id)
        {
            return await base.GetByIdAsync(id);
        }

        public async Task<IEnumerable<LookToApplication>> GetLookToApplicationsAsync(LookToApplicationFilterModel filterModel)
        {
            var query = await base.GetAllAsync();

            if (filterModel.LookId != null)
            {
                query = query.Where(lta => lta.LookId == filterModel.LookId);
            }

            if (filterModel.ApplicationId != null)
            {
                query = query.Where(lta => lta.ApplicationId == filterModel.ApplicationId);
            }

            return query.ToList();
        }

        public async Task CreateLookToApplicationAsync(LookToApplication lookToApplication)
        {
            await base.CreateAsync(lookToApplication);
        }

        public async Task UpdateLookToApplicationAsync(LookToApplication lookToApplication)
        {
            await base.UpdateAsync(lookToApplication);
        }

        public async Task DeleteLookToApplicationAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
