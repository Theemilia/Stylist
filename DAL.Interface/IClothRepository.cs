using Common.Entities;
using DAL.Repositories;

namespace DAL.Interface
{
    public interface IClothRepository
    {
        Task CreateClothAsync(Cloth cloth);
        Task DeleteClothAsync(int id);
        Task<IEnumerable<Cloth>> GetAllByFilterAsync(ClothFilterModel filterModel);
        Task<Cloth> GetByIdAsync(int id);
        Task UpdateClothAsync(Cloth cloth);
    }
}