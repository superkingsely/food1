using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public UserManager<BaseUser> UserManager { get; }
        public CustomerService(IRepositoryManager repositoryManager, UserManager<BaseUser> userManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            UserManager = userManager;
            this.mapper = mapper;
        }

        // public async Task<ServiceResponseModel<GetCustomerDto>> AddCustomer(AddCustomerDto customerDto, bool trackChanges)
        // {
        //     var restaurant = await _repositoryManager.Restaurant.GetRestaurant(customerDto.RestaurantId, trackChanges);
        //     if (restaurant.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<GetCustomerDto>()
        //         {
        //             Message = "Restaurant Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

    
        //     var customerToAdd = new Customer()
        //     {
        //         FirstName = customerDto.FirstName.Trim(),
        //         LastName = customerDto.LastName.Trim(),
        //         PhoneNumber = customerDto.PhoneNumber.Trim(),
        //         HashedPassword = customerDto.HashedPin,
        //         RestaurantId = customerDto.RestaurantId,
        //     };

        //     var createResult = await _repositoryManager.Customer
        //         .AddCustomer(customerToAdd, trackChanges);

        //     return new ServiceResponseModel<GetCustomerDto>()
        //     {
        //         Data = mapper.Map<GetCustomerDto>(createResult.Data),
        //         Message = createResult.Message,
        //         Status = createResult.Status
        //     };
        // }

        public async Task<ServiceResponseModel<List<GetCustomerDto>>> GetAllCustomer()
        {
            var Customer = await _repositoryManager.Customer
                .GetAllCustomer(false);

            return new ServiceResponseModel<List<GetCustomerDto>>()
            {
                Data = mapper.Map<List<GetCustomerDto>>(Customer.Data),
                Message = Customer.Message,
                Status = Customer.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetCustomerDto>>> GetAllCustomerByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetCustomerDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var Customers = await _repositoryManager.Customer.GetAllCustomerByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetCustomerDto>>()
            {
                Data = mapper.Map<List<GetCustomerDto>>(Customers.Data),
                Message = Customers.Message,
                Status = Customers.Status
            };
        }

        public async Task<ServiceResponseModel<GetCustomerDto>> GetCustomer(string CustomerId, bool trackChanges)
        {
            var result = await _repositoryManager.Customer.GetCustomer(CustomerId, trackChanges);

            return new ServiceResponseModel<GetCustomerDto>()
            {
                Data = mapper.Map<GetCustomerDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetCustomerDto>> GetCustomerByPhone(string phoneNumber, string restaurantId, bool trackChanges)
        {
            var result = await _repositoryManager.Customer.GetCustomerByPhone(restaurantId, phoneNumber, trackChanges);

            return new ServiceResponseModel<GetCustomerDto>()
            {
                Data = mapper.Map<GetCustomerDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<bool>> RemoveCustomer(string CustomerId)
        {
            var checkForCustomer = await _repositoryManager.Customer.GetCustomer(CustomerId, true);

            if (checkForCustomer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Customer not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var deleteResult = await _repositoryManager.Customer.RemoveCustomer(checkForCustomer.Data);
           

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetCustomerDto>> ToggleCustomer(string CustomerId)
        {
            
            var checkForCustomer = await _repositoryManager.Customer.GetCustomer(CustomerId, true);

            if (checkForCustomer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetCustomerDto>()
                {
                    Message = "Customer not found",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var user = await UserManager.FindByIdAsync(CustomerId);
            if (user is null)
            {
                return new ServiceResponseModel<GetCustomerDto>()
                {
                    Message = "User not found",
                    Status = ResponseStatus.NotFound
                };
            }

            user.IsActive = !user.IsActive;

            var userUpdate = await UserManager.UpdateAsync(user);
            if (userUpdate is null)
            {
                return new ServiceResponseModel<GetCustomerDto>()
                {
                    Message = "Failed to update user",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForCustomer.Data.IsActive = !checkForCustomer.Data.IsActive;
            //checkForCustomer.Data.User.IsActive = !checkForCustomer.Data.User.IsActive;
            var updateResult = await _repositoryManager.Customer.UpdateCustomer(checkForCustomer.Data, true);

            return new ServiceResponseModel<GetCustomerDto>()
            {
                Data = mapper.Map<GetCustomerDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetCustomerDto>> UpdateCustomer(string CustomerId, UpdateCustomerDto model)
        {
            var checkForCustomer = await _repositoryManager.Customer.GetCustomer(CustomerId, true);

            if (checkForCustomer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetCustomerDto>()
                {
                    Message = "User does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
           

            checkForCustomer.Data.FirstName = String.IsNullOrWhiteSpace(model.FirstName) ? checkForCustomer.Data.FirstName : model.FirstName;
            checkForCustomer.Data.LastName = String.IsNullOrWhiteSpace(model.LastName) ? checkForCustomer.Data.LastName : model.LastName;
            checkForCustomer.Data.PhoneNumber = String.IsNullOrWhiteSpace(model.PhoneNumber) ? checkForCustomer.Data.PhoneNumber : model.PhoneNumber;
            checkForCustomer.Data.Email = String.IsNullOrWhiteSpace(model.Email) ? checkForCustomer.Data.Email : model.Email;
            checkForCustomer.Data.UserName = String.IsNullOrWhiteSpace(model.UserName) ? checkForCustomer.Data.UserName : model.UserName;
    
            var user = await UserManager.FindByIdAsync(CustomerId);
        
            user.Email = String.IsNullOrWhiteSpace(model.Email) ? user.Email : model.Email;
            user.UserName = String.IsNullOrWhiteSpace(model.UserName) ? user.UserName : model.UserName;

            var updateRole = await UserManager.UpdateAsync(user);
            if (updateRole is null)
            {
                return new ServiceResponseModel<GetCustomerDto>()
                {
                    Message = "Failed to Update User",
                    Status = ResponseStatus.NotFound
                };
            }

            var updateResult = await _repositoryManager.Customer.UpdateCustomer(checkForCustomer.Data, true);


            return new ServiceResponseModel<GetCustomerDto>()
            {
                Data = mapper.Map<GetCustomerDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
