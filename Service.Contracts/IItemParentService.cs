using Entities.DataTransferObjects;

namespace Service.Contracts
{
    public interface IItemParentService
    {
        Task<ServiceResponseModel<List<SearchParentByName>>> GetByName(string restaurantId, string name, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemParentDto>>> GetAllParents();
        Task<ServiceResponseModel<List<GetOfficeItemParentDto>>> GetAllItemParentsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemParentDto>>> GetAllItemParentsByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemParentDto>>> POSGetAllItemParentsByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemParentDto>>> GetAllItemParentsByItemClass(string itemClassId, string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemParentDto>>> GetAllItemParentsByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemParentDto>>> GetAllItemParentsBySource(string restaurantId, string sourceId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetParSlideItemDto>>> GetAllSlideItemParentsBySource(string restaurantId, string sourceId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemParentDto>>> CachedGetAllItemParentsBySource(string restaurantId, string sourceId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<GetItemParentDto>> AddParentSlideImages(string itemParentId, List<AddSlideImageDto> images);
        Task<ServiceResponseModel<GetItemParentDto>> MigParentImages(string itemParentId, MigParentImages model);

        Task<ServiceResponseModel<GetItemParentDto>> GetItemParent(string itemParentId, bool trackChanges);

        Task<ServiceResponseModel<GetItemParentDto>> AddItemParent(AddItemParentDtoV2 model, bool trackChanges);
        Task<ServiceResponseModel<GetItemParentDto>> AddMultipleItemParent(List<AddItemParentDto> itemParentDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemParentDto>> AddItemParentToRevs(ItemToRevsDto itemParentDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemParentDto>> AddItemToParent(string itemParentId, List<AddParentItemDto> model, bool trackChanges);
        Task<ServiceResponseModel<GetItemParentDto>> AddRecipeToParent(string itemParentId, List<AddParentRecipeDto> model, bool trackChanges);

        Task<ServiceResponseModel<GetItemParentDto>> UpdateItemParent(string itemParentId, UpdateParentItemDto model);

        Task<ServiceResponseModel<GetItemParentDto>> ToggleItemParent(string itemParentId);

        Task<ServiceResponseModel<bool>> RemoveItemParent(string itemParentId);
    }
}
