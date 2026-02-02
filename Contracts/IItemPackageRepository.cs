using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IItemPackageRepository
    {
        IQueryable<ItemPackage> ListItems(bool trackChanges);
        Task<ServiceResponseModel<List<ItemPackage>>> GetAllItemPackage(bool trackChanges);
        Task<ServiceResponseModel<List<ItemPackage>>> GetAllItemPackageByRestaurant(string restaurantId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<ItemPackage>>> GetAllItemPackageByRevCenter(string restaurantId, string revenueCenterId,bool trackChanges);
        Task<ServiceResponseModel<List<ItemPackage>>> GetAllPackageItemsByItemGroup(string itemGroup, string revenueCenterId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<ItemPackage>>> GetAllItemPackagesByItemClass(string itemClassId, string revenueCenterId, bool isActive, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemPackage>>> GetCallCenterPackages(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges);

        Task<ServiceResponseModel<ItemPackage>> AddItemPackage(ItemPackage itemPackage, bool trackChanges);
        Task<ServiceResponseModel<ItemPackage>> AddMultipleItems(List<ItemPackage> items, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveItemPackage(ItemPackage itemPackage);

        Task<ServiceResponseModel<ItemPackage>> GetItemPackage(string itemPackageId, bool trackChanges);

        Task<ServiceResponseModel<ItemPackage>> UpdateItemPackage(ItemPackage newItemPackage, bool trackChanges);
        Task<ServiceResponseModel<ItemPackage>> UpdatePackages(List<ItemPackage> newItem, bool trackChanges);
    }
}
