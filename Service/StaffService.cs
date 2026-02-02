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
    public class StaffService : IStaffService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public UserManager<BaseUser> UserManager { get; }
        public StaffService(IRepositoryManager repositoryManager, UserManager<BaseUser> userManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            UserManager = userManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetStaffDto>> AddStaff(AddStaffDto staffDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(staffDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStaffDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(staffDto.RevenueCenterId, trackChanges);
            // if (revenueCenter.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetStaffDto>()
            //     {
            //         Message = "RevenueCenter Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var IDNumber = GenerateIdNumber();
            var staffToAdd = new Staff()
            {
                FirstName = staffDto.FirstName.Trim(),
                LastName = staffDto.LastName.Trim(),
                PhoneNumber = staffDto.PhoneNumber.Trim(),
                RoleName = staffDto.RoleName.Trim(),
                //HashedPassword = staffDto.HashedPin,
                HashedPin = staffDto.HashedPin,
                RestaurantId = staffDto.RestaurantId,
                RevenueCenterId = staffDto.RevenueCenterId,
                IdNumber = IDNumber
            };

            var createResult = await _repositoryManager.Staff
                .AddStaff(staffToAdd, trackChanges);

            return new ServiceResponseModel<GetStaffDto>()
            {
                Data = mapper.Map<GetStaffDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        private string GenerateIdNumber()
        {
            var generator = RandomNumberGenerator.Create();
            var tokenData = new byte[6];
            generator.GetBytes(tokenData);
            var token = BitConverter.ToInt32(tokenData, 0) % 1000000;

            return token.ToString("D6");
        }

        public async Task<ServiceResponseModel<List<GetStaffDto>>> GetAllStaff()
        {
            var staff = await _repositoryManager.Staff
                .GetAllStaff(false);

            return new ServiceResponseModel<List<GetStaffDto>>()
            {
                Data = mapper.Map<List<GetStaffDto>>(staff.Data),
                Message = staff.Message,
                Status = staff.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStaffDto>>> GetAllStaffByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetStaffDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var staffs = await _repositoryManager.Staff.GetAllStaffByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetStaffDto>>()
            {
                Data = mapper.Map<List<GetStaffDto>>(staffs.Data),
                Message = staffs.Message,
                Status = staffs.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStaffDto>>> FetchDrivers(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetStaffDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var staffs = await _repositoryManager.Staff.FetchDrivers(restaurantId, revenueCenterId, false);

            return new ServiceResponseModel<List<GetStaffDto>>()
            {
                Data = mapper.Map<List<GetStaffDto>>(staffs.Data),
                Message = staffs.Message,
                Status = staffs.Status
            };
        }

        public async Task<ServiceResponseModel<GetStaffDto>> GetStaff(string staffId, bool trackChanges)
        {
            var result = await _repositoryManager.Staff.GetStaff(staffId, trackChanges);

            return new ServiceResponseModel<GetStaffDto>()
            {
                Data = mapper.Map<GetStaffDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<bool>> RemoveStaff(string staffId)
        {
            var checkForStaff = await _repositoryManager.Staff.GetStaff(staffId, true);

            if (checkForStaff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Staff not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var deleteResult = await _repositoryManager.Staff.RemoveStaff(checkForStaff.Data);
           

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStaffDto>> ToggleStaff(string staffId)
        {
            
            var checkForStaff = await _repositoryManager.Staff.GetStaff(staffId, true);

            if (checkForStaff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStaffDto>()
                {
                    Message = "Staff not found",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var user = await UserManager.FindByIdAsync(staffId);
            if (user is null)
            {
                return new ServiceResponseModel<GetStaffDto>()
                {
                    Message = "User not found",
                    Status = ResponseStatus.NotFound
                };
            }

            user.IsActive = !user.IsActive;

            var userUpdate = await UserManager.UpdateAsync(user);
            if (userUpdate is null)
            {
                return new ServiceResponseModel<GetStaffDto>()
                {
                    Message = "Failed to update user",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStaff.Data.IsActive = !checkForStaff.Data.IsActive;
            //checkForStaff.Data.User.IsActive = !checkForStaff.Data.User.IsActive;
            var updateResult = await _repositoryManager.Staff.UpdateStaff(checkForStaff.Data, true);

            return new ServiceResponseModel<GetStaffDto>()
            {
                Data = mapper.Map<GetStaffDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStaffDto>> UpdateStaff(string staffId, UpdateStaffDto model)
        {
            var checkForStaff = await _repositoryManager.Staff.GetStaff(staffId, true);

            if (checkForStaff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStaffDto>()
                {
                    Message = "Staff does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var role = await _repositoryManager.Role.GetUserRole(model.RoleId, true);
            if (role.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetStaffDto>()
                {
                    Message = "Role does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var emailCheck = await _repositoryManager.Staff.ListAllStaff(true)
            .FirstOrDefaultAsync(c => c.Email == model.Email && c.Id != staffId);

            if( emailCheck is not null)
            {
                return new ServiceResponseModel<GetStaffDto>()
                {
                    Message = $"Email {model.Email} is already taken by {emailCheck.FirstName} + ' ' + {emailCheck.LastName}",
                    Status = ResponseStatus.NotFound
                };
            }

            // if (model.IdNumber is not null)
            // {
            //     var idCheck = await _repositoryManager.Staff.ListAllStaff(true)
            //     .FirstOrDefaultAsync(c => c.IdNumber == model.IdNumber); 

            //     if (idCheck is not null)
            //     {
            //         return new ServiceResponseModel<GetStaffDto>()
            //         {
            //             Message = $"IdNumber {model.IdNumber} is already taken",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }

            // }

           

            checkForStaff.Data.FirstName = String.IsNullOrWhiteSpace(model.FirstName) ? checkForStaff.Data.FirstName : model.FirstName;
            checkForStaff.Data.LastName = String.IsNullOrWhiteSpace(model.LastName) ? checkForStaff.Data.LastName : model.LastName;
            checkForStaff.Data.PhoneNumber = String.IsNullOrWhiteSpace(model.PhoneNumber) ? checkForStaff.Data.PhoneNumber : model.PhoneNumber;
            checkForStaff.Data.RoleName = String.IsNullOrWhiteSpace(model.RoleName) ? checkForStaff.Data.RoleName : model.RoleName;
            checkForStaff.Data.RevenueCenterId = String.IsNullOrWhiteSpace(model.RevenueCenterId) ? checkForStaff.Data.RevenueCenterId : model.RevenueCenterId;
            checkForStaff.Data.Email = String.IsNullOrWhiteSpace(model.Email) ? checkForStaff.Data.Email : model.Email;
            checkForStaff.Data.UserName = String.IsNullOrWhiteSpace(model.UserName) ? checkForStaff.Data.UserName : model.UserName;
            checkForStaff.Data.IdNumber = String.IsNullOrWhiteSpace(model.IdNumber) ? checkForStaff.Data.IdNumber : model.IdNumber;
            checkForStaff.Data.RoleId = String.IsNullOrWhiteSpace(model.RoleId) ? checkForStaff.Data.RoleId : model.RoleId;
            checkForStaff.Data.Driver = model.Driver;

            var user = await UserManager.FindByIdAsync(staffId);
            
            user.RoleName = String.IsNullOrWhiteSpace(model.RoleName) ? user.RoleName : model.RoleName;
            user.Email = String.IsNullOrWhiteSpace(model.Email) ? user.Email : model.Email;
            user.IdNumber = String.IsNullOrWhiteSpace(model.IdNumber) ? user.IdNumber : model.IdNumber;
            user.UserName = String.IsNullOrWhiteSpace(model.UserName) ? user.UserName : model.UserName;

            var updateRole = await UserManager.UpdateAsync(user);
            if (updateRole is null)
            {
                return new ServiceResponseModel<GetStaffDto>()
                {
                    Message = "Failed to Update User",
                    Status = ResponseStatus.BadRequest
                };
            }

            var updateResult = await _repositoryManager.Staff.UpdateStaff(checkForStaff.Data, true);


            return new ServiceResponseModel<GetStaffDto>()
            {
                Data = mapper.Map<GetStaffDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
