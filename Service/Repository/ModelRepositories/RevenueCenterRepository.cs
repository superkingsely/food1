using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class RevenueCenterRepository : RepositoryBase<RevenueCenter>, IRevenueCenterRepository
    {
        public RevenueCenterRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<RevenueCenter>> AddRevenueCenter(RevenueCenter revenueCenter, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(revenueCenter);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<RevenueCenter>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == revenueCenter.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<RevenueCenter>()
                {
                    Message = "Failed to create revenueCenter",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<RevenueCenter>> GetRevByName(string name, string restaurantId, bool trackChanges)
        { 
            var item = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
              .FirstOrDefaultAsync(c => c.Name == name && c.RestaurantId == restaurantId );

            if (item is null)
            {
                return new ServiceResponseModel<RevenueCenter>()
                {
                    Message = "Item not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<RevenueCenter>()
                {
                    Data = item,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<RevenueCenter>>> GetAllRevenueCenters(bool trackChanges)
        {
            var revenueCenters = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (revenueCenters.Count <= 0)
            {
                return new ServiceResponseModel<List<RevenueCenter>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RevenueCenter>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<RevenueCenter>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = revenueCenters
                };
            }
        }

        public async Task<ServiceResponseModel<List<RevenueCenter>>> GetAllRevenueCentersByRestaurant(string restaurantId, bool isActive, bool trackChanges)
        {
            var centers = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (centers.Count <= 0)
            {
                return new ServiceResponseModel<List<RevenueCenter>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RevenueCenter>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<RevenueCenter>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = centers
                };
            }
        }

        public async Task<ServiceResponseModel<RevenueCenter>> GetRevenueCenter(string revenueCenterId, bool trackChanges)
        {
            //var revenueCenter = await FindByCondition(c => c.Id == revenueCenterId, trackChanges
            var revenueCenter = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .ThenInclude(c => c.RestaurantSetting)
                .Include(c => c.DeviceTokens)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == revenueCenterId);

            if (revenueCenter is null)
            {
                return new ServiceResponseModel<RevenueCenter>()
                {
                    Message = "RevenueCenter not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<RevenueCenter>()
                {
                    Data = revenueCenter,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveRevenueCenter(RevenueCenter revenueCenter)
        {
            if (!await Delete(revenueCenter))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }
        }

        public async Task<ServiceResponseModel<RevenueCenter>> UpdateRevenueCenter(RevenueCenter newRevenueCenter, bool trackChanges)
        {
            await Update(newRevenueCenter);
            return await GetRevenueCenter(newRevenueCenter.Id, trackChanges);
        }

    }
}
