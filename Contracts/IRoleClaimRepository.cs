using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IRoleClaimRepository
    {
        
        Task<ServiceResponseModel<RoleClaim>> CreateRoleClaimAsync(RoleClaim claim);

        Task<ServiceResponseModel<bool>> CreateMultipleRoleClaimsAsync(List<RoleClaim> roleClaims);

        Task<ServiceResponseModel<bool>> RemoveRoleClaimAsync(RoleClaim claim);

        Task<ServiceResponseModel<RoleClaim>> UpdateRoleClaimAsync(RoleClaim roleClaim, bool trackChanges);
        IQueryable<RoleClaim> ListAllRoleClaims(bool trackChanges);

        Task<ServiceResponseModel<RoleClaim>> GetByRoleAndClaimIdsAsync(string roleId, string claimId, bool trackChanges);
        Task<ServiceResponseModel<List<RoleClaim>>> GetRoleClaimsByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<RoleClaim>>> GetRoleClaimsByName(string roleName, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<List<RoleClaim>>> GetRoleClaimsByRoleAsync(string roleId, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<List<RoleClaim>>> GetRoleClaimsByClaimAsync(string roleId, string restaurantId, bool trackChanges);

        Task<bool> VerifyRoleClaim(string roleId, string claimName, bool trackChanges);

    }
}
