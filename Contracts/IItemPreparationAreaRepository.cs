using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IItemPreparationAreaRepository
    {
        Task<ServiceResponseModel<List<ItemPreparationArea>>> GetAllPreparationAreas(bool trackChanges);
        Task<ServiceResponseModel<List<ItemPreparationArea>>> GetAllPrepAreaByRestaurant(string restaurantId, bool isActive, bool trackChanges);
        Task<ServiceResponseModel<List<ItemPreparationArea>>> GetAllPrepAreaByRevenueCenter(string revenueCenterId, bool isActive, bool trackChanges);

        Task<ServiceResponseModel<ItemPreparationArea>> AddItemPreparationArea(ItemPreparationArea itemPreparationArea, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveItemPreparationArea(ItemPreparationArea itemPreparationArea);

        Task<ServiceResponseModel<ItemPreparationArea>> GetItemPreparationArea(string itemPreparationAreaId, bool trackChanges);
        Task<ServiceResponseModel<ItemPreparationArea>> GetByRevCenter(string revCenterId, bool trackChanges);

        Task<ServiceResponseModel<ItemPreparationArea>> UpdateItemPreparationArea(ItemPreparationArea itemPreparationArea, bool trackChanges);
    }
}
