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
    public class ItemParentService : IItemParentService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMemoryCache _memoryCache;
        private readonly IMapper mapper;
        public ItemParentService(IRepositoryManager repositoryManager,IMemoryCache memoryCache, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _memoryCache = memoryCache;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetItemParentDto>> AddItemParent(AddItemParentDtoV2 itemParentDto, bool trackChanges)
        {
            // var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(itemParentDto.RevenueCenterId, trackChanges);
            // if (revenueCenter.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetItemParentDto>()
            //     {
            //         Message = "Revenue Center Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(itemParentDto.UnitOfMeasurementId, trackChanges);
            if (unitOfMeasurement.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemParentDto>()
                {
                    Message = "Unit Of Measurement Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var itemParentToAdd = new ItemParent()
            {
                Name = itemParentDto.Name.Trim(),
                //RevenueCenterId = itemParentDto.RevenueCenterId,
                RestaurantId = itemParentDto.RestaurantId,
                ItemType = itemParentDto.ItemType,
                ItemGroup = itemParentDto.ItemGroup,
                ItemClassId = itemParentDto.ItemClassId,
                ToppingClassId = itemParentDto.ToppingClassId,
                ToppingRequired = itemParentDto.ToppingRequired,
                //ItemPreparationAreaId = itemParentDto.ItemPreparationAreaId,
                //CostPrice = itemParentDto.CostPrice,
                SellingPrice = itemParentDto.SellingPrice,
                //ImageAltText = itemParentDto.ImageAltText,
                ImageUrl = itemParentDto.ImageUrl,
                SlideImage = itemParentDto.SlideImage,
                UnitOfMeasurementId = itemParentDto.UnitOfMeasurementId,
                InnerPrice = itemParentDto.InnerPrice,
                Description = itemParentDto.Description
                //Unit = 1,
                //VendorId = itemParentDto.VendorId

            };

            if ( itemParentToAdd.SellingPrice < 0)
            {
                return new ServiceResponseModel<GetItemParentDto>()
                {
                    Message = "Prices cannot be less than 0",
                    Status = ResponseStatus.Failed
                };
            }

            var parentItemsToAdd = new List<ItemParentBody>();

            foreach (var item in itemParentDto.Items)
            {
                var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                parentItemsToAdd.Add(new ItemParentBody()
                {
                    ItemId = existingItem.Data.Id,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    //CostPrice = itemParentToAdd.CostPrice,
                    SellingPrice = item.SellingPrice,
                    ItemParentId = itemParentToAdd.Id,
                });

            }
            itemParentToAdd.ItemsInParent = parentItemsToAdd;

            var recipeItemsToAdd = new List<ParentRecipe>();

            foreach (var recipe in itemParentDto.ParentRecipes)
            {
                var existingItem = await _repositoryManager.ItemRecipe.GetItemRecipe(recipe.ItemRecipeId, trackChanges);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = " Recipe Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                recipeItemsToAdd.Add(new ParentRecipe()
                {
                    Name = existingItem.Data.Name,
                    ItemRecipeId = existingItem.Data.Id,
                    ItemPreparationAreaId = recipe.ItemPreparationAreaId, 
                    SellingPrice = recipe.SellingPrice,
                    ItemParentId = itemParentToAdd.Id,
                    Quantity = recipe.Quantity,
                    Unit = 1,
                });

            }
            itemParentToAdd.ParentRecipes = recipeItemsToAdd;

            var itemRevsToAdd = new List<ParentRevenueCenter>();

            foreach (var revs in itemParentDto.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revs.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (revs.SellingPrice != itemParentDto.SellingPrice)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "Selling Prices must match",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemRevsToAdd.Add(new ParentRevenueCenter()
                {
                    ItemParentId = itemParentToAdd.Id,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = revs.SellingPrice,

                });


            }

            itemParentToAdd.RevenueCenters = itemRevsToAdd;

            var itemParentSourcesToAdd = new List<ItemParentSource>();

            foreach (var source in itemParentDto.ParentSources)
            {
                var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                if (existingSource.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "Source Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemParentSourcesToAdd.Add(new ItemParentSource()
                {
                    ItemParentId = itemParentToAdd.Id,
                    SourceId = existingSource.Data.Id
                });

            }
            itemParentToAdd.ParentSources = itemParentSourcesToAdd;


            var createResult = await _repositoryManager.ItemParent
                .AddItemParent(itemParentToAdd, trackChanges);

            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemParentDto>> AddItemParentToRevs(ItemToRevsDto itemParentDto, bool trackChanges)
        {
            //var rev = await _repositoryManager.RevenueCenter.GetAllRevenueCentersByRestaurant(itemParentDto.RevenueCenterId, trackChanges);
            var par = await _repositoryManager.ItemParent.GetAllItemParentByRestaurant(itemParentDto.RestaurantId, true, trackChanges);

            var itemsToUpdate = new List<ItemParent>();
            foreach (var item in par.Data)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(itemParentDto.RevenueCenterId, true);
                    if (revenueCenter.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemParentDto>()
                        {
                            Message = "RevenueCenter Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }


                var revToAdd = new ParentRevenueCenter()
                {
                    ItemParentId = item.Id,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = item.SellingPrice,

                };

                await _repositoryManager.ParentRevenueCenter.AddToItem(revToAdd, trackChanges);

                item.LastModifiedDate = DateTime.UtcNow;

               itemsToUpdate.Add(item);

                
            }
            
            var createResult = await _repositoryManager.ItemParent
                .UpdateParents(itemsToUpdate, trackChanges);

            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemParentDto>> AddMultipleItemParent(List<AddItemParentDto> itemParentDto, bool trackChanges)
        {
            var parentsToAdd = new List<ItemParent>();

            foreach (var itemParent in itemParentDto)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(itemParent.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "Revenue Center Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(itemParent.UnitOfMeasurementId, trackChanges);
                if (unitOfMeasurement.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "Unit Of Measurement Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }


                var itemParentToAdd = new ItemParent()
                {
                    Name = itemParent.Name.Trim(),
                    //RevenueCenterId = itemParent.RevenueCenterId,
                    ItemType = itemParent.ItemType,
                    ItemGroup = itemParent.ItemGroup,
                    ItemClassId = itemParent.ItemClassId,
                    //ItemPreparationAreaId = itemParentDto.ItemPreparationAreaId,
                    //CostPrice = itemParentDto.CostPrice,
                    SellingPrice = itemParent.SellingPrice,
                    //ImageAltText = itemParentDto.ImageAltText,
                    ImageUrl = itemParent.ImageUrl,
                    SlideImage = itemParent.SlideImage,
                    UnitOfMeasurementId = itemParent.UnitOfMeasurementId,
                    //Unit = 1,
                    //VendorId = itemParentDto.VendorId

                };

                if ( itemParentToAdd.SellingPrice < 0)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "Prices cannot be less than 0",
                        Status = ResponseStatus.Failed
                    };
                }

                var parentItemsToAdd = new List<ItemParentBody>();

                foreach (var item in itemParent.Items)
                {
                    var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                    if (existingItem.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemParentDto>()
                        {
                            Message = "Item Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    parentItemsToAdd.Add(new ItemParentBody()
                    {
                        ItemId = existingItem.Data.Id,
                        //CostPrice = itemParentToAdd.CostPrice,
                        SellingPrice = item.SellingPrice,
                        ItemParentId = itemParentToAdd.Id,
                    });

                }
                itemParentToAdd.ItemsInParent = parentItemsToAdd;

                var recipeItemsToAdd = new List<ParentRecipe>();

                foreach (var recipe in itemParent.ParentRecipes)
                {
                    var existingItem = await _repositoryManager.ItemRecipe.GetItemRecipe(recipe.ItemRecipeId, trackChanges);

                    if (existingItem.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemParentDto>()
                        {
                            Message = " Recipe Item Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    recipeItemsToAdd.Add(new ParentRecipe()
                    {
                        Name = existingItem.Data.Name,
                        ItemRecipeId = existingItem.Data.Id,
                        ItemPreparationAreaId = recipe.ItemPreparationAreaId, 
                        SellingPrice = recipe.SellingPrice,
                        ItemParentId = itemParentToAdd.Id,
                        Quantity = recipe.Quantity,
                        Unit = 1,
                    });

                }
                itemParentToAdd.ParentRecipes = recipeItemsToAdd;

                parentsToAdd.Add(itemParentToAdd);


            }
            
            
            var createResult = await _repositoryManager.ItemParent
                .AddMultipleItems(parentsToAdd, trackChanges);

            return new ServiceResponseModel<GetItemParentDto>()
            {
                //Data = mapper.Map<GetItemParentDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }


        public async Task<ServiceResponseModel<GetItemParentDto>> AddItemToParent(string itemParentId, List<AddParentItemDto> model, bool trackChanges)
        {
            var existingParent = await _repositoryManager.ItemParent.GetItemParent(itemParentId, true);
            if (existingParent.Status == ResponseStatus.Failed)
            {
                return new ServiceResponseModel<GetItemParentDto>()
                {
                    Message = "Item Parent Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var itemsToDelete = await _repositoryManager.ParentItem.RemoveParentItems(existingParent.Data.ItemsInParent);

            

            var parentItems = new List<ItemParentBody>();

            foreach (var item in model)
            {

                var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, true);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                parentItems.Add(new ItemParentBody()
                {
                    ItemId = existingItem.Data.Id,
                    SellingPrice = item.SellingPrice,
                    ItemParentId = existingParent.Data.Id,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                });

            }

            existingParent.Data.ItemsInParent = parentItems;

            var updateResult = await _repositoryManager.ItemParent.UpdateItemParent(existingParent.Data, true);


            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };

        }

        public async Task<ServiceResponseModel<GetItemParentDto>> AddRecipeToParent(string itemParentId, List<AddParentRecipeDto> model, bool trackChanges)
        {
            var existingParent = await _repositoryManager.ItemParent.GetItemParent(itemParentId, true);
            if (existingParent.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemParentDto>()
                {
                    Message = "Item Parent Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var recipesToDelete = await _repositoryManager.ParentRecipe.RemoveParentRecipes(existingParent.Data.ParentRecipes); 
            //if (recipesToDelete is not null)
            //{
            //    await _repositoryManager.ParentRecipe.RemoveParentRecipes(recipesToDelete);
            //}

            var parentRecipes = new List<ParentRecipe>();

            foreach (var item in model)
            {

                var existingItem = await _repositoryManager.ItemRecipe.GetItemRecipe(item.ItemRecipeId, true);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "Recipe Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                parentRecipes.Add(new ParentRecipe()
                {
                    Name = existingItem.Data.Name,
                    ItemRecipeId = existingItem.Data.Id,
                    ItemPreparationAreaId = item.ItemPreparationAreaId, 
                    SellingPrice = item.SellingPrice,
                    ItemParentId = existingParent.Data.Id,
                    Quantity = item.Quantity,
                    Unit = 1,
                });

            }

            existingParent.Data.ParentRecipes = parentRecipes;

            var updateResult = await _repositoryManager.ItemParent.UpdateItemParent(existingParent.Data, true);


            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };

        }

        public async Task<ServiceResponseModel<List<GetItemParentDto>>> GetAllParents()
        {
            var itemParent = await _repositoryManager.ItemParent
                .GetAllItemParent(false);

            return new ServiceResponseModel<List<GetItemParentDto>>()
            {
                Data = mapper.Map<List<GetItemParentDto>>(itemParent.Data),
                Message = itemParent.Message,
                Status = itemParent.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemParentDto>>> GetAllItemParentsByRestaurant(string restaurantId, bool trackChanges)
        {
            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var items = await _repositoryManager.ItemParent
                .GetAllItemParentByRestaurant(restaurantId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemParentDto>>()
            {
                Data = mapper.Map<List<GetOfficeItemParentDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemParentDto>>> GetAllItemParentsByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemParent
                .GetAllItemParentByRevCenter(restaurantId, revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemParentDto>>()
            {
                Data = mapper.Map<List<GetOfficeItemParentDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemParentDto>>> POSGetAllItemParentsByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            string cacheKey = $"Items_{restaurantId}_{revenueCenterId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetSimplifiedItemParentDto>> cachedResult))
            {
                return cachedResult;
            }

            var items = await _repositoryManager.ItemParent
                .GetAllItemParentByRevCenter(restaurantId, revenueCenterId, trackChanges);

            var result = new ServiceResponseModel<List<GetSimplifiedItemParentDto>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemParentDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };

             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            return result;
        }

        public async Task<ServiceResponseModel<List<GetItemParentDto>>> GetAllItemParentsByItemClass(string itemClassId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            // var setting = new RestaurantSetting ();
            // var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            // setting = res.Data.RestaurantSetting;

            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            setting = res.Data.Restaurant.RestaurantSetting;

            var items = await _repositoryManager.ItemParent
                .GetAllItemParentsByItemClass(itemClassId, revenueCenterId, setting.ShowInActive, sourceId, trackChanges);

            return new ServiceResponseModel<List<GetItemParentDto>>()
            {
                Data = mapper.Map<List<GetItemParentDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemParentDto>>> GetAllItemParentsByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges)
        {
            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            setting = res.Data.Restaurant.RestaurantSetting;

            var items = await _repositoryManager.ItemParent
                .GetAllItemParentsByItemGroup(itemGroup, revenueCenterId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetItemParentDto>>()
            {
                Data = mapper.Map<List<GetItemParentDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemParentDto>>> GetAllItemParentsBySource(string restaurantId, string sourceId, string revenueCenterId, bool trackChanges)
        {
            
            var items = await _repositoryManager.ItemParent
                .GetAllItemParentsBySource(restaurantId, sourceId, revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetItemParentDto>>()
            {
                Data = mapper.Map<List<GetItemParentDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetParSlideItemDto>>> GetAllSlideItemParentsBySource(string restaurantId, string sourceId, string revenueCenterId, bool trackChanges)
        {

            var items = await _repositoryManager.ItemParent
                .GetAllItemParentsBySource(restaurantId, sourceId, revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetParSlideItemDto>>()
            {
                Data = mapper.Map<List<GetParSlideItemDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemParentDto>>> CachedGetAllItemParentsBySource(string restaurantId, string sourceId, string revenueCenterId, bool trackChanges)
        {
            string cacheKey = $"Items_{sourceId}_{revenueCenterId}";

            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetItemParentDto>> cachedResult))
            {
                return cachedResult;
            }

            var items = await _repositoryManager.ItemParent
                .GetAllItemParentsBySource(restaurantId, sourceId, revenueCenterId, trackChanges);

            var result = new ServiceResponseModel<List<GetItemParentDto>>()
            {
                Data = mapper.Map<List<GetItemParentDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            return result;
        }


        public async Task<ServiceResponseModel<List<SearchParentByName>>> GetByName(string restaurantId, string name, bool trackChanges)
        {
            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var getItems = _repositoryManager.ItemParent.ListItems(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.IsActive == true || c.IsActive == setting.ShowInActive)
            .Include(c => c.UnitOfMeasurement)
            .Include(c => c.ItemClass);

            var items = ItemSearch.SearchParentByName(getItems, name);

            return new ServiceResponseModel<List<SearchParentByName>>()
            {
                Data = mapper.Map<List<SearchParentByName>>(items.ToList()),
                Message = "Success",
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<GetItemParentDto>> GetItemParent(string itemParentId, bool trackChanges)
        {
            var result = await _repositoryManager.ItemParent.GetItemParent(itemParentId, trackChanges);

            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemParentDto>> AddParentSlideImages(string itemParentId, List<AddSlideImageDto> images)
        {
            var checkForItem = await _repositoryManager.ItemParent.GetItemParent(itemParentId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemParentDto>()
                {
                    Message = "Item does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            await _repositoryManager.ParentSlideImage.RemoveParentSlideImages(checkForItem.Data.ParentSlideImages);

            var imageAdd = new List<ParentSlideImage> ();

            foreach(var image in images)
            {   
                
                    
                        imageAdd.Add(new ParentSlideImage
                        {
                            ImageUrl = image.ImageUrl,
                            ItemParentId = checkForItem.Data.Id

                        });

                    
                

            }

            checkForItem.Data.ParentSlideImages = imageAdd;

            // if(imageAdd.Count == 0)
            // {
            //     return new ServiceResponseModel<GetItemDtoV2>()
            //     {
            //         //Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
            //         Message = "Success",
            //         Status = ResponseStatus.Success
            //     };
            // }

            var updateResult = await _repositoryManager.ItemParent.UpdateItemParent(checkForItem.Data, true);


            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemParentDto>> MigParentImages(string itemParentId, MigParentImages model)
        {
            var checkForItem = await _repositoryManager.ItemParent.GetItemParent(itemParentId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemParentDto>()
                {
                    Message = "Item does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            await _repositoryManager.ParentSlideImage.RemoveParentSlideImages(checkForItem.Data.ParentSlideImages);

            var imageAdd = new List<ParentSlideImage> ();

            foreach(var image in model.Images)
            {   
                
                    
                        imageAdd.Add(new ParentSlideImage
                        {
                            ImageUrl = image.ImageUrl,
                            ItemParentId = checkForItem.Data.Id

                        });

                    
                

            }

            checkForItem.Data.ParentSlideImages = imageAdd;

            var updateResult = await _repositoryManager.ItemParent.UpdateItemParent(checkForItem.Data, true);


            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemParent(string itemParentId)
        {
            var checkForItemParent = await _repositoryManager.ItemParent.GetItemParent(itemParentId, true);

            if (checkForItemParent.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "ItemParent not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var deleteResult = await _repositoryManager.ItemParent.RemoveItemParent(checkForItemParent.Data);

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemParentDto>> ToggleItemParent(string itemParentId)
        {
            var checkForItemParent = await _repositoryManager.ItemParent.GetItemParent(itemParentId, true);

            if (checkForItemParent.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemParentDto>()
                {
                    Message = "ItemParent not found",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForItemParent.Data.IsActive = !checkForItemParent.Data.IsActive;
            var updateResult = await _repositoryManager.ItemParent.UpdateItemParent(checkForItemParent.Data, true);

            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemParentDto>> UpdateItemParent(string itemParentId, UpdateParentItemDto model)
        {
            var checkForItemParent = await _repositoryManager.ItemParent.GetItemParent(itemParentId, true);

            if (checkForItemParent.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemParentDto>()
                {
                    Message = "ItemParent does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItemParent.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForItemParent.Data.Name : model.Name;
            checkForItemParent.Data.SellingPrice = model.SellingPrice;
            checkForItemParent.Data.ItemClassId = String.IsNullOrWhiteSpace(model.ItemClassId) ? checkForItemParent.Data.ItemClassId : model.ItemClassId;
            checkForItemParent.Data.InnerPrice = model.InnerPrice;
            checkForItemParent.Data.ImageUrl = model.ImageUrl;
            checkForItemParent.Data.SlideImage = model.SlideImage;
            checkForItemParent.Data.Description = model.Description;
            checkForItemParent.Data.ToppingClassId = String.IsNullOrWhiteSpace(model.ToppingClassId) ? checkForItemParent.Data.ToppingClassId : model.ToppingClassId;
            checkForItemParent.Data.ToppingRequired = model.ToppingRequired;
            //checkForItemParent.Data.RevenueCenterId = String.IsNullOrWhiteSpace(model.RevenueCenterId) ? checkForItemParent.Data.RevenueCenterId : model.RevenueCenterId;

            await _repositoryManager.ParentRevenueCenter.RemoveParentRevenueCenters(checkForItemParent.Data.RevenueCenters);

            var itemRevsToAdd = new List<ParentRevenueCenter>();

            foreach (var revs in model.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revs.RevenueCenterId, true);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemParentDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemRevsToAdd.Add(new ParentRevenueCenter()
                {
                    ItemParentId = itemParentId,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = revs.SellingPrice,

                });


            }

            checkForItemParent.Data.RevenueCenters = itemRevsToAdd;

            var sourcesToDelete = await _repositoryManager.ItemParentSource.RemoveItemParentSources(checkForItemParent.Data.ParentSources);

                var sourcesToAdd = new List<ItemParentSource>();

                foreach(var source in model.ParentSources)
                {
                    var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, true);

                    if (existingSource.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemParentDto>()
                        {
                            Message = "Source Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    sourcesToAdd.Add(new ItemParentSource()
                    {
                        ItemParentId = itemParentId,   
                        SourceId = existingSource.Data.Id,
                    
                    });

                }
                
                checkForItemParent.Data.ParentSources = sourcesToAdd;


            var updateResult = await _repositoryManager.ItemParent.UpdateItemParent(checkForItemParent.Data, true);


            return new ServiceResponseModel<GetItemParentDto>()
            {
                Data = mapper.Map<GetItemParentDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
