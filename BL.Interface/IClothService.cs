using Common.Entities;
using DAL.Repositories;

namespace BL.Interface
{
    public interface IClothService
    {
        Task<bool> AddCloth(Cloth cloth);
        Task<bool> DeleteCloth(int id);
        Task<IEnumerable<Cloth>> GetAllClothes(ClothFilterModel clothFilterModel);
        Task<Cloth> GetClothById(int id);
        Task<bool> UpdateCloth(Cloth cloth);
    }
}