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
    public class ItemPreparationAreaRepository : RepositoryBase<ItemPreparationArea>, IItemPreparationAreaRepository
    {
        public ItemPreparationAreaRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ItemPreparationArea>> AddItemPreparationArea(ItemPreparationArea itemPreparationArea, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(itemPreparationArea);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemPreparationArea>()
                {
                    Data = await FindByCondition(c => c.Id == itemPreparationArea.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPreparationArea>()
                {
                    Message = "Failed to create item preparation area",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemPreparationArea>>> GetAllPreparationAreas(bool trackChanges)
        {
            var itemPreparationAreas = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(itemPreparationAreas.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPreparationArea>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemPreparationArea>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPreparationArea>>()
                {
                    Message = "success",
                    Data = itemPreparationAreas,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemPreparationArea>>> GetAllPrepAreaByRestaurant(string restaurantId, bool isActive, bool trackChanges)
        {
            var itemPreparationArea = await ListAll(trackChanges)
                .Where(c => c.RevenueCenter.RestaurantId == restaurantId )
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Include(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemPreparationArea.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPreparationArea>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemPreparationArea>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPreparationArea>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemPreparationArea
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemPreparationArea>>> GetAllPrepAreaByRevenueCenter(string revenueCenterId, bool isActive, bool trackChanges)
        {
            var itemPreparationAreas = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Where(c => c.RevenueCenterId == revenueCenterId )
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemPreparationAreas.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPreparationArea>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemPreparationArea>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPreparationArea>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemPreparationAreas
                };
            }
        }

        public async Task<ServiceResponseModel<ItemPreparationArea>> GetItemPreparationArea(string itemPreparationAreaId, bool trackChanges)
        {
            //var itemPreparationArea = await FindByCondition(c => c.Id == itemPreparationAreaId, trackChanges)
             var itemPreparationArea = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemPreparationAreaId);

            if(itemPreparationArea is null)
            {
                return new ServiceResponseModel<ItemPreparationArea>()
                {
                    Message = "Item preparation area not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPreparationArea>()
                {
                    Data = itemPreparationArea,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<ItemPreparationArea>> GetByRevCenter(string revCenterId, bool trackChanges)
        {
             var itemPreparationArea = await ListAll(trackChanges)
                .Include(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId);

            if(itemPreparationArea is null)
            {
                return new ServiceResponseModel<ItemPreparationArea>()
                {
                    Message = "Item preparation area not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPreparationArea>()
                {
                    Data = itemPreparationArea,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemPreparationArea(ItemPreparationArea itemPreparationArea)
        {
            if (!await Delete(itemPreparationArea))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete item preparation area",
                    Data = false
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Data = true,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<ItemPreparationArea>> UpdateItemPreparationArea(ItemPreparationArea itemPreparationArea, bool trackChanges)
        {
            await Update(itemPreparationArea);
            return await GetItemPreparationArea(itemPreparationArea.Id, trackChanges);
        }
    }
}
