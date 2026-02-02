using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IUserService
    {
        Task<BaseUser> GetUserById(string userId, bool trackChanges);
        ValueTask<ServiceResponseModel<AuthResponse>> ApiToken(string userId, bool trackChanges);
        
        public UserManager<BaseUser> UserManager { get; }

        Task<ServiceResponseModel<AdminResponse>> CreateAdmin(CreateAdminDto adminDto, bool trackChanges);
        Task<ServiceResponseModel<CreateResponse>> CreateStaff(AddStaffDto staffDto, bool trackChanges);
        Task<ServiceResponseModel<CustomerResponse>> CreateCustomer(AddCustomerDto staffDto, bool trackChanges);
        Task<ServiceResponseModel<CustomerResponse>> CreateCustomerOrder(AddCustomerOrderDto staffDto, bool trackChanges);
        Task<ServiceResponseModel<CreateResponse>> CreateMultiStaff(List<AddStaffDto> staffDto, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<string>> BulkUploadStaff (BulkUploadStaffDto model, bool trackChanges);
        Task<ServiceResponseModel<GetUserDto>> ChangePin(string idNumber, ResetPin model);
        Task<ServiceResponseModel<GetUserDto>> ResetPin(string idNumber, ChangePin model);
        Task<ServiceResponseModel<GetUserDto>> ChangePassword(string staffId, ChangePassword model);
        Task<ServiceResponseModel<GetUserDto>> ResetPassword(string staffId, ResetPassword model);
        Task<ServiceResponseModel<GetUserDto>> InitiateResetCustomerPassword(string email, CancellationToken token);
        Task<ServiceResponseModel<GetUserDto>> ResetCustomerPassword(string email, string OTP, ResetPassword model, CancellationToken token);
        Task<ServiceResponseModel<GetUserDto>> VerifyPin(string userId, string Pin);
        ValueTask<ServiceResponseModel<AuthResponse>> Login(AdminLoginRequest request);
        ValueTask<ServiceResponseModel<AuthResponse>> StaffLogin(LoginRequestModel request);
        ValueTask<ServiceResponseModel<AuthResponse>> NoSessionLogin(LoginRequestModel request);
        ValueTask<ServiceResponseModel<AuthResponse>> CustomerLogin(CustomerLoginRequest request);
        Task<ServiceResponseModel<AuthResponse>> GenerateToken(BaseUser user, RefreshToken existingRefreshToken, string sessionId, string restaurantId);
        Task<AuthResponse> GenerateBearerToken(BaseUser user, DateTime? expiry = default);
        Task<ServiceResponseModel<AuthResponse>> RefreshUserToken(GenerateRefreshTokenDto model, bool trackChanges);
        Task<ServiceResponseModel<bool>> RevokeUserToken(string IdNumber);
    }
}

