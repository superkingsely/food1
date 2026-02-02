using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface ICustomerRepository
    {
        Task<ServiceResponseModel<List<Customer>>> GetAllCustomer(bool trackChanges);
        Task<ServiceResponseModel<List<Customer>>> GetAllCustomerByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<Customer>> AddCustomer(Customer Customer, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveCustomer(Customer Customer);
        Task<ServiceResponseModel<Customer>> GetCustomer(string CustomerId, bool trackChanges);
        Task<ServiceResponseModel<Customer>> GetCustomerByEmail(string Email, bool trackChanges);
        Task<ServiceResponseModel<Customer>> GetCustomerByPhone(string restaurantId, string phone, bool trackChanges);
        IQueryable<Customer> ListAllCustomer (bool trackChanges);
        Task<ServiceResponseModel<Customer>> UpdateCustomer(Customer newCustomer, bool trackChanges);
    }
}
