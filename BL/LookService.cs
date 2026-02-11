using Common.Entities;
using DAL.Interface;
using DAL.Repositories;
using System.ComponentModel.DataAnnotations;

namespace BL
{
    public class LookService : ILookService
    {
        private readonly ILookRepository _lookRepository;
        private readonly ILookToClothRepository _lookToCloth;
        private readonly ILookToApplicationRepository _lookToApplication;

        public LookService(ILookRepository lookRepository, ILookToClothRepository lookToCloth, ILookToApplicationRepository lookToApplication)
        {
            _lookRepository = lookRepository;
            _lookToCloth = lookToCloth;
            _lookToApplication = lookToApplication;
        }

        public async Task<bool> AddLook(Look look)
        {
            ValidateLook(look);

            await _lookRepository.CreateLookAsync(look);
            return true;
        }

        public async Task<bool> DeleteLook(int id)
        {

            var res = await _lookToCloth.GetAllByFilterAsync(new Common.Filters.LookToClothFilterModel
            {
                LookId = id
            });
            foreach (var item in res)
            {
                await _lookToCloth.DeleteLookToClothAsync(item.Id);
            }

            var res2 = await _lookToApplication.GetLookToApplicationsAsync(new Common.Filters.LookToApplicationFilterModel
            {
                LookId = id
            });
            foreach (var item in res2)
            {
                await _lookToApplication.DeleteLookToApplicationAsync(item.Id);
            }

            await _lookRepository.DeleteLookAsync(id);
            return true;
        }

        public async Task<bool> UpdateLook(Look look)
        {
            ValidateLook(look);
            await _lookRepository.UpdateLookAsync(look);
            return true;
        }

        public async Task<Look> GetLookById(int id)
        {
            return await _lookRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Look>> GetAllByFilterAsync(LookFilterModel lookFilterModel)
        {
            return await _lookRepository.GetAllByFilterAsync(lookFilterModel);
        }

        private void ValidateLook(Look look)
        {
            if (look == null)
            {
                throw new ValidationException("Не были переданы данные образа");
            }

            if (string.IsNullOrEmpty(look.Title))
            {
                throw new ValidationException("Название образа не может быть пустым");
            }
            else if (look.Title.Length < 5 || look.Title.Length > 50)
            {
                throw new ValidationException("Название образа должно быть от 5 до 50 символов");
            }

            if (string.IsNullOrEmpty(look.Description))
            {
                throw new ValidationException("Описание образа не может быть пустым");
            }
            else if (look.Description.Length < 20 || look.Description.Length > 500)
            {
                throw new ValidationException("Описание образа должно быть от 20 до 500 символов");
            }

            if (look.CreatorId <= 0)
            {
                throw new ValidationException("Не заполнено поле создатель в образе");
            }
        }
    }
}
