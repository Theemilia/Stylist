using Common.Entities;
using Common.Filters;

namespace DAL.Interface
{
    public interface ILookToApplicationRepository
    {
        Task CreateLookToApplicationAsync(LookToApplication lookToApplication);
        Task DeleteLookToApplicationAsync(int id);
        Task<LookToApplication> GetByIdAsync(int id);
        Task<IEnumerable<LookToApplication>> GetLookToApplicationsAsync(LookToApplicationFilterModel filterModel);
        Task UpdateLookToApplicationAsync(LookToApplication lookToApplication);
    }
}