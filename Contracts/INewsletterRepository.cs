using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface INewsletterRepository
    {
        Task<ServiceResponseModel<List<Newsletter>>> GetAllNewsletter(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<Newsletter>> AddNewsletter(Newsletter Newsletter, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveNewsletter(Newsletter Newsletter);

        Task<ServiceResponseModel<Newsletter>> GetNewsletter(string NewsletterId, bool trackChanges);

        Task<ServiceResponseModel<Newsletter>> UpdateNewsletter(Newsletter newNewsletter, bool trackChanges);
    }
}
