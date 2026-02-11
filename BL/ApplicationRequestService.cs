using BL.Interface;
using Common.Entities;
using Common.Filters;
using DAL.Interface;
using System.ComponentModel.DataAnnotations;

namespace BL
{
    public class ApplicationRequestService : IApplicationRequestService
    {
        private readonly IApplicationRequestRepository _applicationRequestRepository;

        public ApplicationRequestService(IApplicationRequestRepository applicationRequestRepository)
        {
            _applicationRequestRepository = applicationRequestRepository;
        }

        public async Task<bool> AddApplicationRequest(ApplicationRequest applicationRequest)
        {
            ValidateApplicationRequest(applicationRequest);

            await _applicationRequestRepository.CreateApplicationRequestAsync(applicationRequest);
            return true;
        }

        public async Task<ApplicationRequest> GetApplicationRequestById(int id)
        {
            return await _applicationRequestRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<ApplicationRequest>> GetAllApplicationRequests(
            ApplicationRequestFilterModel applicationRequestFilterModel)
        {
            return await _applicationRequestRepository.GetApplicationRequestsAsync(applicationRequestFilterModel);
        }

        public async Task<bool> DeleteApplicationRequest(int id)
        {
            await _applicationRequestRepository.DeleteApplicationRequestAsync(id);
            return true;
        }

        public async Task<bool> UpdateApplicationRequest(ApplicationRequest applicationRequest)
        {
            ValidateApplicationRequest(applicationRequest);

            await _applicationRequestRepository.UpdateApplicationRequestAsync(applicationRequest);
            return true;
        }

        private void ValidateApplicationRequest(ApplicationRequest applicationRequest)
        {
            if (applicationRequest == null)
            {
                throw new ValidationException("Не были переданы данные заявки");
            }

            if (string.IsNullOrEmpty(applicationRequest.Title))
            {
                throw new ValidationException("Название заявки не может быть пустым");
            }
            else if (applicationRequest.Title.Length < 5 || applicationRequest.Title.Length > 50)
            {
                throw new ValidationException("Название заявки должно быть от 5 до 50 символов");
            }

            if (string.IsNullOrEmpty(applicationRequest.Description))
            {
                throw new ValidationException("Описание заявки не может быть пустым");
            }
            else if (applicationRequest.Description.Length < 20 || applicationRequest.Description.Length > 500)
            {
                throw new ValidationException("Описание должно быть от 20 до 500 символов");
            }

            if (applicationRequest.ClientId <= 0)
            {
                throw new ValidationException("Не заполнено поле клиент в заявке");
            }
        }
    }
}
