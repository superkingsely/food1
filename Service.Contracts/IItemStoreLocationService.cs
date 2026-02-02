using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IItemStoreLocationService
    {
        Task<ServiceResponseModel<List<GetItemStoreLocationDto>>> GetAllItemStoreLocations();
        Task<ServiceResponseModel<List<GetItemStoreLocationDto>>> GetAllItemStoreLocationsByRestaurant(string restaurantId);
        Task<ServiceResponseModel<List<GetItemStockDto>>> GetAllItemStock(string restaurantId, string storeLocationId, string itemGroup);
        Task<ServiceResponseModel<List<GetItemStockDto>>> StockTakeItems(string restaurantId, string storeLocationId);
        Task<ServiceResponseModel<List<GetItemStockDto>>> TransformationItems(string restaurantId, string storeLocationId);
        Task<ServiceResponseModel<List<GetItemStockDto>>> ShiftItemStock(string restaurantId, string revCenterId);
        Task<ServiceResponseModel<GetItemStoreLocationDto>> GetItemStoreLocation(string itemStoreLocationId, bool trackChanges);
        Task<ServiceResponseModel<GetItemStoreLocationDto>> CreateItemInLocation(string itemId, double quantity, string unitOfMeasurementId, string uOMRId, string storeLocationId, string restaurantId, bool trackChanges);
        //Task<ServiceResponseModel<GetItemStoreLocationDto>> AddItemStoreLocation(AddItemStoreLocationDto ItemStoreLocationDto, bool trackChanges);

        Task<ServiceResponseModel<GetItemStoreLocationDto>> UpdateItemStoreLocation(string itemStoreLocationId, UpdateItemStoreLocationDto model);

        Task<ServiceResponseModel<GetItemStoreLocationDto>> ToggleItemStoreLocation(string itemStoreLocationId);

        Task<ServiceResponseModel<bool>> TakeStock(string restaurantId);
        ValueTask InitilizeStockNotif(string restaurantId, int minute = 0);
        Task InitilizeStockTakeCron(string restaurantId, int minute = 0);

        Task<ServiceResponseModel<bool>> LowStockNotif(string restaurantId);
        Task<ServiceResponseModel<bool>> AdminLowStockNotif(string restaurantId);

        Task<ServiceResponseModel<List<CheckUOM>>> CheckIUOM(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemStoreLocationDto>>> FixLocation(string restaurantId, string locationId);
        Task<ServiceResponseModel<List<GetItemStoreLocationDto>>> FixIUom(string restaurantId, string revCenterId);
    }
}
