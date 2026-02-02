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
    public interface IClaimService
    {
        Task<ServiceResponseModel<GetRoleClaimDto>> AddClaimAsync(AddClaimDto claim);
        Task<ServiceResponseModel<GetRoleWithClaimsDto>> AddClaimsToRoleAsync(RemoveOrAssignClaimsToRoleDto model);
        Task<ServiceResponseModel<GetRoleWithClaimsDto>> AddDefaultClaims(string restaurantId, string roleId);
        Task<ServiceResponseModel<GetRoleWithClaimsDto>> UserRoleWithClaims(string idNumber, string pin);
        Task<ServiceResponseModel<GetRoleWithClaimsDto>> GetRoleWithClaims(string roleId, string restaurantId);
        Task<ServiceResponseModel<GetRoleWithClaimsDto>> POSGetRoleWithClaims(string roleName, string restaurantId);
        public UserManager<BaseUser> UserManager { get; }
        Task<ServiceResponseModel<GetClaimDto>> GetClaimByUser(string userId, bool trackChanges);
        Task<ServiceResponseModel<List<GetRoleClaimDto>>> GetAllCliams(bool trackChanges);
        ValueTask<ServiceResponseModel<bool>> AddClaimsToUser(ClaimRequestForUser claimRequestForUser);
        ValueTask<ServiceResponseModel<bool>> UpdateUserClaims(ClaimRequestForUser claimRequestForUser);
        ValueTask<ServiceResponseModel<bool>> RemoveClaimsFromUser(ClaimRequestForUser claimRequestForUser);
        Task<ServiceResponseModel<GetRoleWithClaimsDto>> RemoveClaimsFromRole(RemoveOrAssignClaimsToRoleDto model);

        
    }
}

