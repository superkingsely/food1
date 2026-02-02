using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ICustomerService
    {
        Task<ServiceResponseModel<List<GetCustomerDto>>> GetAllCustomer();
        Task<ServiceResponseModel<List<GetCustomerDto>>> GetAllCustomerByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetCustomerDto>> GetCustomer(string customerId, bool trackChanges);
        Task<ServiceResponseModel<GetCustomerDto>> GetCustomerByPhone(string phoneNumber, string restaurantId, bool trackChanges);

        //Task<ServiceResponseModel<GetCustomerDto>> AddCustomer(AddCustomerDto customerDto, bool trackChanges);

        Task<ServiceResponseModel<GetCustomerDto>> UpdateCustomer(string customerId, UpdateCustomerDto model);
        Task<ServiceResponseModel<GetCustomerDto>> ToggleCustomer(string customerId);

        Task<ServiceResponseModel<bool>> RemoveCustomer(string customerId);
    }
}
