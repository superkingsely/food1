using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IRevenueCenterService
    {
        Task<ServiceResponseModel<List<GetRevenueCenterDto>>> GetAllRevenueCenters();

        Task<ServiceResponseModel<GetRevenueCenterDto>> GetRevenueCenter(string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<GetZenbedCenterDto>> GetZenbedCenter(string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetRevenueCenterDto>>> GetAllRevenueCentersByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetZenbedCenterDto>>> GetAllZendbedCentersByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeRevenueCenterDto>>> GetOfficeRevCenters(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetRevenueCenterDto>> AddRevenueCenter(AddRevenueCenterDto revenueCenterDto, bool trackChanges);
        Task<ServiceResponseModel<GetRevenueCenterDto>> AddToken(string revenueCenterId, List<AddDeviceTokenDto> tokens);

        Task<ServiceResponseModel<GetRevenueCenterDto>> UpdateRevenueCenter(string userId, string revenueCenterId, UpdateRevenueCenterDto model);

        Task<ServiceResponseModel<GetRevenueCenterDto>> ToggleRevenueCenter(string revenueCenterId);
    }
}
