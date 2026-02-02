using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IRevenueCenterRepository
    {
        Task<ServiceResponseModel<List<RevenueCenter>>> GetAllRevenueCenters(bool trackChanges);

        Task<ServiceResponseModel<RevenueCenter>> AddRevenueCenter(RevenueCenter revenueCenter, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveRevenueCenter(RevenueCenter revenueCenter);

        Task<ServiceResponseModel<RevenueCenter>> GetRevenueCenter(string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<RevenueCenter>> GetRevByName(string name, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<RevenueCenter>>> GetAllRevenueCentersByRestaurant(string restaurantId, bool isActive, bool trackChanges);

        Task<ServiceResponseModel<RevenueCenter>> UpdateRevenueCenter(RevenueCenter newRevenueCenter, bool trackChanges);

    }
}
