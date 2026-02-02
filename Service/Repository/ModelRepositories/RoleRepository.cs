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
    internal class RoleRepository : RepositoryBase<UserRole>, IRoleRepository
    {
        public RoleRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<UserRole>> AddUserRole(UserRole userRole, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(userRole);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<UserRole>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == userRole.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<UserRole>()
                {
                    Message = "Failed to create UserRole",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<UserRole>> AddUserRoles(List<UserRole> userRole, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(userRole);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<UserRole>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == userRole.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<UserRole>()
                {
                    Message = "Failed to create UserRoles",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<UserRole>>> GetAllUserRoles(bool trackChanges)
        {
            var UserRole = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (UserRole.Count <= 0)
            {
                return new ServiceResponseModel<List<UserRole>>()
                {
                    Message = "No content",
                    Data = new List<UserRole>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<UserRole>>()
                {
                    Status = ResponseStatus.Success,
                    Data = UserRole,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<UserRole>> GetUserRole(string userRoleId, bool trackChanges)
        {
            var UserRole = await FindByCondition(c => c.Id == userRoleId, trackChanges);

            if (UserRole is null)
            {
                return new ServiceResponseModel<UserRole>()
                {
                    Message = "UserRole not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<UserRole>()
                {
                    Data = UserRole,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<UserRole>> GetByName(string roleName, string restaurantId, bool trackChanges)
        {
            var UserRole = await FindByCondition(c => c.Name == roleName && c.RestaurantId == restaurantId, trackChanges);

            if (UserRole is null)
            {
                return new ServiceResponseModel<UserRole>()
                {
                    Message = "UserRole not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<UserRole>()
                {
                    Data = UserRole,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<UserRole>>> GetUserRolesByRes(string restaurantId, bool trackChanges)
        {
            //var UserRole = await FindByCondition(c => c.Id == userRoleId, trackChanges);
            var userRole = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();
               

            if (userRole is null)
            {
                return new ServiceResponseModel<List<UserRole>>()
                {
                    Message = "UserRole not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<List<UserRole>>()
                {
                    Data = userRole,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveUserRole(UserRole userRole)
        {
            if (!await Delete(userRole))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete UserRole"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }
        }

        public async Task<ServiceResponseModel<UserRole>> UpdateUserRole(UserRole newUserRole, bool trackChanges)
        {
            await Update(newUserRole);
            return await GetUserRole(newUserRole.Id, trackChanges);
        }
    }
}
