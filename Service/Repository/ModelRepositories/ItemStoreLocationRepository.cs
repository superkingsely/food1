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
    internal class ItemStoreLocationRepository : RepositoryBase<ItemStoreLocation>, IItemStoreLocationRepository
    {
        public ItemStoreLocationRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<ItemStoreLocation>> AddItemStoreLocation(ItemStoreLocation itemStoreLocation, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(itemStoreLocation);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == itemStoreLocation.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Message = "Failed to create Item Store Location",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<ItemStoreLocation>> AddStock(ItemStoreLocation itemStock, double quantity, bool trackChanges)
        {
            if (itemStock is null)
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Message = "Stock Cannot Be Null",
                    Status = ResponseStatus.Failed
                };
            }

            itemStock.AvailableQuantity += quantity;

            return await UpdateItemStoreLocation(itemStock, trackChanges);
            
        }

        public async Task<ServiceResponseModel<ItemStoreLocation>> RemoveStock(ItemStoreLocation itemStock, double quantity, bool trackChanges)
        {
            if (itemStock is null)
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Message = "Stock Cannot Be Null",
                    Status = ResponseStatus.Failed
                };
            }

            itemStock.AvailableQuantity -= quantity;
            itemStock.LastModifiedDate = DateTime.UtcNow;

            return await UpdateItemStoreLocation(itemStock, trackChanges);
            
        }

        public async Task<ServiceResponseModel<ItemStoreLocation>> AddItemStoreLocations(List<ItemStoreLocation> itemStoreLocation, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(itemStoreLocation);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == itemStoreLocation.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Message = "Failed to create Item Store Locations",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemStoreLocation>>> GetAllItemStoreLocation(bool trackChanges)
        {
            var staff = await ListAll(trackChanges)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurementRelationship)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(staff.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemStoreLocation>>()
                {
                    Message = "No content",
                    Data = new List<ItemStoreLocation>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemStoreLocation>>()
                {
                    Status = ResponseStatus.Success,
                    Data = staff,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemStoreLocation>>> GetAllItemStoreLocations(string restaurantId, string locationId, bool trackChanges)
        {
            var staff = await ListAll(trackChanges)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurementRelationship)
                .Where(c => c.RestaurantId == restaurantId
                && (string.IsNullOrEmpty(locationId) || c.StoreLocationId == locationId))
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(staff.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemStoreLocation>>()
                {
                    Message = "No content",
                    Data = new List<ItemStoreLocation>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemStoreLocation>>()
                {
                    Status = ResponseStatus.Success,
                    Data = staff,
                    Message = "success"
                };
            }
        }

        public IQueryable<ItemStoreLocation> ListItemStoreLocation(bool trackChanges)
        {
            return ListAll(trackChanges)
            .Include(c => c.StoreLocation)
            .Include(c => c.UnitOfMeasurement)
            .Include(c => c.UnitOfMeasurementRelationship)
            .Include(c => c.Restaurant);
        }
        public IQueryable<ItemStoreLocation> ListItemStock(string restaurantId, string storeLocationId, string itemGroup, bool trackChanges)
        {
            return ListAll(trackChanges)
            .Where(c => c.IsActive
            && c.Item.IsActive)
             .Include(c => c.Item)
             .ThenInclude(c => c.InventoryUOM)
             .Include(c => c.Item)
             .ThenInclude(c => c.UnitOfMeasurement)
                       .Include(c => c.StoreLocation)
                       .Include(c => c.UnitOfMeasurement)
                       .Include(c => c.UnitOfMeasurementRelationship)
                       .Include(c => c.Restaurant)
                       .Where(c => c.RestaurantId == restaurantId
                       && (string.IsNullOrEmpty(storeLocationId) || c.StoreLocationId == storeLocationId)
                       && (string.IsNullOrEmpty(itemGroup) || c.Item.ItemGroup == itemGroup))
                       .OrderBy(c => c.DateCreated);
        }

        public IQueryable<ItemStoreLocation> StockTakeItems(string restaurantId, string storeLocationId, bool trackChanges)
        {
            return ListAll(trackChanges)
            .Where(c => c.IsActive
            && c.Item.IsActive)
             .Include(c => c.Item)
                       .Include(c => c.StoreLocation)
                       .Include(c => c.UnitOfMeasurement)
                       .Include(c => c.UnitOfMeasurementRelationship)
                       .Include(c => c.Restaurant)
                       .Where(c => c.RestaurantId == restaurantId
                        && (string.IsNullOrEmpty(storeLocationId) || c.StoreLocationId == storeLocationId))
                       .OrderBy(c => c.DateCreated)
                       ;
        }

        public IQueryable<ItemStoreLocation> TransformationItems(string restaurantId, string storeLocationId, bool trackChanges)
        {
            return ListAll(trackChanges)
            .Where(c => c.IsActive
            && c.Item.IsActive)
             .Include(c => c.Item)
                       .Include(c => c.StoreLocation)
                       .Include(c => c.UnitOfMeasurement)
                       .Include(c => c.UnitOfMeasurementRelationship)
                       .Include(c => c.Restaurant)
                       .Where(c => c.RestaurantId == restaurantId
                        && (string.IsNullOrEmpty(storeLocationId) || c.StoreLocationId == storeLocationId))
                        .Where(c => c.Item.ItemGroup != ItemGroup.Recipe.ToString())
                       .OrderBy(c => c.DateCreated);
        }

        public async Task<ServiceResponseModel<List<ItemStoreLocation>>> GetAllItemStoreLocationByRestaurant(string restaurantId, bool isActive, bool trackChanges)
        {
            var staff = await ListAll(trackChanges)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurementRelationship)
                .Include(c => c.UnitOfMeasurement)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(staff.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemStoreLocation>>()
                {
                    Message = "No content",
                    Data = new List<ItemStoreLocation>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemStoreLocation>>()
                {
                    Status = ResponseStatus.Success,
                    Data = staff,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<ItemStoreLocation>> GetByItemId(string storeLocationId, string itemId, bool trackChanges)
        {
            var itemStoreLocation = await ListAll(trackChanges)
                .Include(c => c.Item.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .Include(c => c.UnitOfMeasurementRelationship)
                .Where(c => c.StoreLocationId == storeLocationId)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.ItemId == itemId);

            if(itemStoreLocation is null)
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Message = "Item Store Location not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Data = itemStoreLocation,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<ItemStoreLocation>> GetItemStoreLocation(string itemStoreLocationId, bool trackChanges)
        {
            var itemStoreLocation = await ListAll(trackChanges)
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurementRelationship)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemStoreLocationId);
               

            if(itemStoreLocation is null)
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Message = "Item Store Location not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Data = itemStoreLocation,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemStoreLocation(ItemStoreLocation uom)
        {
            if(!await Delete(uom))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete item store location"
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

        public async Task<ServiceResponseModel<ItemStoreLocation>> UpdateItemStoreLocation(ItemStoreLocation newItemStoreLocation, bool trackChanges)
        {
            await Update(newItemStoreLocation);
            return await GetItemStoreLocation(newItemStoreLocation.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<ItemStoreLocation>> UpdateItemStoreLocations(List<ItemStoreLocation> newItemStoreLocations, bool trackChanges)
        {
            if(newItemStoreLocations.Count() <= 0)
            {
                return new ServiceResponseModel<ItemStoreLocation>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Items Cannot Be Empty"
                };
            }

            foreach(var items in newItemStoreLocations)
            {
                var result = await Update(items);
                {
                    if(result is false)
                    {
                        return new ServiceResponseModel<ItemStoreLocation>()
                        {
                            Status = ResponseStatus.Failed,
                            Message = "Failed To Update An Item"
                        };
                    }
                }
            }

            return new ServiceResponseModel<ItemStoreLocation>()
            {
                Status = ResponseStatus.Success,
                Message = "Updated Successfully"
            };
          
        }

        
    }
}
