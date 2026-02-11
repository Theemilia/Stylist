using Common.Entities;
using Common.Filters;
using DAL.Interface;
using System.ComponentModel.DataAnnotations;

namespace BL
{
    public class LookToClothService : ILookToClothService
    {
        private readonly ILookToClothRepository _lookToClothRepository;

        public LookToClothService(ILookToClothRepository lookToClothRepository)
        {
            _lookToClothRepository = lookToClothRepository;
        }

        public async Task<bool> AddLookToCloth(LookToCloth lookToCloth)
        {
            ValidateLookToApplication(lookToCloth);
            await _lookToClothRepository.CreateLookToClothAsync(lookToCloth);
            return true;
        }

        public async Task<bool> DeleteLookToCloth(int id)
        {
            await _lookToClothRepository.DeleteLookToClothAsync(id);
            return true;
        }

        public async Task<bool> UpdateLookToCloth(LookToCloth lookToCloth)
        {
            ValidateLookToApplication(lookToCloth);
            await _lookToClothRepository.UpdateLookToClothAsync(lookToCloth);
            return true;
        }

        public async Task<LookToCloth> GetLookToClothById(int id)
        {
            return await _lookToClothRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<LookToCloth>> GetLookToClothByLookId(LookToClothFilterModel lookToClothFilterModel)
        {
            return await _lookToClothRepository.GetAllByFilterAsync(lookToClothFilterModel);
        }

        private void ValidateLookToApplication(LookToCloth lookToCloth)
        {
            if (lookToCloth == null)
            {
                throw new ValidationException("Не были переданы данные для связи одежды и образа");
            }

            if (lookToCloth.LookId <= 0 || lookToCloth.ClothId <= 0)
            {
                throw new ValidationException("Не были переданы идентификаторы одежды и/или образа");
            }
        }
    }
}
