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
    internal class AdminRepository : RepositoryBase<Admin>, IAdminRepository
    {
        public AdminRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<Admin>> AddAdmin(Admin admin, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(admin);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Admin>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == admin.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Admin>()
                {
                    Message = "Failed to create Admin",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Admin>>> GetAllAdmins(bool trackChanges)
        {
            var admin = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (admin.Count <= 0)
            {
                return new ServiceResponseModel<List<Admin>>()
                {
                    Message = "No content",
                    Data = new List<Admin>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Admin>>()
                {
                    Status = ResponseStatus.Success,
                    Data = admin,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Admin>> GetAdmin(string adminId, bool trackChanges)
        {
           //var admin = await FindByCondition(c => c.Id == adminId, trackChanges);
             var admin = await ListAll(trackChanges)
                .Include(c => c.User)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == adminId);

            if (admin is null)
            {
                return new ServiceResponseModel<Admin>()
                {
                    Message = "Admin not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Admin>()
                {
                    Data = admin,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<Admin>> GetAdminByUserName(string userName, bool trackChanges)
        {
            var admin = await FindByCondition(c => c.UserName == userName, trackChanges);

            if (admin is null)
            {
                return new ServiceResponseModel<Admin>()
                {
                    Message = "Admin not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Admin>()
                {
                    Data = admin,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveAdmin(Admin admin)
        {
            if (!await Delete(admin))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Admin"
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

        public async Task<ServiceResponseModel<Admin>> UpdateAdmin(Admin newAdmin, bool trackChanges)
        {
            await Update(newAdmin);
            return await GetAdmin(newAdmin.Id, trackChanges);
        }
    }
}

