using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemRepository
    {
        IQueryable<Item> ListItems(bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetAllItems(bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetAllItemsByRevenueCenter(string restaurantId, string revenueCenterId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> POSGetAllItemsByRevenueCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetCallCenterItems(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetAllItemsByRestaurant(string restaurantId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> WhatsappItems(string restaurantId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> WhatsappItemsByClass(string restaurantId, string itemclassId, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> TransformableItems(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetStockItemsByRestaurant(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetSingItemsByRev(string restaurantId,string revenueCenterId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetSingItemsByRes(string restaurantId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetRecipeItemsByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetComponentItemsByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetAllItemsByItemClass(string itemClassId, string revenueCenterId, bool isActive, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetAllItemsByItemGroup(string itemGroup, string revenuCenterId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetAllItemsByClassGroup(string itemClassId, string revenueCenterId,  string itemGroup, bool trackChanges);
        Task<ServiceResponseModel<List<Item>>> GetAllItemsBySource(string sourceId, string restaurantId, string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<Item>> AddItem(Item item, bool trackChanges);
        Task<ServiceResponseModel<Item>> AddMultipleItems(List<Item> items, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveItem(Item item);
        Task<ServiceResponseModel<bool>> RemoveItems(List<Item> items);

        Task<ServiceResponseModel<Item>> GetItem(string itemId, bool trackChanges);
        Task<ServiceResponseModel<Item>> GetItemByName(string name, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<Item>> UpdateItem(Item newItem, bool trackChanges);
        Task<ServiceResponseModel<Item>> UpdateItems(List<Item> newItem, bool trackChanges);
    }
}
