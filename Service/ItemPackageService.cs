using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Entities.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ItemPackageService : IItemPackageService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMemoryCache _memoryCache;
        private readonly IMapper mapper;
        public ItemPackageService(IRepositoryManager repositoryManager, IMemoryCache memoryCache, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _memoryCache = memoryCache;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> AddItemPackage(AddItemPackageDtoV2 itemPackageDto, bool trackChanges)
        {

            var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(itemPackageDto.UnitOfMeasurementId, trackChanges);
            if (unitOfMeasurement.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "Unit Of Measurement Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            

            var itemPackageToAdd = new ItemPackage()
            {
                Name = itemPackageDto.Name.Trim(),
                //RevenueCenterId = itemPackageDto.RevenueCenterId,
                RestaurantId = itemPackageDto.RestaurantId,
                ItemType = itemPackageDto.ItemType,
                ItemGroup = itemPackageDto.ItemGroup,
                ItemClassId = itemPackageDto.ItemClassId,
                ToppingClassId = itemPackageDto.ToppingClassId,
                ToppingRequired = itemPackageDto.ToppingRequired,
                UnitOfMeasurementId = itemPackageDto.UnitOfMeasurementId,
                //ItemPreparationAreaId = itemPackageDto.ItemPreparationAreaId,
                //CostPrice = itemPackageDto.CostPrice,
                SellingPrice = itemPackageDto.SellingPrice,
                //ImageAltText = itemPackageDto.ImageAltText,
                ImageUrl = itemPackageDto.ImageUrl,
                SlideImage = itemPackageDto.SlideImage,
                Description = itemPackageDto.Description
                //VendorId = itemPackageDto.VendorId,
                //Unit = 1

            };

            if (itemPackageToAdd.SellingPrice < 0)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "Prices cannot be less than 0",
                    Status = ResponseStatus.Failed
                };
            }

            var itemPackageSourcesToAdd = new List<ItemPackageSource>();

            foreach (var source in itemPackageDto.PackageSources)
            {
                var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                if (existingSource.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Source Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemPackageSourcesToAdd.Add(new ItemPackageSource()
                {
                    ItemPackageId = itemPackageToAdd.Id,
                    SourceId = existingSource.Data.Id
                });

            }
            itemPackageToAdd.PackageSources = itemPackageSourcesToAdd;

            var packageItemsToAdd = new List<PackageItem>();

            foreach (var item in itemPackageDto.Items)
            {
                var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                packageItemsToAdd.Add(new PackageItem()
                {
                    Name = existingItem.Data.Name,
                    ItemId = existingItem.Data.Id,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    CostPrice = itemPackageToAdd.CostPrice,
                    SellingPrice = item.SellingPrice,
                    ItemPackageId = itemPackageToAdd.Id,
                    Quantity = item.Quantity,
                    //PkgQty = item.PkgQty,
                    Unit = 1,
                });

            }
            itemPackageToAdd.Items = packageItemsToAdd;

            var parentItemsToAdd = new List<PackageParentItem>();

            foreach (var item in itemPackageDto.ParentItems)
            {
                var existingParentItem = await _repositoryManager.ItemParent.GetItemParent(item.ItemParentId, trackChanges);

                if (existingParentItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Parent Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                parentItemsToAdd.Add(new PackageParentItem()
                {
                    Name = existingParentItem.Data.Name,
                    ItemParentId = existingParentItem.Data.Id,
                    //CostPrice = existingParentItem.Data.CostPrice,
                    SellingPrice = item.SellingPrice,
                    ItemPackageId = itemPackageToAdd.Id,
                    Quantity = item.Quantity,
                    Unit = 1,
                });

            }

            itemPackageToAdd.ParentItems = parentItemsToAdd;

            var recipeItemsToAdd = new List<PackageRecipeItem>();

            foreach (var recipe in itemPackageDto.PackageRecipes)
            {
                var existingRecipeItem = await _repositoryManager.ItemRecipe.GetItemRecipe(recipe.ItemRecipeId, trackChanges);

                if (existingRecipeItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Recipe Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                recipeItemsToAdd.Add(new PackageRecipeItem()
                {
                    Name = existingRecipeItem.Data.Name,
                    ItemRecipeId = existingRecipeItem.Data.Id,
                    ItemPreparationAreaId = recipe.ItemPreparationAreaId,
                    SellingPrice = recipe.SellingPrice,
                    ItemPackageId = itemPackageToAdd.Id,
                    Quantity = recipe.Quantity,
                    Unit = 1,
                });

            }

            itemPackageToAdd.PackageRecipes = recipeItemsToAdd;
            
            var itemRevsToAdd = new List<PackageRevenueCenter>();

            foreach (var revs in itemPackageDto.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revs.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (revs.SellingPrice != itemPackageDto.SellingPrice)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Selling Prices must match",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemRevsToAdd.Add(new PackageRevenueCenter()
                {
                    ItemPackageId = itemPackageToAdd.Id,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = revs.SellingPrice,

                });


            }

            itemPackageToAdd.RevenueCenters = itemRevsToAdd;

            var createResult = await _repositoryManager.ItemPackage
                .AddItemPackage(itemPackageToAdd, trackChanges);

            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPackageDtoV2>> AddItemPackageToRevs(ItemToRevsDto itemDto, bool trackChanges)
        {
            var packs = await _repositoryManager.ItemPackage.GetAllItemPackageByRestaurant(itemDto.RestaurantId, true, trackChanges);
            var itemsToUpdate = new List<ItemPackage>();

            foreach (var item in packs.Data)
            {

                 var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(itemDto.RevenueCenterId, true);
                    if (revenueCenter.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemPackageDtoV2>()
                        {
                            Message = "RevenueCenter Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var revToAdd = new PackageRevenueCenter()
                {
                    ItemPackageId = item.Id,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = item.SellingPrice,

                };

                await _repositoryManager.PackageRevenueCenter.AddToItem(revToAdd, trackChanges);

                item.LastModifiedDate = DateTime.UtcNow;

               itemsToUpdate.Add(item);

            }

            var update = await _repositoryManager.ItemPackage.UpdatePackages(itemsToUpdate, trackChanges);

            return new ServiceResponseModel<GetItemPackageDtoV2>()
            {
                //Data = mapper.Map<GetItemPackageDtoV2>(createResult.Data),
                Message = update.Message,
                Status = update.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> AddMultipleItemPackage(List<AddItemPackageDto> itemPackageDto, bool trackChanges)
        {
            var packagesToAdd = new List<ItemPackage>();

            foreach (var itemPackage in itemPackageDto)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(itemPackage.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Revenue Center Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(itemPackage.UnitOfMeasurementId, trackChanges);
                if (unitOfMeasurement.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Unit Of Measurement Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                

                var itemPackageToAdd = new ItemPackage()
                {
                    Name = itemPackage.Name.Trim(),
                    //RestaurantId = itemPackage.RestaurantId,
                    //RevenueCenterId = itemPackage.RevenueCenterId,
                    ItemType = itemPackage.ItemType,
                    ItemGroup = itemPackage.ItemGroup,
                    ItemClassId = itemPackage.ItemClassId,
                    UnitOfMeasurementId = itemPackage.UnitOfMeasurementId,
                    //ItemPreparationAreaId = itemPackageDto.ItemPreparationAreaId,
                    //CostPrice = itemPackageDto.CostPrice,
                    SellingPrice = itemPackage.SellingPrice,
                    //ImageAltText = itemPackageDto.ImageAltText,
                    ImageUrl = itemPackage.ImageUrl,
                    SlideImage = itemPackage.SlideImage,
                    //VendorId = itemPackageDto.VendorId,
                    //Unit = 1

                };

                if (itemPackageToAdd.SellingPrice < 0)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Prices cannot be less than 0",
                        Status = ResponseStatus.Failed
                    };
                }

                var itemPackageSourcesToAdd = new List<ItemPackageSource>();

                foreach (var source in itemPackage.PackageSources)
                {
                    var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                    if (existingSource.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemPackageDto>()
                        {
                            Message = "Source Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemPackageSourcesToAdd.Add(new ItemPackageSource()
                    {
                        ItemPackageId = itemPackageToAdd.Id,
                        SourceId = existingSource.Data.Id
                    });

                }
                itemPackageToAdd.PackageSources = itemPackageSourcesToAdd;

                var packageItemsToAdd = new List<PackageItem>();

                foreach (var item in itemPackage.Items)
                {
                    var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                    if (existingItem.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemPackageDto>()
                        {
                            Message = "Item Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    packageItemsToAdd.Add(new PackageItem()
                    {
                        Name = existingItem.Data.Name,
                        ItemId = existingItem.Data.Id,
                        CostPrice = itemPackageToAdd.CostPrice,
                        SellingPrice = item.SellingPrice,
                        ItemPackageId = itemPackageToAdd.Id,
                        Quantity = item.Quantity,
                        Unit = 1,
                    });

                }
                itemPackageToAdd.Items = packageItemsToAdd;

                var parentItemsToAdd = new List<PackageParentItem>();

                foreach (var item in itemPackage.ParentItems)
                {
                    var existingParentItem = await _repositoryManager.ItemParent.GetItemParent(item.ItemParentId, trackChanges);

                    if (existingParentItem.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemPackageDto>()
                        {
                            Message = "Parent Item Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    parentItemsToAdd.Add(new PackageParentItem()
                    {
                        Name = existingParentItem.Data.Name,
                        ItemParentId = existingParentItem.Data.Id,
                        //CostPrice = existingParentItem.Data.CostPrice,
                        SellingPrice = item.SellingPrice,
                        ItemPackageId = itemPackageToAdd.Id,
                        Quantity = item.Quantity,
                        Unit = 1,
                    });

                }

                itemPackageToAdd.ParentItems = parentItemsToAdd;

                var recipeItemsToAdd = new List<PackageRecipeItem>();

                foreach (var recipe in itemPackage.PackageRecipes)
                {
                    var existingRecipeItem = await _repositoryManager.ItemRecipe.GetItemRecipe(recipe.ItemRecipeId, trackChanges);

                    if (existingRecipeItem.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemPackageDto>()
                        {
                            Message = "Recipe Item Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    recipeItemsToAdd.Add(new PackageRecipeItem()
                    {
                        Name = existingRecipeItem.Data.Name,
                        ItemRecipeId = existingRecipeItem.Data.Id,
                        ItemPreparationAreaId = recipe.ItemPreparationAreaId,
                        SellingPrice = recipe.SellingPrice,
                        ItemPackageId = itemPackageToAdd.Id,
                        Quantity = recipe.Quantity,
                        Unit = 1,
                    }); 
                }

                itemPackageToAdd.PackageRecipes = recipeItemsToAdd;
                packagesToAdd.Add(itemPackageToAdd);
            }
            

            var createResult = await _repositoryManager.ItemPackage
                .AddMultipleItems(packagesToAdd, trackChanges);

            return new ServiceResponseModel<GetItemPackageDto>()
            {
                //Data = mapper.Map<GetItemPackageDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPackageDto>>AddItemToPackage( string itemPackageId, List<AddPackageItemDto> model, bool trackChanges)
        {
            var existingPackage = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);
            if (existingPackage.Status == ResponseStatus.Failed)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "Item Package Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var itemsToDelete = await _repositoryManager.PackageItem.RemovePackageItems (existingPackage.Data.Items);

            var packageItems = new List<PackageItem>();

            foreach (var item in model)
            {

                var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, true);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                packageItems.Add(new PackageItem()
                {
                    Name = existingItem.Data.Name,
                    ItemId = existingItem.Data.Id,
                    CostPrice = existingItem.Data.CostPrice,
                    SellingPrice = item.SellingPrice,
                    ItemPackageId = existingPackage.Data.Id,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    Quantity = item.Quantity,
                    //PkgQty = item.PkgQty,
                    Unit = 1,
                });

            }

            existingPackage.Data.Items = packageItems;

            var updateResult = await _repositoryManager.ItemPackage.UpdateItemPackage(existingPackage.Data, true);


            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };




        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> AddParentItemToPackage(string itemPackageId, List<AddPackageParentItemDto> model, bool trackChanges)
        {
            var existingPackage = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);
            if (existingPackage.Status == ResponseStatus.Failed)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "Item Package Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var itemsToDelete = await _repositoryManager.PackageParent.RemovePackageParentItems(existingPackage.Data.ParentItems);

            var packageItems = new List<PackageParentItem>();

            foreach (var item in model)
            {

                var existingItem = await _repositoryManager.ItemParent.GetItemParent(item.ItemParentId, true);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Parent Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                packageItems.Add(new PackageParentItem()
                {
                    Name = existingItem.Data.Name,
                    ItemParentId = existingItem.Data.Id,
                    //CostPrice = existingItem.Data.CostPrice,
                    SellingPrice = item.SellingPrice,
                    ItemPackageId = existingPackage.Data.Id,
                    Quantity = item.Quantity,
                    Unit = 1,
                });

            }

            existingPackage.Data.ParentItems = packageItems;

            var updateResult = await _repositoryManager.ItemPackage.UpdateItemPackage(existingPackage.Data, true);


            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };

        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> AddRecipeItemToPackage(string itemPackageId, List<AddPackageRecipeItemDto> model, bool trackChanges)
        {
            var existingPackage = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);
            if (existingPackage.Status == ResponseStatus.Failed)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "Item Package Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var itemsToDelete = await _repositoryManager.PackageRecipe.RemovePackageRecipeItems (existingPackage.Data.PackageRecipes);

            var packageItems = new List<PackageRecipeItem>();

            foreach (var item in model)
            {

                var existingItem = await _repositoryManager.ItemRecipe.GetItemRecipe(item.ItemRecipeId, true);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "Recipe Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                packageItems.Add(new PackageRecipeItem()
                {
                    Name = existingItem.Data.Name,
                    ItemRecipeId = existingItem.Data.Id,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    //CostPrice = existingItem.Data.CostPrice,
                    SellingPrice = item.SellingPrice,
                    ItemPackageId = existingPackage.Data.Id,
                    Quantity = item.Quantity,
                    Unit = 1,
                });

            }

            existingPackage.Data.PackageRecipes = packageItems;

            var updateResult = await _repositoryManager.ItemPackage.UpdateItemPackage(existingPackage.Data, true);


            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };

        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> GetAllPackages()
        {
            var itemPackage = await _repositoryManager.ItemPackage
                .GetAllItemPackage(false);

            return new ServiceResponseModel<List<GetSimplifiedItemPackageDto>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemPackageDto>>(itemPackage.Data),
                Message = itemPackage.Message,
                Status = itemPackage.Status
            };
        }

        public async Task<ServiceResponseModel<List<SearchPackageByName>>> GetByName(string restaurantId, string name, bool trackChanges)
        {
            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var getItems = _repositoryManager.ItemPackage.ListItems(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.IsActive == true || c.IsActive == setting.ShowInActive)
            .Include(c => c.UnitOfMeasurement)
            .Include(c => c.ItemClass);

            var items = ItemSearch.SearchPackageByName(getItems, name);

            return new ServiceResponseModel<List<SearchPackageByName>>()
            {
                Data = mapper.Map<List<SearchPackageByName>>(items.ToList()),
                Message = "Success",
                Status = ResponseStatus.Success
            };
        }

        

        public async Task<ServiceResponseModel<List<GetOfficeItemPackageDto>>> GetAllItemPackageByRestaurant(string restaurantId, bool trackChanges)
        {
            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var items = await _repositoryManager.ItemPackage
                .GetAllItemPackageByRestaurant(restaurantId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemPackageDto>>()
            {
                Data = mapper.Map<List<GetOfficeItemPackageDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemPackageDto>>> GetAllItemPackageByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemPackage
                .GetAllItemPackageByRevCenter(restaurantId, revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemPackageDto>>()
            {
                Data = mapper.Map<List<GetOfficeItemPackageDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> POSGetAllItemPackageByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            string cacheKey = $"Items_{restaurantId}_{revenueCenterId}";

            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetSimplifiedItemPackageDto>> cachedResult))
            {
                return cachedResult;
            }
            
            var items = await _repositoryManager.ItemPackage
                .GetAllItemPackageByRevCenter(restaurantId, revenueCenterId, trackChanges);

            var result = new ServiceResponseModel<List<GetSimplifiedItemPackageDto>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemPackageDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            }; 
            
             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            return result;


        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> GetCallCenterPackages(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemPackage
                .GetCallCenterPackages(restaurantId, revenueCenterId, sourceId, trackChanges);

            return new ServiceResponseModel<List<GetSimplifiedItemPackageDto>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemPackageDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPkgSlideItemDto>>> GetSlideCallCenterPackages(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemPackage
                .GetCallCenterPackages(restaurantId, revenueCenterId, sourceId, trackChanges);

            return new ServiceResponseModel<List<GetPkgSlideItemDto>>()
            {
                Data = mapper.Map<List<GetPkgSlideItemDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> CachedGetCallCenterPackages(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            string cacheKey = $"Items_{sourceId}_{revenueCenterId}";

            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetSimplifiedItemPackageDto>> cachedResult))
            {
                return cachedResult;
            }

            var items = await _repositoryManager.ItemPackage
                .GetCallCenterPackages(restaurantId, revenueCenterId, sourceId, trackChanges);

            var result =  new ServiceResponseModel<List<GetSimplifiedItemPackageDto>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemPackageDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };

           var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            return result;
        }

        public async Task<ServiceResponseModel<List<GetItemPackageDto>>> GetAllItemPackagesByItemClass(string itemClassId, string revenueCenterId, string sourceId,bool trackChanges)
        {
            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            setting = res.Data.Restaurant.RestaurantSetting;

            var items = await _repositoryManager.ItemPackage
                .GetAllItemPackagesByItemClass(itemClassId, revenueCenterId, setting.ShowInActive, sourceId, trackChanges);

            return new ServiceResponseModel<List<GetItemPackageDto>>()
            {
                Data = mapper.Map<List<GetItemPackageDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemPackageDto>>> GetAllItemPackagesByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges)
        {
            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            setting = res.Data.Restaurant.RestaurantSetting;

            var items = await _repositoryManager.ItemPackage
                .GetAllPackageItemsByItemGroup(itemGroup, revenueCenterId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetItemPackageDto>>()
            {
                Data = mapper.Map<List<GetItemPackageDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> GetItemPackage(string itemPackageId, bool trackChanges)
        {
            var result = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, trackChanges);

            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemPackage(string itemPackageId)
        {
            var checkForItemPackage = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);

            if (checkForItemPackage.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "ItemPackage not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var deleteResult = await _repositoryManager.ItemPackage.RemoveItemPackage(checkForItemPackage.Data);

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> ToggleItemPackage(string itemPackageId)
        {
            var checkForItemPackage = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);

            if (checkForItemPackage.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "ItemPackage not found",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForItemPackage.Data.IsActive = !checkForItemPackage.Data.IsActive;
            var updateResult = await _repositoryManager.ItemPackage.UpdateItemPackage(checkForItemPackage.Data, true);

            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> AddPackageSlideImages(string itemPackageId, List<AddSlideImageDto> images)
        {
            var checkForItem = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "Item does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            await _repositoryManager.PackageSlideImage.RemovePackageSlideImages(checkForItem.Data.PackageSlideImages);

            var imageAdd = new List<PackageSlideImage> ();

            foreach(var image in images)
            {   
                
                    
                        imageAdd.Add(new PackageSlideImage
                        {
                            ImageUrl = image.ImageUrl,
                            ItemPackageId = checkForItem.Data.Id

                        });

                    
                

            }

            checkForItem.Data.PackageSlideImages = imageAdd;

            // if(imageAdd.Count == 0)
            // {
            //     return new ServiceResponseModel<GetItemPackageDto>()
            //     {
            //         //Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
            //         Message = "Success",
            //         Status = ResponseStatus.Success
            //     };
            // }

            var updateResult = await _repositoryManager.ItemPackage.UpdateItemPackage(checkForItem.Data, true);


            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> UpdateItemPackage(string itemPackageId, UpdatePackageItemDto model)
        {
            var checkForItemPackage = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);

            if (checkForItemPackage.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "ItemPackage does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItemPackage.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForItemPackage.Data.Name : model.Name;
            checkForItemPackage.Data.ItemClassId = String.IsNullOrWhiteSpace(model.ItemClassId) ? checkForItemPackage.Data.ItemClassId : model.ItemClassId;
            checkForItemPackage.Data.CostPrice = model.CostPrice;
            checkForItemPackage.Data.SellingPrice = model.SellingPrice;
            checkForItemPackage.Data.ImageUrl = model.ImageUrl;
            checkForItemPackage.Data.SlideImage = model.SlideImage;
            checkForItemPackage.Data.Description = model.Description;
            checkForItemPackage.Data.ToppingClassId = String.IsNullOrWhiteSpace(model.ToppingClassId) ? checkForItemPackage.Data.ToppingClassId : model.ToppingClassId;
            checkForItemPackage.Data.ToppingRequired = model.ToppingRequired;
            //checkForItemPackage.Data.RevenueCenterId = String.IsNullOrWhiteSpace(model.RevenueCenterId) ? checkForItemPackage.Data.RevenueCenterId : model.RevenueCenterId;

            var revsToDelete = await _repositoryManager.PackageRevenueCenter.RemovePackageRevenueCenters(checkForItemPackage.Data.RevenueCenters);

            var itemRevsToAdd = new List<PackageRevenueCenter>();

            foreach (var revs in model.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revs.RevenueCenterId, true);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemPackageDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }


                itemRevsToAdd.Add(new PackageRevenueCenter()
                {
                    ItemPackageId = itemPackageId,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = revs.SellingPrice,

                });


            }

            checkForItemPackage.Data.RevenueCenters = itemRevsToAdd;

            var sourcesToDelete = await _repositoryManager.ItemPackageSource.RemoveItemPackageSources(checkForItemPackage.Data.PackageSources);

                var sourcesToAdd = new List<ItemPackageSource>();

                foreach(var source in model.PackageSources)
                {
                    var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, true);

                    if (existingSource.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemPackageDto>()
                        {
                            Message = "Source Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    sourcesToAdd.Add(new ItemPackageSource()
                    {
                        ItemPackageId = itemPackageId,   
                        SourceId = existingSource.Data.Id,
                    
                    });

                }
                checkForItemPackage.Data.PackageSources = sourcesToAdd;

            var updateResult = await _repositoryManager.ItemPackage.UpdateItemPackage(checkForItemPackage.Data, true);


            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPackageDto>> MigSlideImages(string itemPackageId, MigPackageImages model)
        {
            var checkForItem = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemPackageDto>()
                {
                    Message = "Item does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            await _repositoryManager.PackageSlideImage.RemovePackageSlideImages(checkForItem.Data.PackageSlideImages);

            var imageAdd = new List<PackageSlideImage> ();

            foreach(var image in model.Images)
            {   
                
                    
                        imageAdd.Add(new PackageSlideImage
                        {
                            ImageUrl = image.ImageUrl,
                            ItemPackageId = checkForItem.Data.Id

                        });

                    
                

            }

            checkForItem.Data.PackageSlideImages = imageAdd;

            // if(imageAdd.Count == 0)
            // {
            //     return new ServiceResponseModel<GetItemPackageDto>()
            //     {
            //         //Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
            //         Message = "Success",
            //         Status = ResponseStatus.Success
            //     };
            // }

            var updateResult = await _repositoryManager.ItemPackage.UpdateItemPackage(checkForItem.Data, true);


            return new ServiceResponseModel<GetItemPackageDto>()
            {
                Data = mapper.Map<GetItemPackageDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
