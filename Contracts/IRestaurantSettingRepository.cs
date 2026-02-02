using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IRestaurantSettingRepository
    {
        IQueryable<RestaurantSetting> ListAllRestaurantSetting ( bool trackChanges);
        Task<ServiceResponseModel<List<RestaurantSetting>>> GetAllRestaurantSettings(bool trackChanges);
        Task<ServiceResponseModel<List<RestaurantSetting>>> GetAllRestaurantSettingsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<RestaurantSetting>> AddRestaurantSetting(RestaurantSetting RestaurantSetting, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveRestaurantSetting(RestaurantSetting RestaurantSetting);

        Task<ServiceResponseModel<RestaurantSetting>> GetRestaurantSetting(string RestaurantSettingId, bool trackChanges);
        Task<ServiceResponseModel<RestaurantSetting>> GetByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<RestaurantSetting>> UpdateRestaurantSetting(RestaurantSetting RestaurantSetting, bool trackChanges);
    }
}
