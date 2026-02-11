using Common.Entities;
using Common.Filters;

namespace BL
{
    public interface ILookToClothService
    {
        Task<bool> AddLookToCloth(LookToCloth lookToCloth);
        Task<bool> DeleteLookToCloth(int id);
        Task<LookToCloth> GetLookToClothById(int id);
        Task<IEnumerable<LookToCloth>> GetLookToClothByLookId(LookToClothFilterModel lookToClothFilterModel);
        Task<bool> UpdateLookToCloth(LookToCloth lookToCloth);
    }
}