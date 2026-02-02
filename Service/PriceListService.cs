using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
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
    public class PriceListService : IPriceListService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMemoryCache _memoryCache;
        private readonly IMapper mapper;

        public PriceListService(IRepositoryManager repositoryManager, IMemoryCache memoryCache, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _memoryCache = memoryCache;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetPriceListDto>> AddPriceList(AddPriceListDto listDto, bool trackChanges)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(listDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPriceListDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var priceListToAdd = new PriceList()
            {
                Name = listDto.Name.Trim(),
                Currency = listDto.Currency,
                RestaurantId = listDto.RestaurantId,
                Selectable = listDto.Selectable,
                Percentage = listDto.Percentage
            };

            // var itemsToAdd = new List<PriceListItem>();

            // foreach (var item in listDto.Items)
            // {
            //     itemsToAdd.Add(new PriceListItem()
            //     {
            //         PriceListId = PriceListToAdd.Id,
            //         ItemId = item.ItemId,
            //         ItemRecipeId = item.ItemRecipeId,
            //         ItemPackageId = item.ItemPackageId,
            //         ItemParentId = item.ItemParentId,
            //     });

            //     var pricesToAdd = new List<ItemPrice>();
            //     {
            //         foreach (var price in listDto.Items)
            //         {

            //         }
            //     }
            // }

            var createResult = await _repositoryManager.PriceList
                .AddPriceList(priceListToAdd, trackChanges);

            return new ServiceResponseModel<GetPriceListDto>()
            {
                Data = mapper.Map<GetPriceListDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }


        public async Task<ServiceResponseModel<List<GetPriceListDto>>> GetAllPriceLists()
        {
            var priceList = await _repositoryManager.PriceList
                .GetAllPriceLists(false);

            return new ServiceResponseModel<List<GetPriceListDto>>()
            {
                Data = mapper.Map<List<GetPriceListDto>>(priceList.Data),
                Message = priceList.Message,
                Status = priceList.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPriceListDto>>> GetAllPriceListsByRestaurant(string restaurantId)
        {
            var priceList = await _repositoryManager.PriceList
                .GetAllPriceListsByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetPriceListDto>>()
            {
                Data = mapper.Map<List<GetPriceListDto>>(priceList.Data),
                Message = priceList.Message,
                Status = priceList.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPriceListDto>>> GetAllSelectable(string restaurantId)
        {
            var priceList = await _repositoryManager.PriceList
                .GetAllSelectable(restaurantId, false);

            return new ServiceResponseModel<List<GetPriceListDto>>()
            {
                Data = mapper.Map<List<GetPriceListDto>>(priceList.Data),
                Message = priceList.Message,
                Status = priceList.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetNonDiscountItems(string restaurantId, string revCenterId, bool trackChanges)
        {
            // string cacheKey = $"DiscountItems_{restaurantId}_{sourceId}_{revCenterId}";

            // // Try to get the result from cache
            // if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetDiscountItemDto>> cachedResult))
            // {
            //     return cachedResult;
            // }
            


            var toAdd = new List<GetNonDiscItemDto> ();
                        
            var items = await _repositoryManager.Item
            .GetAllItemsByRevenueCenter(restaurantId, revCenterId, true, trackChanges);
           foreach(var item in items.Data)
           {
                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                    .FirstOrDefaultAsync(c => c.ItemId == item.Id);

                if(disc == null)
                {
                    var priceItem = new GetNonDiscItemDto
                    {
                        Id = item.Id,
                        Name = item.Name,
                        ItemGroup = item.ItemGroup,
                        SellingPrice = item.SellingPrice,
                                   
                            
                    }; 
                    
                    toAdd.Add(priceItem);
                }
                
            }

            var result = toAdd;

           return new ServiceResponseModel<List<GetNonDiscItemDto>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetNonDiscountPackages(string restaurantId, string revCenterId, bool trackChanges)
        {
            // string cacheKey = $"DiscountItems_{restaurantId}_{sourceId}_{revCenterId}";

            // // Try to get the result from cache
            // if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetDiscountItemDto>> cachedResult))
            // {
            //     return cachedResult;
            // }
            


            var toAdd = new List<GetNonDiscItemDto> ();
                        
            var items = await _repositoryManager.ItemPackage
            .GetAllItemPackageByRevCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                    .FirstOrDefaultAsync(c => c.ItemPackageId == item.Id);

                if(disc == null)
                {
                    var priceItem = new GetNonDiscItemDto
                    {
                        Id = item.Id,
                        Name = item.Name,
                        ItemGroup = item.ItemGroup,
                        SellingPrice = item.SellingPrice,
                                   
                            
                    }; 
                    
                    toAdd.Add(priceItem);
                }
                
            }

            var result = toAdd;

           return new ServiceResponseModel<List<GetNonDiscItemDto>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetNonDiscountParents(string restaurantId, string revCenterId, bool trackChanges)
        {
            // string cacheKey = $"DiscountItems_{restaurantId}_{sourceId}_{revCenterId}";

            // // Try to get the result from cache
            // if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetDiscountItemDto>> cachedResult))
            // {
            //     return cachedResult;
            // }
            


            var toAdd = new List<GetNonDiscItemDto> ();
                        
            var items = await _repositoryManager.ItemParent
            .GetAllItemParentByRevCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                    .FirstOrDefaultAsync(c => c.ItemParentId == item.Id);

                if(disc == null)
                {
                    var priceItem = new GetNonDiscItemDto
                    {
                        Id = item.Id,
                        Name = item.Name,
                        ItemGroup = item.ItemGroup,
                        SellingPrice = item.SellingPrice,
                                   
                            
                    }; 
                    
                    toAdd.Add(priceItem);
                }
                
            }

            var result = toAdd;

           return new ServiceResponseModel<List<GetNonDiscItemDto>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }


        public async Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetAllDiscountItems(string restaurantId, string revCenterId, bool trackChanges)
        {
            // string cacheKey = $"DiscountItems_{restaurantId}_{revCenterId}";

            // // Try to get the result from cache
            // if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetNonDiscItemDto>> cachedResult))
            // {
            //     return cachedResult;
            // }
            


            var toAdd = new List<GetNonDiscItemDto> ();
            //var ptg = priceList.Data.Percentage / 100;
                        
            var items = await _repositoryManager.Item
            .GetAllItemsByRevenueCenter(restaurantId, revCenterId, true, trackChanges);
           //var items = await _repositoryManager.Item.POSGetAllItemsByRevenueCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                // var itemrev = await _repositoryManager.ItemRevenueCenter.ListItems(trackChanges)
                // .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemId == item.Id);

                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                        .FirstOrDefaultAsync(c => c.ItemId == item.Id);

                    if(disc != null)
                    {
                        var priceItem = new GetNonDiscItemDto()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            ItemGroup = item.ItemGroup,
                            // ItemClassId = item.ItemClassId,
                            // ItemClass = item.ItemClass.Name,
                            // ItemGroup = item.ItemGroup,
                            // DiscountCodeId =  disc?.DiscountCodeId,
                            // DiscountPercent = disc != null? disc.DiscountCode.Value : 0,
                            // ExpiryDate = disc?.DiscountCode.ExpiryDate, 
                            //PlPercent = priceList.Data.Percentage,
                            SellingPrice = item.SellingPrice,
                            // RevenueCenters = item.RevenueCenters.Select(c => new GetItemRevenueCenterDto ()
                            // {
                            //     ItemId = c.ItemId,
                            //     Item = c.Item.Name,
                            //     RevenueCenter = c.RevenueCenter.Name,
                            //     RevenueCenterId = c.RevenueCenterId,
                            //     SellingPrice = c.Price,
                            //     CostPrice = c.CostPrice

                            // }).ToList(),
                            // PreparationAreas = item.PreparationAreas.Select(c => new GetRevCenterAreaDto ()
                            // {
                            //     Id = c.Id,
                            //     ItemPreparationAreaId = c.ItemPreparationAreaId,
                            //     ItemPreparationArea = c.ItemPreparationArea.Name,
                            //     Item = c.Item.Name,
                            //     ItemId = c.ItemId,
                            //     PrinterIp = c.PrinterIp,

                            // }).ToList(),
                            // Sources = item.Sources.Select(c => new GetItemSourceDto ()
                            // {
                            //     SourceId = c.SourceId

                            // }).ToList(),
                            // RecipeParents = item.RecipeParents.Select(c => new GetRecipeParentDto ()
                            // {
                            //     Id = c.Id,
                            //     Name = c.Name,
                            //     Unit = c.Unit,
                            //     SellingPrice = c.SellingPrice,
                            //     Quantity = c.Quantity,
                            //     MaxQty = c.MaxQty,
                            //     UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                            //     ItemParent = new GetSimpleItemParentDto ()
                            //     {
                            //         Id = c.Id,
                            //         ItemClassId = c.ItemParent.ItemClassId,
                            //         ItemClass = c.ItemParent.ItemClass.Name,
                            //         InnerPrice = c.ItemParent.InnerPrice,
                            //         ItemGroup = c.ItemParent.ItemGroup,
                            //         ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                            //         {
                            //             ItemId = c.ItemId,
                            //             ItemClassId = c.Item.ItemClassId,
                            //             ItemName = c.Item.Name,
                            //             ItemGroup = c.Item.ItemGroup,
                            //             ItemPreparationAreaId = c.ItemPreparationAreaId,
                            //             CostPrice = c.Item.CostPrice,
                            //             SellingPrice = c.SellingPrice,
                            //         }).ToList(),
                                    
                                    



                            //     }

                            // }).ToList(),
                            // CostPrice = item.CostPrice,
                            // ToppingClass = item.ToppingClass?.Name,
                            // ToppingClassId = item.ToppingClass == null ? null : item.ToppingClassId,
                            // ImageUrl = item.ImageUrl,
                            // SlideImage = item.SlideImage,
                            // TaxId = item.TaxId,
                            // Unit = (int)item.Unit,
                            // UnitOfMeasure = item.UnitOfMeasurement.Name,
                            // BaseUnit = item.BaseUnit,
                            // Limit = item.Limit,
                            // HasRecipeParents = item.HasRecipeParents,
                            // IsVariablePrice = item.IsVariablePrice


                        }; 
                        
                        toAdd.Add(priceItem);
                
                            
                }

                
                    
            }

            var result = toAdd;


            // Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            // _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            //return result;


           return new ServiceResponseModel<List<GetNonDiscItemDto>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetAllDiscountPackages(string restaurantId, string revCenterId, bool trackChanges)
        {
            // string cacheKey = $"DiscountItems_{restaurantId}_{revCenterId}";

            // // Try to get the result from cache
            // if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetNonDiscItemDto>> cachedResult))
            // {
            //     return cachedResult;
            // }
            


            var toAdd = new List<GetNonDiscItemDto> ();
            //var ptg = priceList.Data.Percentage / 100;
                        
            var items = await _repositoryManager.ItemPackage
            .GetAllItemPackageByRevCenter(restaurantId, revCenterId, trackChanges);
           //var items = await _repositoryManager.Item.POSGetAllItemsByRevenueCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                // var itemrev = await _repositoryManager.ItemRevenueCenter.ListItems(trackChanges)
                // .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemId == item.Id);

                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                        .FirstOrDefaultAsync(c => c.ItemPackageId == item.Id);

                    if(disc != null)
                    {
                        var priceItem = new GetNonDiscItemDto()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            ItemGroup = item.ItemGroup,
                            // ItemClassId = item.ItemClassId,
                            // ItemClass = item.ItemClass.Name,
                            // ItemGroup = item.ItemGroup,
                            // DiscountCodeId =  disc?.DiscountCodeId,
                            // DiscountPercent = disc != null? disc.DiscountCode.Value : 0,
                            // ExpiryDate = disc?.DiscountCode.ExpiryDate, 
                            //PlPercent = priceList.Data.Percentage,
                            SellingPrice = item.SellingPrice,
                            // RevenueCenters = item.RevenueCenters.Select(c => new GetItemRevenueCenterDto ()
                            // {
                            //     ItemId = c.ItemId,
                            //     Item = c.Item.Name,
                            //     RevenueCenter = c.RevenueCenter.Name,
                            //     RevenueCenterId = c.RevenueCenterId,
                            //     SellingPrice = c.Price,
                            //     CostPrice = c.CostPrice

                            // }).ToList(),
                            // PreparationAreas = item.PreparationAreas.Select(c => new GetRevCenterAreaDto ()
                            // {
                            //     Id = c.Id,
                            //     ItemPreparationAreaId = c.ItemPreparationAreaId,
                            //     ItemPreparationArea = c.ItemPreparationArea.Name,
                            //     Item = c.Item.Name,
                            //     ItemId = c.ItemId,
                            //     PrinterIp = c.PrinterIp,

                            // }).ToList(),
                            // Sources = item.Sources.Select(c => new GetItemSourceDto ()
                            // {
                            //     SourceId = c.SourceId

                            // }).ToList(),
                            // RecipeParents = item.RecipeParents.Select(c => new GetRecipeParentDto ()
                            // {
                            //     Id = c.Id,
                            //     Name = c.Name,
                            //     Unit = c.Unit,
                            //     SellingPrice = c.SellingPrice,
                            //     Quantity = c.Quantity,
                            //     MaxQty = c.MaxQty,
                            //     UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                            //     ItemParent = new GetSimpleItemParentDto ()
                            //     {
                            //         Id = c.Id,
                            //         ItemClassId = c.ItemParent.ItemClassId,
                            //         ItemClass = c.ItemParent.ItemClass.Name,
                            //         InnerPrice = c.ItemParent.InnerPrice,
                            //         ItemGroup = c.ItemParent.ItemGroup,
                            //         ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                            //         {
                            //             ItemId = c.ItemId,
                            //             ItemClassId = c.Item.ItemClassId,
                            //             ItemName = c.Item.Name,
                            //             ItemGroup = c.Item.ItemGroup,
                            //             ItemPreparationAreaId = c.ItemPreparationAreaId,
                            //             CostPrice = c.Item.CostPrice,
                            //             SellingPrice = c.SellingPrice,
                            //         }).ToList(),
                                    
                                    



                            //     }

                            // }).ToList(),
                            // CostPrice = item.CostPrice,
                            // ToppingClass = item.ToppingClass?.Name,
                            // ToppingClassId = item.ToppingClass == null ? null : item.ToppingClassId,
                            // ImageUrl = item.ImageUrl,
                            // SlideImage = item.SlideImage,
                            // TaxId = item.TaxId,
                            // Unit = (int)item.Unit,
                            // UnitOfMeasure = item.UnitOfMeasurement.Name,
                            // BaseUnit = item.BaseUnit,
                            // Limit = item.Limit,
                            // HasRecipeParents = item.HasRecipeParents,
                            // IsVariablePrice = item.IsVariablePrice


                        }; 
                        
                        toAdd.Add(priceItem);
                
                            
                }

                
                    
            }

            var result = toAdd;


            // Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            // _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            //return result;


           return new ServiceResponseModel<List<GetNonDiscItemDto>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetAllDiscountParents(string restaurantId, string revCenterId, bool trackChanges)
        {
            // string cacheKey = $"DiscountItems_{restaurantId}_{revCenterId}";

            // // Try to get the result from cache
            // if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetNonDiscItemDto>> cachedResult))
            // {
            //     return cachedResult;
            // }
            


            var toAdd = new List<GetNonDiscItemDto> ();
            //var ptg = priceList.Data.Percentage / 100;
                        
            var items = await _repositoryManager.Item
            .GetAllItemsByRevenueCenter(restaurantId, revCenterId, true, trackChanges);
           //var items = await _repositoryManager.Item.POSGetAllItemsByRevenueCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                // var itemrev = await _repositoryManager.ItemRevenueCenter.ListItems(trackChanges)
                // .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemId == item.Id);

                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                        .FirstOrDefaultAsync(c => c.ItemParentId == item.Id);

                    if(disc != null)
                    {
                        var priceItem = new GetNonDiscItemDto()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            // ItemClassId = item.ItemClassId,
                            // ItemClass = item.ItemClass.Name,
                            ItemGroup = item.ItemGroup,
                            // DiscountCodeId =  disc?.DiscountCodeId,
                            // DiscountPercent = disc != null? disc.DiscountCode.Value : 0,
                            // ExpiryDate = disc?.DiscountCode.ExpiryDate, 
                            //PlPercent = priceList.Data.Percentage,
                            SellingPrice = item.SellingPrice,
                            // RevenueCenters = item.RevenueCenters.Select(c => new GetItemRevenueCenterDto ()
                            // {
                            //     ItemId = c.ItemId,
                            //     Item = c.Item.Name,
                            //     RevenueCenter = c.RevenueCenter.Name,
                            //     RevenueCenterId = c.RevenueCenterId,
                            //     SellingPrice = c.Price,
                            //     CostPrice = c.CostPrice

                            // }).ToList(),
                            // PreparationAreas = item.PreparationAreas.Select(c => new GetRevCenterAreaDto ()
                            // {
                            //     Id = c.Id,
                            //     ItemPreparationAreaId = c.ItemPreparationAreaId,
                            //     ItemPreparationArea = c.ItemPreparationArea.Name,
                            //     Item = c.Item.Name,
                            //     ItemId = c.ItemId,
                            //     PrinterIp = c.PrinterIp,

                            // }).ToList(),
                            // Sources = item.Sources.Select(c => new GetItemSourceDto ()
                            // {
                            //     SourceId = c.SourceId

                            // }).ToList(),
                            // RecipeParents = item.RecipeParents.Select(c => new GetRecipeParentDto ()
                            // {
                            //     Id = c.Id,
                            //     Name = c.Name,
                            //     Unit = c.Unit,
                            //     SellingPrice = c.SellingPrice,
                            //     Quantity = c.Quantity,
                            //     MaxQty = c.MaxQty,
                            //     UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                            //     ItemParent = new GetSimpleItemParentDto ()
                            //     {
                            //         Id = c.Id,
                            //         ItemClassId = c.ItemParent.ItemClassId,
                            //         ItemClass = c.ItemParent.ItemClass.Name,
                            //         InnerPrice = c.ItemParent.InnerPrice,
                            //         ItemGroup = c.ItemParent.ItemGroup,
                            //         ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                            //         {
                            //             ItemId = c.ItemId,
                            //             ItemClassId = c.Item.ItemClassId,
                            //             ItemName = c.Item.Name,
                            //             ItemGroup = c.Item.ItemGroup,
                            //             ItemPreparationAreaId = c.ItemPreparationAreaId,
                            //             CostPrice = c.Item.CostPrice,
                            //             SellingPrice = c.SellingPrice,
                            //         }).ToList(),
                                    
                                    



                            //     }

                            // }).ToList(),
                            // CostPrice = item.CostPrice,
                            // ToppingClass = item.ToppingClass?.Name,
                            // ToppingClassId = item.ToppingClass == null ? null : item.ToppingClassId,
                            // ImageUrl = item.ImageUrl,
                            // SlideImage = item.SlideImage,
                            // TaxId = item.TaxId,
                            // Unit = (int)item.Unit,
                            // UnitOfMeasure = item.UnitOfMeasurement.Name,
                            // BaseUnit = item.BaseUnit,
                            // Limit = item.Limit,
                            // HasRecipeParents = item.HasRecipeParents,
                            // IsVariablePrice = item.IsVariablePrice


                        }; 
                        
                        toAdd.Add(priceItem);
                
                            
                }

                
                    
            }

            var result = toAdd;


            // Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            // _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            //return result;


           return new ServiceResponseModel<List<GetNonDiscItemDto>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        //Fetch Discounted Items by Source
        public async Task<ServiceResponseModel<List<GetDiscountItemDto>>> WebDiscountItems(string sourceId, string restaurantId, string revCenterId, bool trackChanges)
        {
            string cacheKey = $"DiscountItems_{restaurantId}_{revCenterId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetDiscountItemDto>> cachedResult))
            {
                return cachedResult;
            }
            


            var toAdd = new List<GetDiscountItemDto> ();
            //var ptg = priceList.Data.Percentage / 100;
                        
            var items = await _repositoryManager.Item
            .GetAllItemsBySource(sourceId, restaurantId, revCenterId, trackChanges);
           //var items = await _repositoryManager.Item.POSGetAllItemsByRevenueCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                // var itemrev = await _repositoryManager.ItemRevenueCenter.ListItems(trackChanges)
                // .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemId == item.Id);

                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                        .Where(c => c.DiscountCode.ExpiryDate > DateTime.UtcNow)
                        .FirstOrDefaultAsync(c => c.ItemId == item.Id);

                    
                        var priceItem = new GetDiscountItemDto()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            ItemClassId = item.ItemClassId,
                            ItemClass = item.ItemClass.Name,
                            ItemGroup = item.ItemGroup,
                            Description = item.Description,
                            Discount = new GetDiscitemDto ()
                            {
                                UseType = disc?.DiscountCode.DiscountUseType,
                                Id = disc?.DiscountCodeId,
                                Code = disc?.DiscountCode.Code,
                                Value = disc != null? (disc.DiscountCode.DiscountUseType == "Amount" 
                                ? disc.DiscountCode.Amount 
                                : disc.DiscountCode.Value) : 0,
                                ExpiryDate = disc?.DiscountCode.ExpiryDate

                            },
                            // DiscountCodeId =  disc?.DiscountCodeId,
                            // DiscountPercent = disc != null? disc.DiscountCode.Value : 0,
                            // ExpiryDate = disc?.DiscountCode.ExpiryDate, 
                            //PlPercent = priceList.Data.Percentage,
                            SellingPrice = item.SellingPrice,
                            RevenueCenters = item.RevenueCenters.Select(c => new GetItemRevenueCenterDto ()
                            {
                                ItemId = c.ItemId,
                                Item = c.Item.Name,
                                RevenueCenter = c.RevenueCenter.Name,
                                RevenueCenterId = c.RevenueCenterId,
                                SellingPrice = c.Price,
                                CostPrice = c.CostPrice

                            }).ToList(),
                            PreparationAreas = item.PreparationAreas.Select(c => new GetRevCenterAreaDto ()
                            {
                                Id = c.Id,
                                ItemPreparationAreaId = c.ItemPreparationAreaId,
                                ItemPreparationArea = c.ItemPreparationArea.Name,
                                Item = c.Item.Name,
                                ItemId = c.ItemId,
                                PrinterIp = c.PrinterIp,

                            }).ToList(),
                            Sources = item.Sources.Select(c => new GetItemSourceDto ()
                            {
                                SourceId = c.SourceId

                            }).ToList(),
                            RecipeParents = item.RecipeParents.Select(c => new GetRecipeParentDto ()
                            {
                                Id = c.Id,
                                ItemParentId = c.ItemParentId,
                                Name = c.Name,
                                Unit = c.Unit,
                                SellingPrice = c.SellingPrice,
                                Quantity = c.Quantity,
                                MaxQty = c.MaxQty,
                                UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                                ItemParent = new GetSimpleItemParentDto ()
                                {
                                    Id = c.Id,
                                    ItemParentId = c.ItemParent.Id,
                                    ItemClassId = c.ItemParent.ItemClassId,
                                    ItemClass = c.ItemParent.ItemClass.Name,
                                    InnerPrice = c.ItemParent.InnerPrice,
                                    ItemGroup = c.ItemParent.ItemGroup,
                                    ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                                    {
                                        ItemId = c.ItemId,
                                        ItemClassId = c.Item.ItemClassId,
                                        ItemName = c.Item.Name,
                                        ItemGroup = c.Item.ItemGroup,
                                        ItemPreparationAreaId = c.ItemPreparationArea == null ? null : c.ItemPreparationAreaId,
                                        CostPrice = c.Item.CostPrice,
                                        SellingPrice = c.SellingPrice,
                                    }).ToList(),
                                    
                                    



                                }

                            }).ToList(),
                            CostPrice = item.CostPrice,
                            ToppingClass = item.ToppingClass?.Name,
                            ToppingClassId = item.ToppingClass == null ? null : item.ToppingClassId,
                            ImageUrl = item.ImageUrl,
                            SlideImage = item.SlideImage,
                            TaxId = item.TaxId,
                            Unit = (int)item.Unit,
                            UnitOfMeasure = item.UnitOfMeasurement.Name,
                            BaseUnit = item.BaseUnit,
                            Limit = item.Limit,
                            HasRecipeParents = item.HasRecipeParents,
                            IsVariablePrice = item.IsVariablePrice,
                            ToppingRequired = item.ToppingRequired


                        }; 
                        
                        toAdd.Add(priceItem);
                
                    
            }

            var result = toAdd;


            //Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 5 seconds
                .SetAbsoluteExpiration(TimeSpan.FromSeconds(25)); //temp but no longer than 25 seconds

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            //return result;


           return new ServiceResponseModel<List<GetDiscountItemDto>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }
        
        public async Task<ServiceResponseModel<List<GetDiscountItemDto>>> WhatsappDiscountItems(string sourceId, string restaurantId, string revCenterId, List<string> itemIds, bool trackChanges)
        {
            string cacheKey = $"WhatsappItems_{restaurantId}_{revCenterId}_{sourceId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetDiscountItemDto>> cachedResult))
            {
                return cachedResult;
            }
            


            var toAdd = new List<GetDiscountItemDto> ();
            //var ptg = priceList.Data.Percentage / 100;
                        
            // var items = await _repositoryManager.Item
            // .GetAllItemsBySource(sourceId, restaurantId, revCenterId, trackChanges);
           //var items = await _repositoryManager.Item.POSGetAllItemsByRevenueCenter(restaurantId, revCenterId, trackChanges);
           foreach(var items in itemIds)
           {
                var item = await _repositoryManager.Item.GetItem(items, trackChanges);
                if (item.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<List<GetDiscountItemDto>>()
                    {
                        Message = "Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }
                // var itemrev = await _repositoryManager.ItemRevenueCenter.ListItems(trackChanges)
                    // .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemId == item.Id);

                    var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                        .Where(c => c.DiscountCode.ExpiryDate > DateTime.UtcNow)
                        .FirstOrDefaultAsync(c => c.ItemId == item.Data.Id);

                    
                        var priceItem = new GetDiscountItemDto()
                        {
                            Id = item.Data.Id,
                            Name = item.Data.Name,
                            ItemClassId = item.Data.ItemClassId,
                            ItemClass = item.Data.ItemClass.Name,
                            ItemGroup = item.Data.ItemGroup,
                            Discount = new GetDiscitemDto ()
                            {
                                UseType = disc?.DiscountCode.DiscountUseType,
                                Id = disc?.DiscountCodeId,
                                Code = disc?.DiscountCode.Code,
                                Value = disc != null? (disc.DiscountCode.DiscountUseType == "Amount" 
                                ? disc.DiscountCode.Amount 
                                : disc.DiscountCode.Value) : 0,
                                ExpiryDate = disc?.DiscountCode.ExpiryDate

                            },
                            // DiscountCodeId =  disc?.DiscountCodeId,
                            // DiscountPercent = disc != null? disc.DiscountCode.Value : 0,
                            // ExpiryDate = disc?.DiscountCode.ExpiryDate, 
                            //PlPercent = priceList.Data.Percentage,
                            SellingPrice = item.Data.SellingPrice,
                            RevenueCenters = item.Data.RevenueCenters.Select(c => new GetItemRevenueCenterDto ()
                            {
                                ItemId = c.ItemId,
                                Item = c.Item.Name,
                                RevenueCenter = c.RevenueCenter.Name,
                                RevenueCenterId = c.RevenueCenterId,
                                SellingPrice = c.Price,
                                CostPrice = c.CostPrice

                            }).ToList(),
                            PreparationAreas = item.Data.PreparationAreas.Select(c => new GetRevCenterAreaDto ()
                            {
                                Id = c.Id,
                                ItemPreparationAreaId = c.ItemPreparationAreaId,
                                ItemPreparationArea = c.ItemPreparationArea.Name,
                                Item = c.Item.Name,
                                ItemId = c.ItemId,
                                PrinterIp = c.PrinterIp,

                            }).ToList(),
                            Sources = item.Data.Sources.Select(c => new GetItemSourceDto ()
                            {
                                SourceId = c.SourceId

                            }).ToList(),
                            RecipeParents = item.Data.RecipeParents.Select(c => new GetRecipeParentDto ()
                            {
                                Id = c.Id,
                                ItemParentId = c.ItemParent.Id,
                                Name = c.Name,
                                Unit = c.Unit,
                                SellingPrice = c.SellingPrice,
                                Quantity = c.Quantity,
                                MaxQty = c.MaxQty,
                                UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                                ItemParent = new GetSimpleItemParentDto ()
                                {
                                    Id = c.Id,
                                    ItemParentId = c.ItemParent.Id,
                                    ItemClassId = c.ItemParent.ItemClassId,
                                    ItemClass = c.ItemParent.ItemClass.Name,
                                    InnerPrice = c.ItemParent.InnerPrice,
                                    ItemGroup = c.ItemParent.ItemGroup,
                                    ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                                    {
                                        ItemId = c.ItemId,
                                        ItemClassId = c.Item.ItemClassId,
                                        ItemName = c.Item.Name,
                                        ItemGroup = c.Item.ItemGroup,
                                        ItemPreparationAreaId = c.ItemPreparationAreaId,
                                        CostPrice = c.Item.CostPrice,
                                        SellingPrice = c.SellingPrice,
                                    }).ToList(),
                                    
                                    



                                }

                            }).ToList(),
                            CostPrice = item.Data.CostPrice,
                            ToppingClass = item.Data.ToppingClass?.Name,
                            ToppingClassId = item.Data.ToppingClass == null ? null : item.Data.ToppingClassId,
                            ImageUrl = item.Data.ImageUrl,
                            SlideImage = item.Data.SlideImage,
                            TaxId = item.Data.TaxId,
                            Unit = (int)item.Data.Unit,
                            UnitOfMeasure = item.Data.UnitOfMeasurement.Name,
                            BaseUnit = item.Data.BaseUnit,
                            Limit = item.Data.Limit,
                            HasRecipeParents = item.Data.HasRecipeParents,
                            IsVariablePrice = item.Data.IsVariablePrice


                        }; 
                        
                        toAdd.Add(priceItem);
                
                    
            }

            var result = toAdd;


            //Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            //return result;


           return new ServiceResponseModel<List<GetDiscountItemDto>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<List<GetDiscountItemPackageDto>>> GetWebDiscountPackages(string restaurantId, string revCenterId, string sourceId, bool trackChanges)
        {

            string cacheKey = $"PriceListItems_{restaurantId}_{revCenterId}_{sourceId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetDiscountItemPackageDto>> cachedResult))
            {
                return cachedResult;
            }

            // var priceList = await _repositoryManager.PriceList.GetPriceList(priceListId, trackChanges);
            // if (priceList.Status != ResponseStatus.Success)
            // {
            //     return new ServiceResponseModel<List<GetSimplifiedItemPackageDto>> ()
            //     {
            //         Message = "Price List Not Found",
            //         Status = ResponseStatus.NotFound

            //     };
            // }

            var toAdd = new List<GetDiscountItemPackageDto>();
            //var ptg = priceList.Data.Percentage / 100;


            var items = await _repositoryManager.ItemPackage.GetCallCenterPackages(restaurantId, revCenterId, sourceId, trackChanges);
            foreach (var item in items.Data)
            {
                // var itemrev = await _repositoryManager.PackageRevenueCenter.ListItems(trackChanges)
                // .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemPackageId == item.Id);

                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                        .Where(c => c.DiscountCode.ExpiryDate > DateTime.UtcNow)
                        .FirstOrDefaultAsync(c => c.ItemPackageId == item.Id);


                var priceItem = new GetDiscountItemPackageDto()
                {
                    Id = item.Id,
                    Name = item.Name,
                    ItemClassId = item.ItemClassId,
                    ItemClass = item.ItemClass.Name,
                    ItemGroup = item.ItemGroup,
                    SellingPrice = item.SellingPrice,
                    ToppingRequired = item.ToppingRequired,
                    ToppingClassId = item.ToppingClass?.Id,
                    ToppingClass = item.ToppingClass?.Name,
                    Discount = new GetDiscPkgDto()
                    {
                        UseType = disc?.DiscountCode.DiscountUseType,
                        Id = disc?.DiscountCodeId,
                        Code = disc?.DiscountCode.Code,
                        Value = disc != null ? (disc.DiscountCode.DiscountUseType == "Amount"
                            ? disc.DiscountCode.Amount
                            : disc.DiscountCode.Value) : 0,
                        ExpiryDate = disc?.DiscountCode.ExpiryDate

                    },
                    //PlPercent = priceList.Data.Percentage,
                    IsActive = item.IsActive,
                    RevenueCenters = item.RevenueCenters.Select(c => new GetPackageRevenueCenterDto()
                    {
                        ItemPackage = c.ItemPackage.Name,
                        ItemPackageId = c.ItemPackageId,
                        RevenueCenter = c.RevenueCenter.Name,
                        RevenueCenterId = c.RevenueCenterId,
                        SellingPrice = c.Price

                    }).ToList(),
                    Items = item.Items.Select(c => new GetPackageItemDto()
                    {
                        Name = c.Name,
                        Id = c.Id,
                        Unit = c.Unit,
                        CostPrice = c.CostPrice,
                        SellingPrice = c.SellingPrice,
                        Quantity = c.Quantity,
                        ItemId = c.ItemId,
                        ItemClassId = c.Item.ItemClassId,
                        ItemName = c.Item.Name,
                        ItemPreparationAreaId = c.ItemPreparationAreaId,
                        ItemGroup = c.Item.ItemGroup,
                        ItemUnit = (int)c.Item.Unit,
                        Limit = c.Item.Limit,
                        BaseUnit = c.Item.BaseUnit,
                        RecipeParents = c.Item.RecipeParents.Select(c => new GetRecipeParentDto()
                        {
                            Id = c.Id,
                            Name = c.Name,
                            Unit = c.Unit,
                            SellingPrice = c.SellingPrice,
                            Quantity = c.Quantity,
                            MaxQty = c.MaxQty,
                            UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                            ItemParent = new GetSimpleItemParentDto()
                            {
                                Id = c.Id,
                                ItemClassId = c.ItemParent.ItemClassId,
                                ItemClass = c.ItemParent.ItemClass.Name,
                                InnerPrice = c.ItemParent.InnerPrice,
                                ItemGroup = c.ItemParent.ItemGroup,
                                ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                                {
                                    ItemId = c.ItemId,
                                    ItemClassId = c.Item.ItemClassId,
                                    ItemName = c.Item.Name,
                                    ItemGroup = c.Item.ItemGroup,
                                    ItemPreparationAreaId = c.ItemPreparationAreaId,
                                    CostPrice = c.Item.CostPrice,
                                    SellingPrice = c.SellingPrice,
                                }).ToList(),
                            }


                        }).ToList()


                    }).ToList(),
                    ParentItems = item.ParentItems.Select(c => new GetPackageParentItemDto()
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Unit = c.Unit,
                        CostPrice = c.CostPrice,
                        SellingPrice = c.SellingPrice,
                        Quantity = c.Quantity,
                        ItemParent = new GetSimpleItemParentDto()
                        {
                            Id = c.Id,
                            ItemClassId = c.ItemParent.ItemClassId,
                            ItemClass = c.ItemParent.ItemClass.Name,
                            InnerPrice = c.ItemParent.InnerPrice,
                            ItemGroup = c.ItemParent.ItemGroup,
                            ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                            {
                                ItemId = c.ItemId,
                                ItemClassId = c.Item.ItemClassId,
                                ItemName = c.Item.Name,
                                ItemGroup = c.Item.ItemGroup,
                                CostPrice = c.Item.CostPrice,
                                SellingPrice = c.SellingPrice,
                            }).ToList(),
                        }

                    }).ToList()



                };

                toAdd.Add(priceItem);
            }

            var result = toAdd;


            // Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

            var cacheEntryOptions = new MemoryCacheEntryOptions()
           .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
           .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);


            return new ServiceResponseModel<List<GetDiscountItemPackageDto>>()
            {
                Data = toAdd,
                Message = "success",
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<List<GetDiscountItemParentDto>>> GetWebDiscountParents(string restaurantId, string sourceId, string revCenterId, bool trackChanges)
        {
        

            var toAdd = new List<GetDiscountItemParentDto>();
            //var ptg = priceList.Data.Percentage / 100;
                        

           var items = await _repositoryManager.ItemParent.GetAllItemParentsBySource(restaurantId, sourceId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                var disc = await _repositoryManager.DiscountItem.ListItems(trackChanges)
                            .Where(c => c.DiscountCode.ExpiryDate > DateTime.UtcNow)
                            .FirstOrDefaultAsync(c => c.ItemParentId == item.Id);
                    
                    var priceItem = new GetDiscountItemParentDto ()
                    {
                        Id = item.Id,
                        Name = item.Name,
                        ItemClassId = item.ItemClassId,
                        ItemClass = item.ItemClass.Name,
                        ItemGroup = item.ItemGroup,
                        SellingPrice = item.SellingPrice,
                        ToppingRequired = item.ToppingRequired,
                        ToppingClassId = item.ToppingClass?.Id,
                        ToppingClass = item.ToppingClass?.Name,
                        Discount = new GetDiscPrtDto ()
                            {
                                UseType = disc?.DiscountCode.DiscountUseType,
                                Id = disc?.DiscountCodeId,
                                Code = disc?.DiscountCode.Code,
                                Value = disc != null? (disc.DiscountCode.DiscountUseType == "Amount" 
                                ? disc.DiscountCode.Amount 
                                : disc.DiscountCode.Value) : 0,
                                ExpiryDate = disc?.DiscountCode.ExpiryDate

                            },
                        //PlPercent = priceList.Data.Percentage,
                        InnerPrice = item.InnerPrice,
                        ImageUrl = item.ImageUrl,
                        IsActive = item.IsActive,
                        RevenueCenters = item.RevenueCenters.Select(c => new GetParentRevenueCenterDto ()
                        {
                            ItemParentId = c.ItemParentId,
                            ItemParent = c.ItemParent.Name,
                            RevenueCenter = c.RevenueCenter.Name,
                            RevenueCenterId = c.RevenueCenterId,
                            SellingPrice = c.Price

                        }).ToList(),
                        ItemsInParent = item.ItemsInParent.Select(c => new GetParentItemDto ()
                        {
                            ItemId = c.ItemId,
                            ItemClassId = c.Item.ItemClassId,
                            ItemName = c.Item.Name,
                            ItemGroup = c.Item.ItemGroup,
                            ItemPreparationAreaId = c.ItemPreparationAreaId,
                            CostPrice = c.CostPrice,
                            SellingPrice = c.SellingPrice,
                            RecipeParents = c.Item.RecipeParents.Select(c => new GetRecipeParentDto ()
                            {
                                Id = c.Id,
                                Name = c.Name,
                                Unit = c.Unit,
                                SellingPrice = c.SellingPrice,
                                Quantity = c.Quantity,
                                MaxQty = c.MaxQty,
                                UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,

                            }).ToList()

                        }).ToList(),
                        

                    }; 
                    
                    toAdd.Add(priceItem);
                
           }

           var result = toAdd;

            // Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

            //  var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
            //     .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            // _memoryCache.Set(cacheKey, result, cacheEntryOptions);


           return new ServiceResponseModel<List<GetDiscountItemParentDto>>()
           {
               Data = toAdd,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetAllItemsByPriceList(string restaurantId, string priceListId, string revCenterId, bool trackChanges)
        {
            string cacheKey = $"PriceListItems_{restaurantId}_{priceListId}_{revCenterId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetSimplifiedItemDtoV2>> cachedResult))
            {
                return cachedResult;
            }
            

            var priceList = await _repositoryManager.PriceList.GetPriceList(priceListId, trackChanges);
            if (priceList.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<GetSimplifiedItemDtoV2>> ()
                {
                    Message = "Price List Not Found",
                    Status = ResponseStatus.NotFound

                };
            }

            var toAdd = new List<GetSimplifiedItemDtoV2> ();
            var ptg = priceList.Data.Percentage / 100;
                        

           var items = await _repositoryManager.Item.POSGetAllItemsByRevenueCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                var itemrev = await _repositoryManager.ItemRevenueCenter.ListItems(trackChanges)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemId == item.Id);

                if(itemrev is null)
                {
                    continue;
                }
                else
                {
                    var priceItem = new GetSimplifiedItemDtoV2()
                    {
                        Id = item.Id,
                        Name = item.Name,
                        ItemClassId = item.ItemClassId,
                        ItemClass = item.ItemClass.Name,
                        ItemGroup = item.ItemGroup,
                        PlPercent = priceList.Data.Percentage,
                        SellingPrice = itemrev.Price + (itemrev.Price * ptg),
                        RevenueCenters = item.RevenueCenters.Select(c => new GetItemRevenueCenterDto ()
                        {
                            ItemId = c.ItemId,
                            Item = c.Item.Name,
                            RevenueCenter = c.RevenueCenter.Name,
                            RevenueCenterId = c.RevenueCenterId,
                            SellingPrice = c.Price,
                            CostPrice = c.CostPrice

                        }).ToList(),
                        PreparationAreas = item.PreparationAreas.Select(c => new GetRevCenterAreaDto ()
                        {
                            Id = c.Id,
                            ItemPreparationAreaId = c.ItemPreparationAreaId,
                            ItemPreparationArea = c.ItemPreparationArea.Name,
                            Item = c.Item.Name,
                            ItemId = c.ItemId,
                            PrinterIp = c.PrinterIp,

                        }).ToList(),
                        Sources = item.Sources.Select(c => new GetItemSourceDto ()
                        {
                            SourceId = c.SourceId

                        }).ToList(),
                        RecipeParents = item.RecipeParents.Select(c => new GetRecipeParentDto ()
                        {
                            Id = c.Id,
                            Name = c.Name,
                            Unit = c.Unit,
                            SellingPrice = c.SellingPrice,
                            Quantity = c.Quantity,
                            MaxQty = c.MaxQty,
                            UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                            ItemParent = new GetSimpleItemParentDto ()
                            {
                                Id = c.Id,
                                ItemClassId = c.ItemParent.ItemClassId,
                                ItemClass = c.ItemParent.ItemClass.Name,
                                InnerPrice = c.ItemParent.InnerPrice,
                                ItemGroup = c.ItemParent.ItemGroup,
                                ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                                {
                                    ItemId = c.ItemId,
                                    ItemClassId = c.Item.ItemClassId,
                                    ItemName = c.Item.Name,
                                    ItemGroup = c.Item.ItemGroup,
                                    ItemPreparationAreaId = c.ItemPreparationAreaId,
                                    CostPrice = c.Item.CostPrice,
                                    SellingPrice = c.SellingPrice,
                                }).ToList(),
                                
                                



                            }

                        }).ToList(),
                        CostPrice = item.CostPrice,
                        ToppingClass = item.ToppingClass?.Name,
                        ToppingClassId = item.ToppingClass == null ? null : item.ToppingClassId,
                        ImageUrl = item.ImageUrl,
                        SlideImage = item.SlideImage,
                        TaxId = item.TaxId,
                        Unit = (int)item.Unit,
                        UnitOfMeasure = item.UnitOfMeasurement.Name,
                        BaseUnit = item.BaseUnit,
                        Limit = item.Limit,
                        HasRecipeParents = item.HasRecipeParents,
                        IsVariablePrice = item.IsVariablePrice


                    }; 
                    
                    toAdd.Add(priceItem);
                }
            }

            var result = toAdd;


            // Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            //return result;


           return new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
           {
               Data = result,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> GetAllPackagesByPriceList(string restaurantId, string priceListId, string revCenterId, bool trackChanges)
        {

            string cacheKey = $"PriceListItems_{restaurantId}_{priceListId}_{revCenterId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetSimplifiedItemPackageDto>> cachedResult))
            {
                return cachedResult;
            }

            var priceList = await _repositoryManager.PriceList.GetPriceList(priceListId, trackChanges);
            if (priceList.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<GetSimplifiedItemPackageDto>>()
                {
                    Message = "Price List Not Found",
                    Status = ResponseStatus.NotFound

                };
            }

            var toAdd = new List<GetSimplifiedItemPackageDto> ();
            var ptg = priceList.Data.Percentage / 100;
                        

           var items = await _repositoryManager.ItemPackage.GetAllItemPackageByRevCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                var itemrev = await _repositoryManager.PackageRevenueCenter.ListItems(trackChanges)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemPackageId == item.Id);

                if(itemrev is null)
                {
                    continue;
                }
                else
                {
                    var priceItem = new GetSimplifiedItemPackageDto ()
                    {
                        Id = item.Id,
                        Name = item.Name,
                        ItemClassId = item.ItemClassId,
                        ItemClass = item.ItemClass.Name,
                        ItemGroup = item.ItemGroup,
                        SellingPrice = itemrev.Price + (itemrev.Price * ptg),
                        PlPercent = priceList.Data.Percentage,
                        IsActive = item.IsActive,
                        RevenueCenters = item.RevenueCenters.Select(c => new GetPackageRevenueCenterDto ()
                        {
                            ItemPackage = c.ItemPackage.Name,
                            ItemPackageId = c.ItemPackageId,
                            RevenueCenter = c.RevenueCenter.Name,
                            RevenueCenterId = c.RevenueCenterId,
                            SellingPrice = c.Price

                        }).ToList(),
                        Items = item.Items.Select(c => new GetPackageItemDto ()
                        {
                            Name = c.Name,
                            Id = c.Id,
                            Unit = c.Unit,
                            CostPrice = c.CostPrice,
                            SellingPrice = c.SellingPrice,
                            Quantity = c.Quantity,
                            ItemId = c.ItemId,
                            ItemClassId = c.Item.ItemClassId,
                            ItemName = c.Item.Name,
                            ItemPreparationAreaId = c.ItemPreparationAreaId,
                            ItemGroup = c.Item.ItemGroup,
                            ItemUnit = (int) c.Item.Unit,
                            Limit = c.Item.Limit,
                            BaseUnit = c.Item.BaseUnit,
                            RecipeParents = c.Item.RecipeParents.Select(c => new GetRecipeParentDto ()
                            {
                                Id = c.Id,
                                Name = c.Name,
                                Unit = c.Unit,
                                SellingPrice = c.SellingPrice,
                                Quantity = c.Quantity,
                                MaxQty = c.MaxQty,
                                UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,
                                ItemParent = new GetSimpleItemParentDto ()
                                {
                                    Id = c.Id,
                                    ItemClassId = c.ItemParent.ItemClassId,
                                    ItemClass = c.ItemParent.ItemClass.Name,
                                    InnerPrice = c.ItemParent.InnerPrice,
                                    ItemGroup = c.ItemParent.ItemGroup,
                                    ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                                    {
                                        ItemId = c.ItemId,
                                        ItemClassId = c.Item.ItemClassId,
                                        ItemName = c.Item.Name,
                                        ItemGroup = c.Item.ItemGroup,
                                        ItemPreparationAreaId = c.ItemPreparationAreaId,
                                        CostPrice = c.Item.CostPrice,
                                        SellingPrice = c.SellingPrice,
                                    }).ToList(),
                                }
                                

                            }).ToList()


                        }).ToList(),
                        ParentItems = item.ParentItems.Select(c => new GetPackageParentItemDto ()
                        {
                            Id = c.Id,
                            Name = c.Name,
                            Unit = c.Unit,
                            CostPrice = c.CostPrice,
                            SellingPrice = c.SellingPrice,
                            Quantity = c.Quantity,
                            ItemParent = new GetSimpleItemParentDto ()
                            {
                                Id = c.Id,
                                ItemClassId = c.ItemParent.ItemClassId,
                                ItemClass = c.ItemParent.ItemClass.Name,
                                InnerPrice = c.ItemParent.InnerPrice,
                                ItemGroup = c.ItemParent.ItemGroup,
                                ItemsInParent = c.ItemParent.ItemsInParent.Select(c => new GetParentItemDto()
                                {
                                    ItemId = c.ItemId,
                                    ItemClassId = c.Item.ItemClassId,
                                    ItemName = c.Item.Name,
                                    ItemGroup = c.Item.ItemGroup,
                                    CostPrice = c.Item.CostPrice,
                                    SellingPrice = c.SellingPrice,
                                }).ToList(),
                            }

                        }).ToList()



                    }; 
                    
                    toAdd.Add(priceItem);
                }
            }

            var result = toAdd;


            // Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

                 var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);


           return new ServiceResponseModel<List<GetSimplifiedItemPackageDto>>()
           {
               Data = toAdd,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemParentDto>>> GetAllParentsByPriceList(string restaurantId, string priceListId, string revCenterId, bool trackChanges)
        {
            string cacheKey = $"PriceListItems_{restaurantId}_{priceListId}_{revCenterId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetSimplifiedItemParentDto>> cachedResult))
            {
                return cachedResult;
            }

            var priceList = await _repositoryManager.PriceList.GetPriceList(priceListId, trackChanges);
            if (priceList.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<GetSimplifiedItemParentDto>> ()
                {
                    Message = "Price List Not Found",
                    Status = ResponseStatus.NotFound

                };
            }

            var toAdd = new List<GetSimplifiedItemParentDto>();
            var ptg = priceList.Data.Percentage / 100;
                        

           var items = await _repositoryManager.ItemParent.GetAllItemParentByRevCenter(restaurantId, revCenterId, trackChanges);
           foreach(var item in items.Data)
           {
                var itemrev = await _repositoryManager.ParentRevenueCenter.ListItems(trackChanges)
                .FirstOrDefaultAsync(c => c.RevenueCenterId == revCenterId && c.ItemParentId == item.Id);

                if(itemrev is null)
                {
                    continue;
                }
                else
                {
                    var priceItem = new GetSimplifiedItemParentDto ()
                    {
                        Id = item.Id,
                        Name = item.Name,
                        ItemClassId = item.ItemClassId,
                        ItemClass = item.ItemClass.Name,
                        ItemGroup = item.ItemGroup,
                        SellingPrice = itemrev.Price + (itemrev.Price * ptg),
                        PlPercent = priceList.Data.Percentage,
                        InnerPrice = item.InnerPrice,
                        ImageUrl = item.ImageUrl,
                        IsActive = item.IsActive,
                        RevenueCenters = item.RevenueCenters.Select(c => new GetParentRevenueCenterDto ()
                        {
                            ItemParentId = c.ItemParentId,
                            ItemParent = c.ItemParent.Name,
                            RevenueCenter = c.RevenueCenter.Name,
                            RevenueCenterId = c.RevenueCenterId,
                            SellingPrice = c.Price

                        }).ToList(),
                        ItemsInParent = item.ItemsInParent.Select(c => new GetParentItemDto ()
                        {
                            ItemId = c.ItemId,
                            ItemClassId = c.Item.ItemClassId,
                            ItemName = c.Item.Name,
                            ItemGroup = c.Item.ItemGroup,
                            ItemPreparationAreaId = c.ItemPreparationAreaId,
                            CostPrice = c.CostPrice,
                            SellingPrice = c.SellingPrice,
                            RecipeParents = c.Item.RecipeParents.Select(c => new GetRecipeParentDto ()
                            {
                                Id = c.Id,
                                Name = c.Name,
                                Unit = c.Unit,
                                SellingPrice = c.SellingPrice,
                                Quantity = c.Quantity,
                                MaxQty = c.MaxQty,
                                UnitOfMeasure = c.ItemParent.UnitOfMeasurement.Name,

                            }).ToList()

                        }).ToList(),
                        

                    }; 
                    
                    toAdd.Add(priceItem);
                }
           }

           var result = toAdd;

            // Store the result in cache
            // var cacheEntryOptions = new MemoryCacheEntryOptions()
            //     .SetSlidingExpiration(TimeSpan.FromDays(6)) // Cache for 1 week
            //     .SetAbsoluteExpiration(TimeSpan.FromDays(7));  // But no longer than 1 week

             var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);


           return new ServiceResponseModel<List<GetSimplifiedItemParentDto>>()
           {
               Data = toAdd,
               Message = "success",
               Status = ResponseStatus.Success
           };
        }

        public async Task<ServiceResponseModel<GetPriceListDto>> GetPriceList(string priceListId, bool trackChanges)
        {
            var result = await _repositoryManager.PriceList.GetPriceList(priceListId, trackChanges);

            return new ServiceResponseModel<GetPriceListDto>()
            {
                Data = mapper.Map<GetPriceListDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetPriceListDto>> TogglePriceList(string priceListId)
        {
            var checkForPriceList = await _repositoryManager.PriceList.GetPriceList(priceListId, true);

            if (checkForPriceList.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPriceListDto>()
                {
                    Message = "Price List not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForPriceList.Data.IsActive = !checkForPriceList.Data.IsActive;
            var updateResult = await _repositoryManager.PriceList.UpdatePriceList(checkForPriceList.Data, true);

            return new ServiceResponseModel<GetPriceListDto>()
            {
                Data = mapper.Map<GetPriceListDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPriceListDto>> UpdatePriceList(string priceListId, UpdatePriceListDto model)
        {
            var checkForPriceList = await _repositoryManager.PriceList.GetPriceList(priceListId, true);

            if (checkForPriceList.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPriceListDto>()
                {
                    Message = "Price List does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForPriceList.Data.Name = model.Name;
            checkForPriceList.Data.Currency = model.Currency;
            checkForPriceList.Data.Percentage = model.Percentage;
            checkForPriceList.Data.Selectable = model.Selectable;


            var updateResult = await _repositoryManager.PriceList.UpdatePriceList(checkForPriceList.Data, true);


            return new ServiceResponseModel<GetPriceListDto>()
            {
                Data = mapper.Map<GetPriceListDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
