using Common.Entities;
using Common.Filters;
using DAL.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ApplicationRequestRepository : BaseRepository<ApplicationRequest>, IApplicationRequestRepository
    {
        public ApplicationRequestRepository(DbContext context) : base(context)
        {
        }

        public async Task<ApplicationRequest> GetByIdAsync(int id)
        {
            return await base.GetByIdAsync(id);
        }

        public async Task<IEnumerable<ApplicationRequest>> GetApplicationRequestsAsync(ApplicationRequestFilterModel filterModel)
        {
            IEnumerable<ApplicationRequest> query = await base._entities
                .Include(ar => ar.Stylist)
                .Include(ar => ar.Client)
                .Include(ar => ar.LookToApplication)
                    .ThenInclude(ar => ar.Look)
                .ToListAsync();

            if (!string.IsNullOrEmpty(filterModel.Title))
            {
                query = query.Where(ar => ar.Title.Contains(filterModel.Title, StringComparison.OrdinalIgnoreCase));
            }
            if (filterModel.StylistId != null)
            {
                query = query.Where(ar => ar.StylistId == filterModel.StylistId);
            }
            if (filterModel.ClientId != null)
            {
                query = query.Where(ar => ar.ClientId == filterModel.ClientId);
            }
            if (filterModel.Status != null)
            {
                query = query.Where(ar => ar.Status == filterModel.Status);
            }

            return query.ToList();
        }

        public async Task CreateApplicationRequestAsync(ApplicationRequest applicationRequest)
        {
            await base.CreateAsync(applicationRequest);
        }

        public async Task UpdateApplicationRequestAsync(ApplicationRequest applicationRequest)
        {
            await base.UpdateAsync(applicationRequest);
        }

        public async Task DeleteApplicationRequestAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
