using Common.Entities;
using Common.Filters;

namespace DAL.Interface
{
    public interface ILookToClothRepository
    {
        Task CreateLookToClothAsync(LookToCloth lookToCloth);
        Task DeleteLookToClothAsync(int id);
        Task<LookToCloth> GetByIdAsync(int id);
        Task<IEnumerable<LookToCloth>> GetAllByFilterAsync(LookToClothFilterModel filterModel);
        Task UpdateLookToClothAsync(LookToCloth lookToCloth);
    }
}