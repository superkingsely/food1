using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IItemService
    {
        Task<ServiceResponseModel<List<GetTotalItemDtoV2>>> GetAllItems();
        Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> GetAllItemByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> WhatsappOfficeItems(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> AddToCatalog(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetStockItemsDto>>> GetStockItemsByRestaurant(string restaurantId, string locationId, bool trackChanges);
        Task<ServiceResponseModel<List<GetMenuItemDto>>> GetAllMenuItemByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> GetSingItemByRev(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> GetSingItemByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetMultipleItemDtoV2>>> GetRecipeItemByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetMultipleItemDtoV2>>> GetComponentItemByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetMultipleItemDtoV2>>> GetAllItemByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> POSGetAllItemByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetCallCenterItems(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemOrderDto>>> GetAllItemOrdersPerDay(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemOrderDto>>> GetAllItemOrdersByOrder(string orderId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemOrderDto>>> GetAllItemOrdersByPrepArea(string prepAreaId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemDtoV2>>> GetAllItemByItemClass(string itemClassId, string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetAllItemByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetAllItemByClassGroup(string toppingClassId, string itemGroup, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetAllItemBySource(string sourceId, string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSlideShowDto>>> GetSlideShowItemBySource(string sourceId, string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetStockItemsDto>>> TransformableItems(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> CachedGetAllItemBySource(string sourceId, string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoV2>> GetItem(string itemId, bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoLite>> GetItemLite(string itemId, bool trackChanges);
        Task<ServiceResponseModel<List<SearchByName>>> GetByName(string restaurantId, string name, bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoV2>> AddItem(AddItemDtoV2 itemDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoV2>> AddMultipleItems(List<AddItemDtoV2> itemDto, bool trackChanges);
        //Task<ServiceResponseModel<GetItemDto>> AddItemtorevs(AddItemDto itemDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoV2>> AddItemtorev(ItemToRevsDto itemDto, bool trackChanges);
        Task<ServiceResponseModel<string>> BulkUploadItem(BulkUploadItemDto model, bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoV2>> UpdateItem(string itemId, string staffId, UpdateItemDtoV2 model);
        Task<ServiceResponseModel<GetItemDtoV2>> ToggleItem(string itemId);
        Task<ServiceResponseModel<GetItemOrderDto>> ReadyItem(string itemOrderId);
        Task<ServiceResponseModel<GetItemDtoV2>> AddSlideImages(string itemId, List<AddSlideImageDto> images);
        Task<ServiceResponseModel<GetItemDtoV2>> MigUpdateItem(string itemId, MigUpdateItemDtoV2 model);
        Task<ServiceResponseModel<GetKdsItemOrderDto>> FulfillItem(string itemOrderId);
        Task<ServiceResponseModel<GetItemOrderDto>> RejectItem(RejectItem rejectItem);
        Task<ServiceResponseModel<GetItemDtoV2>> AddCallCenter(string restaurantId, string sourceId, bool trackChanges);
        //Stock Services
        Task<Item> GetItemIncStockById(string revenueCenterId, string itemId, double quantity, bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoV2>> AddtoStock(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoV2>> DeleteMulti(bool trackChanges);
        Task<ServiceResponseModel<GetItemDtoV2>> FixItems(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetMultipleItemDtoV2>>> FixRecipes(string restaurantId, string revenueCenterId, bool trackChanges);

        //Task<ServiceResponseModel<GetItemOrderDto>> ReadyItem(string itemId, string itemPackageId, string itemParentId, string itemRecipeId);
    }
}
