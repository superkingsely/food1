using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IStoreLocationRepository
    {
        IQueryable<StoreLocation> ListStoreLocation(bool trackChanges);
        Task<ServiceResponseModel<List<StoreLocation>>> GetAllStoreLocations(bool trackChanges);
        Task<ServiceResponseModel<List<StoreLocation>>> GetAllStoreLocationsByRestaurant(string restaurantId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<StoreLocation>>> GetAllStoreLocationsByRev(string revId, bool trackChanges);

        Task<ServiceResponseModel<StoreLocation>> AddStoreLocation(StoreLocation StoreLocation, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveStoreLocation(StoreLocation StoreLocation);

        Task<ServiceResponseModel<StoreLocation>> GetStoreLocation(string StoreLocationId, bool trackChanges);

        Task<ServiceResponseModel<StoreLocation>> UpdateStoreLocation(StoreLocation newStoreLocation, bool trackChanges);
    }
}
