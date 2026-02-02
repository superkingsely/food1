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
    internal class ItemClassRepository : RepositoryBase<ItemClass>, IItemClassRepository
    {
        public ItemClassRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ItemClass>> AddItemClass(ItemClass itemClass, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(itemClass);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemClass>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == itemClass.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemClass>()
                {
                    Message = "Failed to create ItemClass",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemClass>>> GetAllItemClass(bool trackChanges)
        {
            var itemClass = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
                .Include(c => c.RevenueCenters)
                .ThenInclude( c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemClass.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemClass>>()
                {
                    Message = "No content",
                    Data = new List<ItemClass>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemClass>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemClass,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemClass>>> GetAllClassByRestaurant(string restaurantId, bool trackChanges)
        {
            var itemClass = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
            .Where(c => c.RestaurantId == restaurantId )
                .Include(c => c.RevenueCenters)
                .ThenInclude( c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemClass.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemClass>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemClass>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemClass>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemClass
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemClass>>> GetAllClassByRevenueCenter(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            var itemClass = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.POSEnabled == true)
                .Where(c => (string.IsNullOrEmpty(sourceId) || c.Sources.Any(c => c.SourceId == sourceId)))
                //.Where(c => c.RevenueCenters.Select(c => c.RevenueCenterId).Equals(revenueCenterId))
                //.Where(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude( c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .ToListAsync();

            if (itemClass.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemClass>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemClass>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemClass>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemClass
                };
            }
        }

        public async Task<ServiceResponseModel<ItemClass>> GetItemClass(string itemClassId, bool trackChanges)
        {
            //var itemClass = await FindByCondition(c => c.Id == itemClassId, trackChanges);
            var itemClass = await ListAll(trackChanges) 
                .Include(c => c.RevenueCenters)
                .ThenInclude( c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemClassId);

            if (itemClass is null)
            {
                return new ServiceResponseModel<ItemClass>()
                {
                    Message = "ItemClass not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemClass>()
                {
                    Data = itemClass,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemClass(ItemClass itemClass)
        {
            if (!await Delete(itemClass))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete ItemClass"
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

        public async Task<ServiceResponseModel<ItemClass>> UpdateItemClass(ItemClass newItemClass, bool trackChanges)
        {
            await Update(newItemClass);
            return await GetItemClass(newItemClass.Id, trackChanges);
        }
    }
}
