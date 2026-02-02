using Entities.DataTransferObjects;

namespace Service.Contracts
{
    public interface IItemPackageService
    {
        Task<ServiceResponseModel<List<SearchPackageByName>>> GetByName(string restaurantId, string name, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> GetAllPackages();
        Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> POSGetAllItemPackageByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> GetCallCenterPackages(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<GetPkgSlideItemDto>>> GetSlideCallCenterPackages(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<GetItemPackageDto>> AddPackageSlideImages(string itemPackageId, List<AddSlideImageDto> images);
        Task<ServiceResponseModel<GetItemPackageDto>> MigSlideImages(string itemPackageId, MigPackageImages model);
        Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> CachedGetCallCenterPackages(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemPackageDto>>> GetAllItemPackageByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemPackageDto>>> GetAllItemPackageByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemPackageDto>>> GetAllItemPackagesByItemClass(string itemClassId, string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemPackageDto>>> GetAllItemPackagesByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<GetItemPackageDto>> GetItemPackage(string itemPackageId, bool trackChanges);

        Task<ServiceResponseModel<GetItemPackageDto>> AddItemPackage(AddItemPackageDtoV2 model, bool trackChanges);
        Task<ServiceResponseModel<GetItemPackageDto>> AddMultipleItemPackage(List<AddItemPackageDto> itemPackageDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemPackageDtoV2>> AddItemPackageToRevs(ItemToRevsDto itemDto, bool trackChanges);

        Task<ServiceResponseModel<GetItemPackageDto>> AddItemToPackage(string itemPackageId, List<AddPackageItemDto> model, bool trackChanges);
        Task<ServiceResponseModel<GetItemPackageDto>> AddParentItemToPackage(string itemPackageId, List<AddPackageParentItemDto> model, bool trackChanges);
        Task<ServiceResponseModel<GetItemPackageDto>> AddRecipeItemToPackage(string itemPackageId, List<AddPackageRecipeItemDto> model, bool trackChanges);

        Task<ServiceResponseModel<GetItemPackageDto>> UpdateItemPackage(string itemPackageId, UpdatePackageItemDto model);

        Task<ServiceResponseModel<GetItemPackageDto>> ToggleItemPackage(string itemPackageId);

        Task<ServiceResponseModel<bool>> RemoveItemPackage(string itemPackageId);
    }
}
