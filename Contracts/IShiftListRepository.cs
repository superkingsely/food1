using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IShiftListRepository
    {
        Task<ServiceResponseModel<List<ShiftList>>> GetAllShiftList(string restaurantId, bool ShowInActive, bool trackChanges);
        Task<ServiceResponseModel<List<ShiftList>>> GetAllActive(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<ShiftList>> AddShiftList(ShiftList ShiftList, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveShiftList(ShiftList ShiftList);

        Task<ServiceResponseModel<ShiftList>> GetShiftList(string ShiftListId, bool trackChanges);

        Task<ServiceResponseModel<ShiftList>> UpdateShiftList(ShiftList newShiftList, bool trackChanges);
    }
}
