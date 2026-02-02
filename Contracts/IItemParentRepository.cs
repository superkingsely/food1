using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IItemParentRepository
    {
        IQueryable<ItemParent> ListItems(bool trackChanges);
        Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParent(bool trackChanges);
        Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentByRestaurant(string restaurantId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentsByItemGroup(string itemGroup, string revenueCenterId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentsByItemClass(string itemClassId, string revenueCenterId, bool isActive, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentsBySource(string restaurantId, string sourceId, string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<ItemParent>> AddItemParent(ItemParent itemParent, bool trackChanges);
        Task<ServiceResponseModel<ItemParent>> AddMultipleItems(List<ItemParent> items, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveItemParent(ItemParent itemParent);

        Task<ServiceResponseModel<ItemParent>> GetItemParent(string itemParentId, bool trackChanges);

        Task<ServiceResponseModel<ItemParent>> UpdateItemParent(ItemParent newItemParent, bool trackChanges);
        Task<ServiceResponseModel<ItemParent>> UpdateParents(List<ItemParent> newItem, bool trackChanges);
    }
}
