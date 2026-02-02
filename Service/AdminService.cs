using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Identity;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AdminService : IAdminService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public UserManager<BaseUser> UserManager { get; }
        public AdminService(IRepositoryManager repositoryManager, UserManager<BaseUser> userManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            UserManager = userManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<List<GetAdminDto>>> GetAllAdmins()
        {
            var admins = await _repositoryManager.Admin
                .GetAllAdmins(false);

            return new ServiceResponseModel<List<GetAdminDto>>()
            {
                Data = mapper.Map<List<GetAdminDto>>(admins.Data),
                Message = admins.Message,
                Status = admins.Status
            };
        }


        public async Task<ServiceResponseModel<GetAdminDto>> GetAdmin(string adminId, bool trackChanges)
        {
            var result = await _repositoryManager.Admin.GetAdmin(adminId, trackChanges);

            return new ServiceResponseModel<GetAdminDto>()
            {
                Data = mapper.Map<GetAdminDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetAdminDto>> ToggleAdmin(string adminId)
        {
            var checkForAdmin = await _repositoryManager.Admin.GetAdmin(adminId, true);

            if (checkForAdmin.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetAdminDto>()
                {
                    Message = "Admin not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var user = await UserManager.FindByIdAsync(adminId);
            if (user is null)
            {
                return new ServiceResponseModel<GetAdminDto>()
                {
                    Message = "User not found",
                    Status = ResponseStatus.NotFound
                };
            }

            user.IsActive = !user.IsActive;

            var userUpdate = await UserManager.UpdateAsync(user);
            if (userUpdate is null)
            {
                return new ServiceResponseModel<GetAdminDto>()
                {
                    Message = "Failed to update user",
                    Status = ResponseStatus.NotFound
                };
            }

          
            checkForAdmin.Data.IsActive = !checkForAdmin.Data.IsActive;
            var updateResult = await _repositoryManager.Admin.UpdateAdmin(checkForAdmin.Data, true);

            return new ServiceResponseModel<GetAdminDto>()
            {
                Data = mapper.Map<GetAdminDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetAdminDto>> UpdateAdmin(string adminId, UpdateAdminDto model)
        {
            var checkForAdmin = await _repositoryManager.Admin.GetAdmin(adminId, true);

            if (checkForAdmin.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetAdminDto>()
                {
                    Message = "Admin does not exist.",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForAdmin.Data.FirstName = String.IsNullOrWhiteSpace(model.FirstName) ? checkForAdmin.Data.FirstName : model.FirstName;
            checkForAdmin.Data.LastName = String.IsNullOrWhiteSpace(model.LastName) ? checkForAdmin.Data.LastName : model.LastName;
            checkForAdmin.Data.PhoneNumber = String.IsNullOrEmpty(model.PhoneNumber) ? checkForAdmin.Data.PhoneNumber : model.PhoneNumber;

            var updateResult = await _repositoryManager.Admin.UpdateAdmin(checkForAdmin.Data, true);


            return new ServiceResponseModel<GetAdminDto>()
            {
                Data = mapper.Map<GetAdminDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
	
}

