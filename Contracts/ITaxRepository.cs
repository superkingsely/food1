using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface ITaxRepository
    {
        Task<ServiceResponseModel<List<Tax>>> GetAllTax(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<Tax>> AddTax(Tax tax, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveTax(Tax tax);

        Task<ServiceResponseModel<Tax>> GetTax(string taxId, bool trackChanges);

        Task<ServiceResponseModel<Tax>> UpdateTax(Tax newTax, bool trackChanges);
    }
}
