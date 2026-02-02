using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IItemStoreLocationRepository
    {
        IQueryable<ItemStoreLocation> ListItemStoreLocation(bool trackChanges);
        IQueryable<ItemStoreLocation>ListItemStock(string restaurantId, string storeLocationId, string itemGroup, bool trackChanges);
        IQueryable<ItemStoreLocation> StockTakeItems(string restaurantId, string storeLocationId, bool trackChanges);
        IQueryable<ItemStoreLocation> TransformationItems(string restaurantId, string storeLocationId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemStoreLocation>>> GetAllItemStoreLocation(bool trackChanges);
        Task<ServiceResponseModel<List<ItemStoreLocation>>> GetAllItemStoreLocations(string restaurantId, string locationId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemStoreLocation>>> GetAllItemStoreLocationByRestaurant(string restaurantId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<ItemStoreLocation>> AddItemStoreLocation(ItemStoreLocation itemStoreLocation, bool trackChanges);
        Task<ServiceResponseModel<ItemStoreLocation>> AddItemStoreLocations(List<ItemStoreLocation> itemStoreLocation, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemStoreLocation(ItemStoreLocation itemStoreLocation);
        Task<ServiceResponseModel<ItemStoreLocation>> GetByItemId(string storeLocationId, string itemId, bool trackChanges);
        Task<ServiceResponseModel<ItemStoreLocation>> GetItemStoreLocation(string itemStoreLocationId, bool trackChanges);
        Task<ServiceResponseModel<ItemStoreLocation>> UpdateItemStoreLocation(ItemStoreLocation newItemStoreLocation, bool trackChanges);
        Task<ServiceResponseModel<ItemStoreLocation>> UpdateItemStoreLocations(List<ItemStoreLocation> newItemStoreLocations, bool trackChanges);
        Task<ServiceResponseModel<ItemStoreLocation>> AddStock(ItemStoreLocation itemStock, double quantity, bool trackChanges);
        Task<ServiceResponseModel<ItemStoreLocation>> RemoveStock(ItemStoreLocation itemStock, double quantity, bool trackChanges);
    }
}
