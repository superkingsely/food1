using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IItemClassRepository
    {
        Task<ServiceResponseModel<List<ItemClass>>> GetAllItemClass(bool trackChanges);
        Task<ServiceResponseModel<List<ItemClass>>> GetAllClassByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemClass>>> GetAllClassByRevenueCenter(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges);

        Task<ServiceResponseModel<ItemClass>> AddItemClass(ItemClass itemClass, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveItemClass(ItemClass itemClass);

        Task<ServiceResponseModel<ItemClass>> GetItemClass(string itemClassId, bool trackChanges);

        Task<ServiceResponseModel<ItemClass>> UpdateItemClass(ItemClass newItemClass, bool trackChanges);
    }
}
