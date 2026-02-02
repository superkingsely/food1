using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IRestaurantService
    {
        Task<ServiceResponseModel<List<GetRestaurantDto>>> GetAllRestaurants();
        Task<ServiceResponseModel<List<GetWhatsappResDto>>>GetWhatsappRestaurants();

        Task<ServiceResponseModel<GetRestaurantDto>> GetRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<GetWhatsappRestaurantDto>> GetFeaturedItems(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetRestaurantDto>> AddRestaurant(AddRestaurantDto restaurantDto, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> AddFeaturedItems(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetRestaurantDto>> UpdateRestaurant(string userId, string restaurantId, UpdateRestaurantDto model);
        Task<ServiceResponseModel<GetRestaurantDto>> UpdateRestaurantImage(string restaurantId, UpdateRestaurantImageDto model);

        Task<ServiceResponseModel<GetRestaurantDto>> ToggleRestaurant(string restaurantId);
        Task<ServiceResponseModel<GetRestaurantDto>> DisableKDS(string restaurantId);

        Task<ServiceResponseModel<GetRestaurantDto>> WorkHours(string restaurantId);
        Task StopJobForWrkHrs();
        Task InitiateUpdateWrkHrs(string restaurantId);

        Task<NewOfficeDashboardChart> GetDashboardSalesChart(DateTime todayDate, string restaurantId, string revenueCenterId);
        Task<OfficeDashboardChart> NewGetDashboardSalesChart(DateTime todayDate, string restaurantId, string revenueCenterId);
    }
}
