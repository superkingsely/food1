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
    public class ItemRepository : RepositoryBase<Item>, IItemRepository
    {
        private readonly RepositoryContext context;
        public ItemRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            context = repositoryContext;

        }

        public async Task<ServiceResponseModel<Item>> AddItem(Item item, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(item);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Item>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == item.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Item>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<Item>> AddMultipleItems(List<Item> items, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(items);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Item>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Items Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<Item>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<Item> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<List<Item>>> GetAllItems(bool trackChanges)
        {
            var Items = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Include(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations)
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                // .ThenInclude(c => c.Item)
                // .ThenInclude(c => c.PreparationAreas)
                // .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                // .ThenInclude(c => c.ParentRecipes)
                // .ThenInclude(c => c.ItemRecipe)
                // .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .AsSplitQuery()
                .ToListAsync();

            if (Items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = Items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetAllItemsByRestaurant(string restaurantId, bool isActive, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.RestaurantId == restaurantId)
                // .Include(c => c.PreparationAreas)
                // .ThenInclude(c => c.ItemPreparationArea)
                // .ThenInclude(c => c.RevenueCenter)
                // .Include(c => c.Sources)
                // .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                // .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .Include(c => c.InventoryUOM)
                // .Include(c => c.Vendors)
                // .ThenInclude(c => c.Vendor)
                // .Include(c => c.StoreLocations)
                // .ThenInclude(c => c.StoreLocation)
                // .ThenInclude(c => c.RevenueCenter)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> WhatsappItems(string restaurantId, bool isActive, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.Sources.Any(c => c.Source.Name == "Whatsapp"))
                // .Include(c => c.PreparationAreas)
                // .ThenInclude(c => c.ItemPreparationArea)
                // .ThenInclude(c => c.RevenueCenter)
                // .Include(c => c.Sources)
                // .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                // .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                // .Include(c => c.Vendors)
                // .ThenInclude(c => c.Vendor)
                // .Include(c => c.StoreLocations)
                // .ThenInclude(c => c.StoreLocation)
                // .ThenInclude(c => c.RevenueCenter)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> WhatsappItemsByClass(string restaurantId, string itemclassId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.Sources.Any(c => c.Source.Name.ToLower() == "whatsapp"))
                .Where(c => c.ItemClassId == itemclassId)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ItemClass)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> TransformableItems(string restaurantId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.IsTransformable == true)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ItemClass)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.StoreLocations)
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetStockItemsByRestaurant(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.ItemGroup != ItemGroup.Recipe.ToString())
                .Include(c => c.RevenueCenters.Where(c => string.IsNullOrEmpty(c.RevenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ItemClass)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .Include(c => c.InventoryUOM)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetSingItemsByRev(string restaurantId, string revenueCenterId, bool isActive, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.ItemGroup != ItemGroup.Component.ToString())
                .Where(c => c.ItemGroup != ItemGroup.Sundry.ToString())
                //.Where(c => c.ItemGroup != ItemGroup.Recipe.ToString())
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations.Where(c => c.StoreLocation.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetSingItemsByRes(string restaurantId, bool isActive, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.RestaurantId == restaurantId )
                // .Where(c => c.ItemGroup != ItemGroup.Component.ToString())
                // .Where(c => c.ItemGroup != ItemGroup.Sundry.ToString())
                //.Where(c => c.ItemGroup != ItemGroup.Recipe.ToString())
                .Include(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations)
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .AsSplitQuery()
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetRecipeItemsByRes(string restaurantId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.ItemGroup == ItemGroup.Recipe.ToString())
                .Include(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.StoreLocations)
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetComponentItemsByRes(string restaurantId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.ItemGroup != ItemGroup.Recipe.ToString())
                .Include(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations)
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetAllItemsByRevenueCenter(string restaurantId, string revenueCenterId, bool isActive, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.RestaurantId == restaurantId )
                //.Where(c => c.ItemGroup == ItemGroup.Component.ToString())
                .Where(c => c.ItemGroup != ItemGroup.Sundry.ToString())
                .Where(c => c.IsActive == true)
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations.Where(c => c.StoreLocation.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> POSGetAllItemsByRevenueCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                //.Where(c => c.IsActive)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.ItemGroup != ItemGroup.Component.ToString())
                .Where(c => c.ItemGroup != ItemGroup.Sundry.ToString())
                .Where(c => c.IsActive == true)
                .Where(c => c.Sources.Any(c => c.Source.Name == Sources.POS.ToString()))
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations.Where(c => c.StoreLocation.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetCallCenterItems(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                //.Where(c => c.IsActive)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.ItemGroup != ItemGroup.Component.ToString())
                .Where(c => c.ItemGroup != ItemGroup.Sundry.ToString())
                .Where(c => c.IsActive == true)
                .Include(c => c.Sources.Where(c => c.SourceId == sourceId))
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations.Where(c => c.StoreLocation.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetAllItemsByItemClass(string itemClassId, string revenueCenterId, bool isActive, string sourceId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.ItemClassId == itemClassId )
                .Where(c => (string.IsNullOrEmpty(sourceId) || c.Sources.Any(c => c.SourceId == sourceId)))
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations.Where(c => c.StoreLocation.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetAllItemsByItemGroup(string itemGroup, string revenuCenterId, bool isActive, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == isActive)
                .Where(c => c.ItemGroup == itemGroup )
                //.Where(c => c.RevenueCenterId == revenuCenterId )
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenuCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenuCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations.Where(c => c.StoreLocation.RevenueCenterId == revenuCenterId))
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }
        public async Task<ServiceResponseModel<List<Item>>> GetAllItemsByClassGroup(string itemClassId, string revenueCenterId,  string itemGroup, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Where(c => c.ToppingClassId == itemClassId)
                .Where(c => (string.IsNullOrEmpty(itemGroup) || c.ItemGroup == itemGroup))
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations.Where(c => c.StoreLocation.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

        public async Task<ServiceResponseModel<List<Item>>> GetAllItemsBySource(string sourceId, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var items = await ListAll(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.ItemGroup != ItemGroup.Component.ToString())
                .Where(c => c.ItemGroup != ItemGroup.Sundry.ToString())
                .Where(c => (string.IsNullOrEmpty(sourceId) || c.Sources.Any(c => c.SourceId == sourceId)))
                .Include(c => c.PreparationAreas.Where(c => c.ItemPreparationArea.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations.Where(c => c.StoreLocation.RevenueCenterId == revenueCenterId))
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .Include(c => c.SlideImages)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.ItemPreparationArea)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (items.Count <= 0)
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Item>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Item>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = items
                };
            }
        }

    

        public async Task<ServiceResponseModel<Item>> GetItem(string itemId, bool trackChanges)
        {
            //var item = await FindByCondition(c => c.Id == itemId, trackChanges);
            var item = await ListAll(trackChanges)
                //.Where(c => c.IsActive)
                .Include(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations)
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .Include(c => c.InventoryUOM)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item.InventoryUOM)
                .Include(c => c.SlideImages)
                .AsSplitQuery()
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemId);
                

            if (item is null)
            {
                return new ServiceResponseModel<Item>()
                {
                    Message = "Item not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Item>()
                {
                    Data = item,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Item>> GetItemByName(string name, string restaurantId, bool trackChanges)
        { 
           // var item = await FindByCondition(c => c.Name == name && c.RevenueCenterId == revenueCenterId, trackChanges);
            var item = await ListAll(trackChanges)
               .Where(c => c.IsActive)
                .Include(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Sources)
                .ThenInclude(c => c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Restaurant)
                .Include(c => c.ItemClass)
                .Include(c => c.Vendors)
                .ThenInclude(c => c.Vendor)
                .Include(c => c.StoreLocations)
                .ThenInclude(c => c.StoreLocation)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody)
                .ThenInclude(c => c.UnitOfMeasurement)
                .Include(c => c.Components)
                .ThenInclude(c => c.ItemBody.Item)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemsInParent)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.PreparationAreas)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ParentRecipes)
                .ThenInclude(c => c.ItemRecipe)
                .ThenInclude(c => c.ItemsInRecipe)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.RecipeParents)
                .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
                .Include(c => c.ToppingClass)
                .AsSplitQuery()
              .OrderByDescending(c => c.DateCreated)
              .AsSplitQuery()
              //.Where(c => c.Name == name && c.RevenueCenterId == revenueCenterId)
              .FirstOrDefaultAsync(c => c.Name == name && c.ItemClass.RestaurantId == restaurantId );

            if (item is null)
            {
                return new ServiceResponseModel<Item>()
                {
                    Message = "Item not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Item>()
                {
                    Data = item,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItem(Item item)
        {
            if (!await Delete(item))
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

        public async Task<ServiceResponseModel<bool>> RemoveItems(List<Item> items)
        {
            if (!await DeleteRange(items))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete range"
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

        public async Task<ServiceResponseModel<Item>> UpdateItem(Item newItem, bool trackChanges)
        {
            // context.Database.SetCommandTimeout(600); // 10 minutes
            // await context.SaveChangesAsync();
            await Update(newItem);
            return await GetItem(newItem.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<Item>> UpdateItems(List<Item> newItem, bool trackChanges)
        {
            var isAddedSuccessfully = await UpdateRange(newItem);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Item>()
                {
                
                    Status = ResponseStatus.Success,
                    Message = "Items Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<Item>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }
    }
}
