using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IInventoryShiftRepository
    {
        IQueryable<InventoryShift> ListAllInventoryShift ( bool trackChanges);
        Task<ServiceResponseModel<List<InventoryShift>>> GetAllInventoryShifts(bool trackChanges);
        Task<ServiceResponseModel<List<InventoryShift>>> GetAllInventoryShiftsByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<InventoryShift>> AddInventoryShift(InventoryShift inventoryShift, bool trackChanges);
        Task<ServiceResponseModel<InventoryShift>> AddInventoryShifts(List<InventoryShift> inventoryShift, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveInventoryShift(InventoryShift inventoryShift);

        Task<ServiceResponseModel<InventoryShift>> GetInventoryShift(string inventoryShiftId, bool trackChanges);

        Task<ServiceResponseModel<InventoryShift>> UpdateInventoryShift(InventoryShift inventoryShift, bool trackChanges);
    }
}
