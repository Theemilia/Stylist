using Common.Entities;
using Common.Filters;

namespace DAL.Interface
{
    public interface IApplicationRequestRepository
    {
        Task CreateApplicationRequestAsync(ApplicationRequest applicationRequest);
        Task DeleteApplicationRequestAsync(int id);
        Task<IEnumerable<ApplicationRequest>> GetApplicationRequestsAsync(ApplicationRequestFilterModel filterModel);
        Task<ApplicationRequest> GetByIdAsync(int id);
        Task UpdateApplicationRequestAsync(ApplicationRequest applicationRequest);
    }
}