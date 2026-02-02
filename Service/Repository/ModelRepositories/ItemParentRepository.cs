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
    internal class ItemParentRepository : RepositoryBase<ItemParent>, IItemParentRepository
    {
        public ItemParentRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ItemParent>> AddItemParent(ItemParent itemParent, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(itemParent);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemParent>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == itemParent.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemParent>()
                {
                    Message = "Failed to create ItemParent",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<ItemParent>> AddMultipleItems(List<ItemParent> items, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(items);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemParent>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Items Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemParent>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParent( bool trackChanges)
        {
            var itemParent = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentSources)
                .ThenInclude(c => c.Source)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemParent.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "No content",
                    Data = new List<ItemParent>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemParent,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentByRestaurant(string restaurantId, bool isActive, bool trackChanges)
        {
            var itemParent = await ListAll(trackChanges)
            .Where(c => c.IsActive == true || c.IsActive == isActive)
            //.Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.ItemClass.RestaurantId == restaurantId)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenter.RestaurantId == restaurantId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item.RecipeParents)
                .Include(c => c.ParentSources)
                .ThenInclude(c => c.Source)
                .OrderByDescending(c => c.DateCreated)
                .AsSplitQuery()
                .ToListAsync();

            if (itemParent.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "No content",
                    Data = new List<ItemParent>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemParent,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var itemParent = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
            //.Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.RestaurantId == restaurantId)
                //.Where(c => c.ParentSources.Any(c => c.Source.Name == Sources.POS.ToString()))
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item.RecipeParents)
                .Include(c => c.ParentSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c=> c.ItemParent.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .AsSplitQuery()
                .ToListAsync();

            if (itemParent.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "No content",
                    Data = new List<ItemParent>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemParent,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentsByItemClass(string itemClassId, string revenueCenterId, bool isActive, string sourceId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
             .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.ItemClassId == itemClassId )
                .Where(c => (string.IsNullOrEmpty(sourceId) || c.ParentSources.Any(c => c.SourceId == sourceId)))
                //.Where(c => c.ItemClass.RevenueCenterId == revenueCenterId )
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.ItemClass)
                .Include(c => c.ParentSources)
                .ThenInclude(c => c.Source)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemParent>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentsByItemGroup(string itemGroup, string revenueCenterId, bool isActive, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
             .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.ItemGroup == itemGroup)
                .Include(c => c.RevenueCenters .Where(c => c.RevenueCenterId == revenueCenterId ))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.ParentSources)
                .ThenInclude(c => c.Source)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemParent>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public IQueryable<ItemParent> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<List<ItemParent>>> GetAllItemParentsBySource(string restaurantId, string sourceId, string revenueCenterId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.IsActive == true)
                //.Where(c => c.ParentSources.Any(c => c.SourceId == sourceId))
                .Where(c => string.IsNullOrEmpty(sourceId) || c.ParentSources.Any(c => c.SourceId == sourceId))
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId ))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item.RecipeParents)
                .Include(c => c.ParentSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c=> c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .AsSplitQuery()
                .ToListAsync();

                

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemParent>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemParent>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<ItemParent>> GetItemParent(string itemParentId, bool trackChanges)
        {
            //var itemParent = await FindByCondition(c => c.Id == itemParentId, trackChanges)
            var itemParent = await ListAll(trackChanges)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ItemsInParent)
                .ThenInclude(c => c.Item.RecipeParents)
                .Include(c => c.ParentSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.ParentSlideImages)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemParentId);

            if (itemParent is null)
            {
                return new ServiceResponseModel<ItemParent>()
                {
                    Message = "ItemParent not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemParent>()
                {
                    Data = itemParent,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemParent(ItemParent itemParent)
        {
            if (!await Delete(itemParent))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete itemParent"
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

        public async Task<ServiceResponseModel<ItemParent>> UpdateItemParent(ItemParent newItemParent, bool trackChanges)
        {
            await Update(newItemParent);
            return await GetItemParent(newItemParent.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<ItemParent>> UpdateParents(List<ItemParent> newItem, bool trackChanges)
        {
            var isAddedSuccessfully = await UpdateRange(newItem);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemParent>()
                {
                
                    Status = ResponseStatus.Success,
                    Message = "Parents Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemParent>()
                {
                    Message = "Failed to update Parents",
                    Status = ResponseStatus.Failed
                };
            }
        }
    }
}
