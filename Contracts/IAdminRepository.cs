using System;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
	public interface IAdminRepository
	{
        Task<ServiceResponseModel<Admin>> AddAdmin(Admin admin, bool trackChanges);

        Task<ServiceResponseModel<List<Admin>>> GetAllAdmins(bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveAdmin(Admin admin);

        Task<ServiceResponseModel<Admin>> GetAdmin(string adminId, bool trackChanges);
        Task<ServiceResponseModel<Admin>> GetAdminByUserName(string userName, bool trackChanges);
        Task<ServiceResponseModel<Admin>> UpdateAdmin(Admin newAdmin, bool trackChanges);

    }
}

