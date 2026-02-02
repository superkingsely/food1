using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class RoleClaimRepository : RepositoryBase<RoleClaim>, IRoleClaimRepository
    {
        public RoleClaimRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<RoleClaim>> CreateRoleClaimAsync(RoleClaim roleClaim)
        {
            var isCreatedSuccessfully = await Create (roleClaim);

            if (isCreatedSuccessfully)
            {
                return new ServiceResponseModel<RoleClaim>()
                {
                    Data = await GetRoleClaimPrivate(roleClaim.RoleId, roleClaim.ClaimId, true),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<RoleClaim>()
                {
                    Message = "Failed to create role claim",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> CreateMultipleRoleClaimsAsync(List<RoleClaim> roleClaims)
        {
            var isCreatedSuccessfully = await AddRangeAsync(roleClaims);

            if (isCreatedSuccessfully)
            {
                return new ServiceResponseModel<bool>()
                {
                    Data = true,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Failed to create role claim",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<bool> VerifyRoleClaim(string roleId, string claimName, bool trackChanges)
        {
            return await ListAll(trackChanges)
                .AnyAsync(c => c.RoleId == roleId && c.Claim.Name == claimName);
        }

        public async Task<ServiceResponseModel<RoleClaim>> GetByRoleAndClaimIdsAsync(string roleId, string claimId, bool trackChanges)
        {
            var roleClaim = await GetRoleClaimPrivate(roleId, claimId, trackChanges);

            if(roleClaim == null)
            {
                return new ServiceResponseModel<RoleClaim>()
                {
                    Message = "Not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<RoleClaim>()
                {
                    Message = "Success",
                    Status = ResponseStatus.Success,
                    Data = roleClaim
                };
            }
        }

        public async Task<ServiceResponseModel<List<RoleClaim>>> GetRoleClaimsByClaimAsync(string claimId, string restaurantId, bool trackChanges)
        {
            var data = await ListAll(trackChanges)
                .Where(c => c.ClaimId == claimId && c.RestaurantId == restaurantId)
                .Include(c => c.Claim)
                .Include(c => c.Restaurant)
                .Include(c => c.Role)
                .ToListAsync();

            if(data.Count > 0)
            {
                return new ServiceResponseModel<List<RoleClaim>>()
                {
                    Message = "success",
                    Data = data,
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<List<RoleClaim>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RoleClaim>()
                };
            }
        }

        public async Task<ServiceResponseModel<List<RoleClaim>>> GetRoleClaimsByRoleAsync(string roleId, string restaurantId, bool trackChanges)
        {
            var data = await ListAll(trackChanges)
                .Where(c => c.RoleId == roleId && c.RestaurantId == restaurantId)
                .Include(c => c.Claim)
                .Include(c => c.Restaurant)
                .Include(c => c.Role)
                .ToListAsync();

            if (data.Count > 0)
            {
                return new ServiceResponseModel<List<RoleClaim>>()
                {
                    Message = "success",
                    Data = data,
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<List<RoleClaim>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RoleClaim>()
                };
            }
        }

        public async Task<ServiceResponseModel<List<RoleClaim>>> GetRoleClaimsByRes(string restaurantId, bool trackChanges)
        {
            var data = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Claim)
                .Include(c => c.Restaurant)
                .Include(c => c.Role)
                .ToListAsync();

            if (data.Count > 0)
            {
                return new ServiceResponseModel<List<RoleClaim>>()
                {
                    Message = "success",
                    Data = data,
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<List<RoleClaim>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RoleClaim>()
                };
            }
        }

        public async Task<ServiceResponseModel<List<RoleClaim>>> GetRoleClaimsByName(string roleName, string restaurantId, bool trackChanges)
        {
            var data = await ListAll(trackChanges)
                .Where(c => c.Role.Name == roleName && c.RestaurantId == restaurantId)
                .Include(c => c.Claim)
                .Include(c => c.Restaurant)
                .Include(c => c.Role)
                .ToListAsync();

            if (data.Count > 0)
            {
                return new ServiceResponseModel<List<RoleClaim>>()
                {
                    Message = "success",
                    Data = data,
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<List<RoleClaim>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RoleClaim>()
                };
            }
        }

        public IQueryable<RoleClaim> ListAllRoleClaims(bool trackChanges)
        {
            return ListAll(trackChanges)
            .Include(c => c.Claim)
            .Include(c => c.Restaurant)
            .Include(c => c.Role);
        }

        public async Task<ServiceResponseModel<bool>> RemoveRoleClaimAsync(RoleClaim claim)
        {
            if(await Delete(claim))
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = true
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Failed to delete",
                    Status = ResponseStatus.Failed,
                    Data = false
                };
            }
        }

        public async Task<ServiceResponseModel<RoleClaim>> UpdateRoleClaimAsync(RoleClaim roleClaim, bool trackChanges)
        {
            await Update(roleClaim);

            return new ServiceResponseModel<RoleClaim>()
            {
                Data = await GetRoleClaimPrivate(roleClaim.RoleId, roleClaim.ClaimId, trackChanges),
                Message = "success",
                Status = ResponseStatus.Success
            };
        }

        private async Task<RoleClaim> GetRoleClaimPrivate(string roleId, string claimId, bool trackChanges)
        {
            return await ListAll(trackChanges)
                .FirstOrDefaultAsync(c => c.RoleId == roleId && c.ClaimId == claimId);
        }

        

    }
}
