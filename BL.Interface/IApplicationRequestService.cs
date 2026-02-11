using Common.Entities;
using Common.Filters;

namespace BL.Interface
{
    public interface IApplicationRequestService
    {
        Task<bool> AddApplicationRequest(ApplicationRequest applicationRequest);
        Task<bool> DeleteApplicationRequest(int id);
        Task<IEnumerable<ApplicationRequest>> GetAllApplicationRequests(ApplicationRequestFilterModel applicationRequestFilterModel);
        Task<ApplicationRequest> GetApplicationRequestById(int id);
        Task<bool> UpdateApplicationRequest(ApplicationRequest applicationRequest);
    }
}