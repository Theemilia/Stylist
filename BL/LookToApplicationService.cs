using BL.Interface;
using Common.Entities;
using Common.Filters;
using DAL.Interface;
using System.ComponentModel.DataAnnotations;

namespace BL
{
    public class LookToApplicationService : ILookToApplicationService
    {
        private readonly ILookToApplicationRepository _lookRepository;

        public LookToApplicationService(ILookToApplicationRepository lookRepository)
        {
            _lookRepository = lookRepository;
        }

        public async Task<IEnumerable<LookToApplication>> GetAllByFilterAsync(LookToApplicationFilterModel lookFilterModel)
        {
            return await _lookRepository.GetLookToApplicationsAsync(lookFilterModel);
        }

        public async Task<LookToApplication> GetLookToApplicationById(int id)
        {
            return await _lookRepository.GetByIdAsync(id);
        }

        public async Task<bool> DeleteLookToApplication(int id)
        {
            await _lookRepository.DeleteLookToApplicationAsync(id);
            return true;
        }

        public async Task<bool> AddLookToApplication(LookToApplication lookToApplication)
        {
            ValidateLookToApplication(lookToApplication);
            await _lookRepository.CreateLookToApplicationAsync(lookToApplication);
            return true;
        }

        public async Task<bool> UpdateLookToApplication(LookToApplication lookToApplication)
        {
            ValidateLookToApplication(lookToApplication);
            await _lookRepository.UpdateLookToApplicationAsync(lookToApplication);
            return true;
        }

        private void ValidateLookToApplication(LookToApplication lookToApplication)
        {
            if (lookToApplication == null)
            {
                throw new ValidationException("Не были переданы данные для связи заявки и образа");
            }

            if (lookToApplication.LookId <= 0 || lookToApplication.ApplicationId <= 0)
            {
                throw new ValidationException("Не были переданы идентификаторы заявки и/или образа");
            }
        }
    }
}
