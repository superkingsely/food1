using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IStaffService
    {
        Task<ServiceResponseModel<List<GetStaffDto>>> GetAllStaff();
        Task<ServiceResponseModel<List<GetStaffDto>>> GetAllStaffByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetStaffDto>>> FetchDrivers(string restaurantId, string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<GetStaffDto>> GetStaff(string staffId, bool trackChanges);

        Task<ServiceResponseModel<GetStaffDto>> AddStaff(AddStaffDto staffDto, bool trackChanges);

        Task<ServiceResponseModel<GetStaffDto>> UpdateStaff(string staffId, UpdateStaffDto model);
        Task<ServiceResponseModel<GetStaffDto>> ToggleStaff(string staffId);

        Task<ServiceResponseModel<bool>> RemoveStaff(string staffId);
    }
}
