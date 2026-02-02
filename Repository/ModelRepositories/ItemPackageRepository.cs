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
    internal class ItemPackageRepository : RepositoryBase<ItemPackage>, IItemPackageRepository
    {
        public ItemPackageRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ItemPackage>> AddItemPackage(ItemPackage itemPackage, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(itemPackage);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemPackage>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == itemPackage.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPackage>()
                {
                    Message = "Failed to create ItemPackage",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<ItemPackage>> AddMultipleItems(List<ItemPackage> items, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(items);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemPackage>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Items Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPackage>()
                {
                    Message = "Failed to create item packages",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemPackage>>> GetAllItemPackage(bool trackChanges)
        {
            var itemPackage = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Include(c => c.PackageSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.PackageRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemPackage.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Message = "No content",
                    Data = new List<ItemPackage>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemPackage,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemPackage>>> GetAllItemPackageByRestaurant(string restaurantId, bool isActive, bool trackChanges)
        {
            var itemPackage = await ListAll(trackChanges)
            .Where(c => c.IsActive == true || c.IsActive == isActive)
            .Where(c => c.ItemClass.RestaurantId == restaurantId)
                // .Include(c => c.PackageSources)
                // .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenter.RestaurantId == restaurantId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                // .Include(c => c.Items)
                // .ThenInclude(c => c.Item)
                // .ThenInclude(c => c.PreparationAreas)
                // .ThenInclude(c => c.ItemPreparationArea)
                // .Include(c => c.ParentItems)
                // .ThenInclude(c => c.ItemParent)
                // .ThenInclude(c => c.ItemsInParent)
                // .ThenInclude(c => c.Item)
                // .ThenInclude(c => c.PreparationAreas)
                // .ThenInclude(c => c.ItemPreparationArea)
                // .Include(c => c.ParentItems)
                // .ThenInclude(c => c.ItemParent)
                // .ThenInclude(c => c.ParentRecipes)
                // .ThenInclude(c => c.ItemRecipe)
                // .ThenInclude(c => c.ItemsInRecipe)
                // .Include(c => c.PackageRecipes)
                // .ThenInclude(c => c.ItemRecipe)
                // .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemPackage.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Message = "No content",
                    Data = new List<ItemPackage>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemPackage,
                    Message = "success"
                };
            }
        }
        
        public async Task<ServiceResponseModel<List<ItemPackage>>> GetAllItemPackageByRevCenter(string restaurantId, string revenueCenterId,bool trackChanges)
        {
            var itemPackage = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
            //.Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.ItemClass.RestaurantId == restaurantId)
            .Where(c => c.PackageSources.Any(c => c.Source.Name == Sources.POS.ToString()))
                .Include(c => c.PackageSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.PackageRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
               .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.ToppingClass)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemPackage.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Message = "No content",
                    Data = new List<ItemPackage>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemPackage,
                    Message = "success"
                };
            }
        }

        public IQueryable<ItemPackage> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<List<ItemPackage>>> GetCallCenterPackages(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            var itemPackage = await ListAll(trackChanges)
            .Where(c => c.IsActive == true)
            .Where(c => c.RestaurantId == restaurantId)
            //.Include(c => c.PackageSources.Where(c => c.SourceId == sourceId))
            .Where(c => c.PackageSources.Any(c => c.SourceId == sourceId))
                .Include(c => c.PackageSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.PackageRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
               .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

                

            if (itemPackage.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Message = "No content",
                    Data = new List<ItemPackage>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemPackage,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemPackage>>> GetAllItemPackagesByItemClass(string itemClassId, string revenueCenterId, bool isActive, string sourceId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.ItemClassId == itemClassId )
                .Where(c => (string.IsNullOrEmpty(sourceId) || c.PackageSources.Any(c => c.SourceId == sourceId)))
                // .Where(c => c.ItemClass.RevenueCenters.Select(c => c.RevenueCenterId == revenueCenterId )
                .Include(c => c.PackageSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.PackageRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemPackage>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemPackage>>> GetAllPackageItemsByItemGroup(string itemGroup, string revenueCenterId, bool isActive, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.ItemGroup == itemGroup )
                .Include(c => c.PackageSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.PackageRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemPackage>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPackage>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<ItemPackage>> GetItemPackage(string itemPackageId, bool trackChanges)
        {
            //var itemPackage = await FindByCondition(c => c.Id == itemPackageId, trackChanges)
            var itemPackage = await ListAll(trackChanges)
                .Include(c => c.PackageSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .ThenInclude(c => c.Restaurant) 
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.ParentItems)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.PackageRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.ItemClass)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PackageSlideImages)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemPackageId);
                
            if (itemPackage is null)
            {
                return new ServiceResponseModel<ItemPackage>()
                {
                    Message = "ItemPackage not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPackage>()
                {
                    Data = itemPackage,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemPackage(ItemPackage itemPackage)
        {
            if (!await Delete(itemPackage))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete itempackage"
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

        public async Task<ServiceResponseModel<ItemPackage>> UpdateItemPackage(ItemPackage newItemPackage, bool trackChanges)
        {
            await Update(newItemPackage);
            return await GetItemPackage(newItemPackage.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<ItemPackage>> UpdatePackages(List<ItemPackage> newItem, bool trackChanges)
        {
            var isAddedSuccessfully = await UpdateRange(newItem);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemPackage>()
                {
                
                    Status = ResponseStatus.Success,
                    Message = "Packages Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPackage>()
                {
                    Message = "Failed to update Packages",
                    Status = ResponseStatus.Failed
                };
            }
        }
    }
}
