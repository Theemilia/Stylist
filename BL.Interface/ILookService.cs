using Common.Entities;
using DAL.Repositories;

namespace BL
{
    public interface ILookService
    {
        Task<bool> AddLook(Look look);
        Task<bool> DeleteLook(int id);
        Task<IEnumerable<Look>> GetAllByFilterAsync(LookFilterModel lookFilterModel);
        Task<Look> GetLookById(int id);
        Task<bool> UpdateLook(Look look);
    }
}