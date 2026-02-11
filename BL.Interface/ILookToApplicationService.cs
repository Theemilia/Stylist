using Common.Entities;
using Common.Filters;

namespace BL.Interface
{
    public interface ILookToApplicationService
    {
        Task<bool> AddLookToApplication(LookToApplication lookToApplication);
        Task<bool> DeleteLookToApplication(int id);
        Task<IEnumerable<LookToApplication>> GetAllByFilterAsync(LookToApplicationFilterModel lookFilterModel);
        Task<LookToApplication> GetLookToApplicationById(int id);
        Task<bool> UpdateLookToApplication(LookToApplication lookToApplication);
    }
}