using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IRestaurantSettingService
    {
        Task<ServiceResponseModel<List<GetRestaurantSettingDto>>> GetAllRestaurantSetting(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetRestaurantSettingDto>> GetRestaurantSetting(string RestaurantSettingId, bool trackChanges);
        Task<ServiceResponseModel<GetRestaurantSettingDto>> GetByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetRestaurantSettingDto>> AddRestaurantSetting(AddRestaurantSettingDto RestaurantSettingDto, bool trackChanges);

        Task<ServiceResponseModel<GetRestaurantSettingDto>> UpdateRestaurantSetting(string RestaurantSettingId, UpdateRestaurantSettingDto model);

        Task<ServiceResponseModel<GetRestaurantSettingDto>> ToggleRestaurantSetting(string RestaurantSettingId);
    }
}
