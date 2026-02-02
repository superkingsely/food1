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
    internal class ItemRecipeRepository : RepositoryBase<ItemRecipe>, IItemRecipeRepository
    {
        public ItemRecipeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ItemRecipe>> AddItemRecipe(ItemRecipe itemRecipe, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(itemRecipe);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemRecipe>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == itemRecipe.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemRecipe>()
                {
                    Message = "Failed to create ItemRecipe",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<ItemRecipe>> AddMultipleItems(List<ItemRecipe> items, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(items);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemRecipe>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Items Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemRecipe>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<ItemRecipe> ListItemRecipes(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipe(bool trackChanges)
        {
            var itemRecipe = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemsInRecipe)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.ItemClass)
                .Include(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemRecipe.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Message = "No content",
                    Data = new List<ItemRecipe>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemRecipe,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipeByRestaurant(string restaurantId,bool trackChanges)
        {
            var itemRecipe = await ListAll(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.IsActive == true)
                // .Include(c => c.RevenueCenters)
                // .ThenInclude(c => c.RevenueCenter)
                //.ThenInclude(c => c.Restaurant)
                // .Include(c => c.Restaurant)
                // .Include(c => c.ItemsInRecipe)
                // .ThenInclude(c => c.Item)
                // .ThenInclude(c => c.PreparationAreas)
                // .ThenInclude(c => c.ItemPreparationArea)
                // .Include(c => c.Sources)
                // .ThenInclude(c => c.Source)
                //.Include(c => c.UnitOfMeasurement)
                .Include(c => c.ItemClass)
                // .Include(c => c.PreparationAreas)
                // .ThenInclude(c => c.ItemPreparationArea)
                //.ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemRecipe.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Message = "No content",
                    Data = new List<ItemRecipe>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemRecipe,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipeByRevCenter(string restaurantId, string revenueCenterId,bool trackChanges)
        {
            var itemRecipe = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
            .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemsInRecipe)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.ItemClass)
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemRecipe.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Message = "No content",
                    Data = new List<ItemRecipe>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemRecipe,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipesByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.ItemGroup == itemGroup )
                .Where(c => c.IsActive == true)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemsInRecipe)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.ItemClass)
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemRecipe>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipesByItemClass(string itemClassId, string revenueCenterId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.ItemClassId == itemClassId )
                //.Where(c => c.ItemClass.RevenueCenterId == revenueCenterId )
                .Where(c => c.IsActive == true)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemsInRecipe)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.ItemClass)
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemRecipe>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemRecipe>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<ItemRecipe>> GetItemRecipe(string itemRecipeId, bool trackChanges)
        {
            //var itemRecipe = await FindByCondition(c => c.Id == itemRecipeId, trackChanges)
            var itemRecipe = await ListAll(trackChanges)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemsInRecipe)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.ItemClass)
                .Include(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemRecipeId);

            if (itemRecipe is null)
            {
                return new ServiceResponseModel<ItemRecipe>()
                {
                    Message = "ItemRecipe not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemRecipe>()
                {
                    Data = itemRecipe,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemRecipe(ItemRecipe itemRecipe)
        {
            if (!await Delete(itemRecipe))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete itemRecipe"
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

        public async Task<ServiceResponseModel<ItemRecipe>> UpdateItemRecipe(ItemRecipe newItemRecipe, bool trackChanges)
        {
            await Update(newItemRecipe);
            return await GetItemRecipe(newItemRecipe.Id, trackChanges);
        }
    }
}
