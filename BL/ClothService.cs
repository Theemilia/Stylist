using BL.Interface;
using Common.Entities;
using DAL.Interface;
using DAL.Repositories;
using System.ComponentModel.DataAnnotations;

namespace BL
{
    public class ClothService : IClothService
    {
        private readonly IClothRepository _clothRepository;
        private readonly ILookToClothRepository _lookToClothRepository;

        public ClothService(IClothRepository clothRepository, ILookToClothRepository lookToClothRepository)
        {
            _clothRepository = clothRepository;
            _lookToClothRepository = lookToClothRepository;
        }

        public async Task<IEnumerable<Cloth>> GetAllClothes(ClothFilterModel clothFilterModel)
        {
            return await _clothRepository.GetAllByFilterAsync(clothFilterModel);
        }

        public async Task<Cloth> GetClothById(int id)
        {
            return await _clothRepository.GetByIdAsync(id);
        }

        public async Task<bool> DeleteCloth(int id)
        {
            var res = await _lookToClothRepository.GetAllByFilterAsync(new Common.Filters.LookToClothFilterModel
            {
                ClothId = id
            });

            foreach (var item in res)
            {
                await _lookToClothRepository.DeleteLookToClothAsync(item.Id);
            }

            await _clothRepository.DeleteClothAsync(id);
            return true;
        }

        public async Task<bool> UpdateCloth(Cloth cloth)
        {
            ValidateCloth(cloth);

            await _clothRepository.UpdateClothAsync(cloth);
            return true;
        }

        public async Task<bool> AddCloth(Cloth cloth)
        {
            ValidateCloth(cloth);

            await _clothRepository.CreateClothAsync(cloth);
            return true;
        }

        private void ValidateCloth(Cloth cloth)
        {
            if (cloth == null)
            {
                throw new ValidationException("Не были переданы данные одежды");
            }

            if (string.IsNullOrEmpty(cloth.Title))
            {
                throw new ValidationException("Название одежды не может быть пустым");
            }
            else if (cloth.Title.Length < 5 || cloth.Title.Length > 50)
            {
                throw new ValidationException("Название заявки должно быть от 5 до 50 символов");
            }

            if (string.IsNullOrEmpty(cloth.Images))
            {
                throw new ValidationException("Картинки одежды не могут быть пустыми");
            }

        }
    }
}
