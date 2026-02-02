using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IAdminService
    {
        Task<ServiceResponseModel<List<GetAdminDto>>> GetAllAdmins();

        Task<ServiceResponseModel<GetAdminDto>> GetAdmin(string adminId, bool trackChanges);

        Task<ServiceResponseModel<GetAdminDto>> UpdateAdmin(string adminId, UpdateAdminDto model);

        //Task<ServiceResponseModel<bool>> RemoveAdmin(string adminId);

        Task<ServiceResponseModel<GetAdminDto>> ToggleAdmin(string adminId);
    }
}

