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
    internal class StoreLocationRepository : RepositoryBase<StoreLocation>, IStoreLocationRepository
    {
        public StoreLocationRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<StoreLocation>> AddStoreLocation(StoreLocation storeLocation, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(storeLocation);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StoreLocation>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == storeLocation.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<StoreLocation>()
                {
                    Message = "Failed to create StoreLocation",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<StoreLocation> ListStoreLocation(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<List<StoreLocation>>> GetAllStoreLocations(bool trackChanges)
        {
            var storeLocation = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (storeLocation.Count <= 0)
            {
                return new ServiceResponseModel<List<StoreLocation>>()
                {
                    Message = "No content",
                    Data = new List<StoreLocation>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<StoreLocation>>()
                {
                    Status = ResponseStatus.Success,
                    Data = storeLocation,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<StoreLocation>>> GetAllStoreLocationsByRestaurant(string restaurantId, bool isActive, bool trackChanges)
        {
            var storeLocation = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (storeLocation.Count <= 0)
            {
                return new ServiceResponseModel<List<StoreLocation>>()
                {
                    Message = "No content",
                    Data = new List<StoreLocation>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<StoreLocation>>()
                {
                    Status = ResponseStatus.Success,
                    Data = storeLocation,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<StoreLocation>>> GetAllStoreLocationsByRev(string revId, bool trackChanges)
        {
            var storeLocation = await ListAll(trackChanges)
                .Where(c => c.RevenueCenterId == revId)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (storeLocation.Count <= 0)
            {
                return new ServiceResponseModel<List<StoreLocation>>()
                {
                    Message = "No content",
                    Data = new List<StoreLocation>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<StoreLocation>>()
                {
                    Status = ResponseStatus.Success,
                    Data = storeLocation,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<StoreLocation>> GetStoreLocation(string storeLocationId, bool trackChanges)
        {
            //var storeLocation = await FindByCondition(c => c.Id == storeLocationId, trackChanges);
             var storeLocation = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == storeLocationId);

            if (storeLocation is null)
            {
                return new ServiceResponseModel<StoreLocation>()
                {
                    Message = "StoreLocation not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<StoreLocation>()
                {
                    Data = storeLocation,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveStoreLocation(StoreLocation storeLocation)
        {
            if (!await Delete(storeLocation))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Store Location"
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

        public async Task<ServiceResponseModel<StoreLocation>> UpdateStoreLocation(StoreLocation newStoreLocation, bool trackChanges)
        {
            await Update(newStoreLocation);
            return await GetStoreLocation(newStoreLocation.Id, trackChanges);
        }
    }
}
