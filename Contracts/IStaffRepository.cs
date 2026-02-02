using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IStaffRepository
    {
        Task<ServiceResponseModel<List<Staff>>> GetAllStaff(bool trackChanges);
        Task<ServiceResponseModel<List<Staff>>> GetAllStaffByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<Staff>>> FetchDrivers(string restaurantId, string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<Staff>> AddStaff(Staff staff, bool trackChanges);
        Task<ServiceResponseModel<Staff>> AddMultiStaff(List<Staff> staff, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveStaff(Staff staff);

        Task<ServiceResponseModel<Staff>> GetStaff(string staffId, bool trackChanges);
        Task<ServiceResponseModel<Staff>> GetStaffByIDNumber(string idNumber, bool trackChanges);
        Task<ServiceResponseModel<Staff>> GetStaffByDets(string idNumber, string pin, bool trackChanges);

        IQueryable<Staff> ListAllStaff (bool trackChanges);

        Task<ServiceResponseModel<Staff>> UpdateStaff(Staff newStaff, bool trackChanges);
    }
}
