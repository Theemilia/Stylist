using Common.Entities;
using DAL.Repositories;

namespace DAL.Interface
{
    public interface ILookRepository
    {
        Task CreateLookAsync(Look Look);
        Task DeleteLookAsync(int id);
        Task<IEnumerable<Look>> GetAllByFilterAsync(LookFilterModel filterModel);
        Task<Look> GetByIdAsync(int id);
        Task UpdateLookAsync(Look Look);
    }
}