using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Entities.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver.Linq;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ItemService : IItemService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IWhatsappService _whatsappService;
        private readonly IMemoryCache _memoryCache;
        //private readonly IItemStoreLocationService _itemStoreLocation;
        private readonly IMapper mapper;

        public ItemService(IRepositoryManager repositoryManager, IWhatsappService whatsappService, IMemoryCache memoryCache, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _whatsappService = whatsappService;
            _memoryCache = memoryCache;
            //_itemStoreLocation = itemStoreLocationService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> AddItem(AddItemDtoV2 itemDto, bool trackChanges)
        {
            var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(itemDto.UnitOfMeasurementId, trackChanges);
            if (unitOfMeasurement.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Unit Of Measurement Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingItem = await _repositoryManager.Item.GetItemByName(itemDto.Name, itemDto.RestaurantId, trackChanges);
            if (existingItem.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Item Name is already taken",
                    Status = ResponseStatus.Failed
                };
            }


            var itemClass = await _repositoryManager.ItemClass.GetItemClass(itemDto.ItemClassId, trackChanges);
            if (itemClass.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "ItemClass Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(itemDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var tax = await _repositoryManager.Tax.GetTax(itemDto.TaxId, trackChanges);
            // if (tax.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetItemDtoV2>()
            //     {
            //         Message = "Tax Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            // if (restaurant.Data.RestaurantSetting.StockControl == true)
            // {
            //     var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(itemDto.UnitOfMeasurementId, trackChanges)
            //                             .FirstOrDefault(c => c.UnitOfMeasurementId == itemDto.UnitOfMeasurementId);

            //     if(relationship is null)
            //     {
            //         return new ServiceResponseModel<GetItemDtoV2>()
            //         {
            //             Message = $"Please create A Relationship for your unit of measure {unitOfMeasurement.Data.Name}",
            //             Status = ResponseStatus.Failed
            //         };
            //     }

            //     var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            //     .FirstOrDefaultAsync(c => c.IsPrimary && c.RestaurantId == itemDto.RestaurantId);

            //     if (prim is null)
            //     {
            //         return new ServiceResponseModel<GetItemDtoV2>()
            //         {
            //             Message = "You do not have a primary store location",
            //             Status = ResponseStatus.Failed
            //         };

            //     }



            // }

            //var location = await _repositoryManager.StoreLocation.GetStoreLocation(itemDto.StoreLocationId, trackChanges);
            //if (location.Status == ResponseStatus.NotFound)
            //{
            //    return new ServiceResponseModel<GetItemDto>()
            //    {
            //        Message = "Store Location Does Not Exist",
            //        Status = ResponseStatus.NotFound
            //    };
            //}

            var itemToAdd = new Item()
            {
                Name = itemDto.Name.Trim(),
                ImageUrl = itemDto.ImageUrl,
                SlideImage = itemDto.SlideImage,
                IsVariablePrice = itemDto.IsVariablePrice,
                HasRecipeParents = itemDto.HasRecipeParents,
                Description = itemDto.Description,
                //RevenueCenterId = itemDto.RevenueCenterId,
                ItemClassId = itemDto.ItemClassId,
                ToppingClassId = itemDto.ToppingClassId,
                ItemType = itemDto.ItemType,
                ItemGroup = itemDto.ItemGroup,
                ToppingRequired = itemDto.ToppingRequired,
                //ItemPreparationAreaId = itemDto.ItemPreparationAreaId,
                RestaurantId = itemDto.RestaurantId,
                TaxId = itemDto.TaxId,
                CostPrice = itemDto.CostPrice,
                SellingPrice = itemDto.SellingPrice,
                UnitOfMeasurementId = itemDto.UnitOfMeasurementId,
                InventoryUOMId = itemDto.InventoryUOMId,
                Unit = itemDto.Unit,
                //MaxQty = itemDto.MaxQty,
                BaseUnit = itemDto.BaseUnit,
                Limit = itemDto.Limit,
                ShortName = itemDto.ShortName,
                PrepTime = itemDto.PrepTime,
                IsTransformable = itemDto.IsTransformable

            };

            var itemRevsToAdd = new List<ItemRevenueCenter>();

            foreach (var revs in itemDto.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revs.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemRevsToAdd.Add(new ItemRevenueCenter()
                {
                    ItemId = itemToAdd.Id,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = revs.SellingPrice,
                    CostPrice = revs.CostPrice

                });


            }

            itemToAdd.RevenueCenters = itemRevsToAdd;

            var itemLocationsToAdd = new List<ItemLocation>();

            foreach (var locs in itemDto.StoreLocations)
            {
                var location = await _repositoryManager.StoreLocation.GetStoreLocation(locs.StoreLocationId, trackChanges);
                if (location.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Store Location Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemLocationsToAdd.Add(new ItemLocation()
                {
                    ItemId = itemToAdd.Id,
                    StoreLocationId = location.Data.Id,
                    IsPrimary = locs.IsPrimary,

                });


            }

            itemToAdd.StoreLocations = itemLocationsToAdd;

            var itemVendorsToAdd = new List<ItemVendor>();

            foreach (var vendor in itemDto.Vendors)
            {
                var existingVendor = await _repositoryManager.Vendor.GetVendor(vendor.VendorId, trackChanges);

                if (existingVendor.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Vendor Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemVendorsToAdd.Add(new ItemVendor()
                {
                    ItemId = itemToAdd.Id,
                    VendorId = existingVendor.Data.Id,

                });


            }

            itemToAdd.Vendors = itemVendorsToAdd;

            var itemSourcesToAdd = new List<ItemSource>();

            foreach (var source in itemDto.Sources)
            {
                var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                if (existingSource.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Source Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemSourcesToAdd.Add(new ItemSource()
                {
                    ItemId = itemToAdd.Id,
                    SourceId = existingSource.Data.Id,

                });


            }

            itemToAdd.Sources = itemSourcesToAdd;

            var itemCompsToAdd = new List<ItemComponent>();
            //var body = new List<>

            foreach (var comp in itemDto.Components)
            {

                itemCompsToAdd.Add(new ItemComponent()
                {
                    ItemBody = new ItemComponentBody()
                    {
                        ItemId = comp.ItemId,
                        UnitOfMeasurementId = comp.UnitOfMeasurementId,
                        Unit = comp.Unit,
                        Quantity = comp.Quantity,
                        Cost = comp.Cost
                    }

                });

            }

            itemToAdd.Components = itemCompsToAdd;

            var itemPrepToAdd = new List<RevCenterArea>();


            foreach (var prep in itemDto.PreparationAreas)
            {
                var area = await _repositoryManager.ItemPreparationArea.GetItemPreparationArea(prep.ItemPreparationAreaId, trackChanges);

                itemPrepToAdd.Add(new RevCenterArea()
                {
                    ItemPreparationAreaId = prep.ItemPreparationAreaId,
                    ItemId = itemToAdd.Id,
                    PrinterIp = area.Data.PrinterIp

                });

            }

            itemToAdd.PreparationAreas = itemPrepToAdd;

            var itemParToAdd = new List<RecipeParent>();


            foreach (var item in itemDto.RecipeParents)
            {
                var existingParentItem = await _repositoryManager.ItemParent.GetItemParent(item.ItemParentId, trackChanges);

                if (existingParentItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Parent Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemParToAdd.Add(new RecipeParent()
                {
                    Name = existingParentItem.Data.Name,
                    ItemParentId = existingParentItem.Data.Id,
                    //CostPrice = existingParentItem.Data.CostPrice,
                    SellingPrice = item.SellingPrice,
                    ItemId = itemToAdd.Id,
                    Quantity = item.Quantity,
                    MaxQty = item.MaxQty,
                    Unit = 1,

                });

            }

            itemToAdd.RecipeParents = itemParToAdd;


            //itemToAdd.RecipeItems = null;

            if (itemToAdd.CostPrice < 0)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Prices cannot be less than 0",
                    Status = ResponseStatus.Failed
                };
            }


            var createResult = await _repositoryManager.Item
                .AddItem(itemToAdd, trackChanges);

            if (createResult.Status == ResponseStatus.Success)
            {
                var catalogs = new List<AddToCatalogDto>();
                if (restaurant.Data.WhatsappEnabled)
                {

                    decimal price = itemToAdd.RevenueCenters.First().Price;
                    var revs = new List<string>();
                    foreach (var rev in itemToAdd.RevenueCenters)
                    {
                        revs.Add(rev.RevenueCenterId);
                    }


                    catalogs.Add(new AddToCatalogDto()
                    {
                        RetailerId = createResult.Data.Id,
                        Name = createResult.Data.Name,
                        Price = price,
                        Currency = "NGN",
                        Description = !string.IsNullOrWhiteSpace(createResult.Data.Description) ? createResult.Data.Description : createResult.Data.Name,
                        Category = createResult.Data.ItemClass.Name,
                        ImageUrl = createResult.Data.ImageUrl,
                        SalePrice = price,
                        Availability = "in stock",
                        Subcategory = NameProcessor.ReduceNameByOneWord(createResult.Data.Name),
                        Status = "active",
                        RevenueCenterIds = revs

                    });
                }

                    if (catalogs.Count > 0)
                    {
                        var result = await _whatsappService.AddToCatalog(restaurant.Data.BusinessId, catalogs);
                    }
                

            }

            // if (createResult.Status == ResponseStatus.Success)
            // {
            //     if (restaurant.Data.RestaurantSetting.StockControl == true)
            //     {
            //         var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(itemDto.UnitOfMeasurementId, trackChanges)
            //                             .FirstOrDefault(c => c.UnitOfMeasurementId == itemDto.UnitOfMeasurementId);

            //         var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            //         .FirstOrDefaultAsync(c => c.IsPrimary && c.RestaurantId == itemDto.RestaurantId);

            //         var addStock = await _itemStoreLocation.CreateItemInLocation(itemToAdd.Id, 0, itemToAdd.UnitOfMeasurementId, relationship.Id, prim.Id, itemToAdd.RestaurantId, trackChanges );
            //     };
            // }

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                Data = mapper.Map<GetItemDtoV2>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        private async Task<ServiceResponseModel<GetItemDto>> BulkItem(List<AddItemDtoV2> model, string restaurantId, bool trackChanges)
        {
            if (model == null)
            {
                return new ServiceResponseModel<GetItemDto>()
                {
                    Message = "Failed",
                    Status = ResponseStatus.Failed

                };
            }


            var items = mapper.Map<List<Item>>(model);

            items.ForEach(c =>
            {
                c.RestaurantId = restaurantId;
            });

            var upload = await _repositoryManager.Item.AddMultipleItems(items, trackChanges);

            return new ServiceResponseModel<GetItemDto>()
            {
                Message = upload.Message,
                Status = upload.Status

            };
        }

        public async Task<ServiceResponseModel<string>> BulkUploadItem(BulkUploadItemDto model, bool trackChanges)
        {

            if (model.FormFile == null)
            {
                return new ServiceResponseModel<string>()
                {
                    Status = ResponseStatus.BadRequest,
                    Message = "File not found"
                };
            }

            var res = await _repositoryManager.Restaurant.GetRestaurant(model.RestaurantId, trackChanges);
            if (res.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<string>()
                {
                    Status = ResponseStatus.NotFound,
                    Message = "Restaurant not found"
                };
            }

            var entityProcess = ExcelUtil.ProcessFile<AddItemDtoV2>(model.FormFile);

            var result = await AddMultipleItems(entityProcess, trackChanges);

            if (result.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<string>()
                {
                    Data = $"{entityProcess.Count} Items Uploaded Successfully",
                    //Message = "Restaurant not found",
                    Status = ResponseStatus.Success,

                };
            }

            return new ServiceResponseModel<string>()
            {
                Status = ResponseStatus.Failed,
                Message = "Failed to Upload Items"
            };

        }

        // public async Task<ServiceResponseModel<string>> BulkUploadUOM (BulkUploadUOMDto model, bool trackChanges)
        // {

        //     if (model.FormFile == null)
        //     {
        //         return new ServiceResponseModel<string>()
        //         {
        //             Status = ResponseStatus.BadRequest,
        //             Message = "File not found"
        //         };
        //     }

        //     var res = await _repositoryManager.Restaurant.GetRestaurant(model.RestaurantId, trackChanges);
        //     if (res.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<string>()
        //         {
        //             Status = ResponseStatus.NotFound,
        //             Message = "Restaurant not found"
        //         };
        //     }

        //     var entityProcess = ExcelUtil.ProcessFile<AddItemDtoV2>(model.FormFile);

        //     var result = await AddMultipleItems(entityProcess, trackChanges);

        //     if (result.Status == ResponseStatus.Success)
        //     {
        //          return new ServiceResponseModel<string>()
        //         {   
        //             Data = $"{entityProcess.Count} Items Uploaded Successfully",
        //             //Message = "Restaurant not found",
        //             Status = ResponseStatus.Success,

        //         };
        //     }

        //     return new ServiceResponseModel<string>()
        //         {
        //             Status = ResponseStatus.Failed,
        //             Message = "Failed to Upload Items" 
        //         };

        // }


        public async Task<ServiceResponseModel<GetItemDtoV2>> AddItemtorev(ItemToRevsDto itemDto, bool trackChanges)
        {
            var items = await _repositoryManager.Item.GetAllItemsByRestaurant(itemDto.RestaurantId, true, trackChanges);

            var itemsToUpdate = new List<Item>();


            foreach (var item in items.Data)
            {
                var price = item.RevenueCenters.First().Price;


                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(itemDto.RevenueCenterId, true);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var centerToAdd = new ItemRevenueCenter()
                {
                    ItemId = item.Id,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = price,
                    CostPrice = item.CostPrice

                };

                await _repositoryManager.ItemRevenueCenter.AddToItem(centerToAdd, trackChanges);


                //item.RevenueCenters = centersToAdd;



                var prepArea = await _repositoryManager.ItemPreparationArea.GetItemPreparationArea(itemDto.PreparationAreaId, true);
                if (prepArea.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Prep Area Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var areasToAdd = new RevCenterArea()
                {
                    ItemId = item.Id,
                    ItemPreparationAreaId = prepArea.Data.Id,

                };

                await _repositoryManager.RevCenterArea.AddToItem(areasToAdd, trackChanges);

                //item.PreparationAreas = areasToAdd;


                var location = await _repositoryManager.StoreLocation.GetStoreLocation(itemDto.StoreLocationId, true);
                if (location.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    { 
                        Message = "Store Location Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var locsToAdd = new ItemLocation()
                {
                    ItemId = item.Id,
                    StoreLocationId = location.Data.Id,

                };

                await _repositoryManager.ItemLocation.AddItemLocation(locsToAdd, trackChanges);

                //item.StoreLocations = locsToAdd;

                item.LastModifiedDate = DateTime.UtcNow;

                itemsToUpdate.Add(item);

            }

            var update = await _repositoryManager.Item.UpdateItems(itemsToUpdate, trackChanges);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                //Data = mapper.Map<GetItemDtoV2>(createResult.Data),
                Message = update.Message,
                Status = update.Status
            };


        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> FixItems(string restaurantId, bool trackChanges)
        {
            var items = await _repositoryManager.Item.GetAllItemsByRestaurant(restaurantId, true, trackChanges);

            var itemsToUpdate = new List<Item>();


            foreach (var item in items.Data)
            {
                var price = item.RevenueCenters.First().Price;

                var revs = await _repositoryManager.RevenueCenter.GetAllRevenueCentersByRestaurant(restaurantId, true, trackChanges);

                foreach (var rev in revs.Data)
                {

                    var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(rev.Id, true);
                    if (revenueCenter.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {
                            Message = "RevenueCenter Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    //main rev center prep area 
                    var prepArea = await _repositoryManager.ItemPreparationArea.GetByRevCenter(rev.Id, true);
                    if (prepArea.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {
                            Message = "Prep Area Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    if (item.PreparationAreas.Any(c => c.ItemPreparationAreaId == prepArea.Data.Id && c.ItemPreparationArea.RevenueCenterId == rev.Id))
                    {
                        continue;
                    }
                    else
                    {
                        var areasToAdd = new RevCenterArea()
                        {
                            ItemId = item.Id,
                            ItemPreparationAreaId = prepArea.Data.Id,

                        };

                        var area = await _repositoryManager.RevCenterArea.GetRevCenterArea(item.PreparationAreas.FirstOrDefault(c => c.ItemPreparationArea.RevenueCenterId == rev.Id).Id, true);

                        await _repositoryManager.RevCenterArea.RemoveRevCenterArea(area.Data);
                        await _repositoryManager.RevCenterArea.AddToItem(areasToAdd, trackChanges);
                    }

                    //main rev center store location
                    var loc = await _repositoryManager.StoreLocation.ListStoreLocation(true)
                                    .FirstOrDefaultAsync(c => c.RevenueCenterId == rev.Id);

                    if (item.StoreLocations.Any(c => c.StoreLocationId == loc.Id && c.StoreLocation.RevenueCenterId == rev.Id))
                    {
                        continue;
                    }
                    else
                    {

                        var locsToAdd = new ItemLocation()
                        {
                            ItemId = item.Id,
                            StoreLocationId = loc.Id,

                        };

                        var store = await _repositoryManager.ItemLocation.GetItemLocation(item.StoreLocations.FirstOrDefault(c => c.StoreLocation.RevenueCenterId == rev.Id).Id, true);
                        await _repositoryManager.ItemLocation.RemoveItemLocation(store.Data);

                        await _repositoryManager.ItemLocation.AddItemLocation(locsToAdd, trackChanges);

                    }

                    //itemsToUpdate.Add(item);
                }

            }

            var update = await _repositoryManager.Item.UpdateItems(itemsToUpdate, trackChanges);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                //Data = mapper.Map<GetItemDtoV2>(createResult.Data),
                Message = update.Message,
                Status = update.Status
            };


        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> AddCallCenter(string restaurantId, string sourceId, bool trackChanges)
        {
            var items = await _repositoryManager.Item.GetAllItemsByRestaurant(restaurantId, true, trackChanges);
            var par = await _repositoryManager.ItemParent.GetAllItemParentByRestaurant(restaurantId, true, trackChanges);
            var pack = await _repositoryManager.ItemPackage.GetAllItemPackageByRestaurant(restaurantId, true, trackChanges);

            //var itemsToUpdate = new List<Item>();
            var parSource = new List<ItemParentSource>();
            var packSource = new List<ItemPackageSource>();
            var itemSource = new List<ItemSource>();


            // foreach (var item in items.Data)
            // {
            //     itemSource.Add(new ItemSource 
            //     {
            //         ItemId = item.Id,
            //         SourceId = sourceId

            //     });


            //    //itemsToUpdate.Add(item);


            // }

            // foreach (var item in par.Data)
            // {
            //     parSource.Add(new ItemParentSource 
            //     {
            //         ItemParentId = item.Id,
            //         SourceId = sourceId

            //     });



            // }

            foreach (var item in pack.Data)
            {
                packSource.Add(new ItemPackageSource
                {
                    ItemPackageId = item.Id,
                    SourceId = sourceId

                });

            }



            //var update = await _repositoryManager.Item.UpdateItems(itemsToUpdate, trackChanges);
            // var updateItem = await _repositoryManager.ItemSource.AddMulti(itemSource, trackChanges);
            // var updateParent = await _repositoryManager.ItemParentSource.AddMulti(parSource, trackChanges);
            var updatePackage = await _repositoryManager.ItemPackageSource.AddMulti(packSource, trackChanges);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                //Data = mapper.Map<GetItemDtoV2>(createResult.Data),
                Message = updatePackage.Message,
                Status = updatePackage.Status
            };


        }


        public async Task<ServiceResponseModel<GetItemDtoV2>> AddtoStock(string restaurantId, string revCenterId, bool trackChanges)
        {
            var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revCenterId);
            if (prim is null)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "RevenueCenter Does not have a primary Store Location",
                    Status = ResponseStatus.Failed
                };
            }

            //string ajose = "ea3ac20f-3f1d-4531-8ae9-71630e658123";

            //var newItems = await _repositoryManager.Item.GetAllItemsByRevenueCenter(restaurantId,revCenterId, true, trackChanges);


            var items = _repositoryManager.ItemStoreLocation
            .ListItemStock(restaurantId, prim.Id, null, false)
            .Where(c => c.IsActive == true && c.Item.IsActive == true)
            .Include(c => c.Item)
            .ThenInclude(c => c.InventoryUOM)
            .Include(c => c.UnitOfMeasurement)
            .Include(c => c.Item)
            .ThenInclude(c => c.UnitOfMeasurement)
            .ToList();

            foreach (var itemm in items)
            {

                var prim2 = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
                                    .FirstOrDefaultAsync(c => c.ItemId == itemm.Item.Id && c.StoreLocation.RevenueCenterId == revCenterId);
                if (prim2 is null)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {

                        Message = $"{itemm.Item.Name} Revenue Center Does Not Have a Primary Store Location",
                        Status = ResponseStatus.Failed

                    };
                }

                if (itemm.Item.InventoryUOMId == null)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = $"{itemm.Item.Name} Does Not Have Inventory UOM ",
                        Status = ResponseStatus.Failed
                    };
                }


                // if (itemm.UnitOfMeasurementId == itemm.Item.InventoryUOMId)
                // {
                //     var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(itemm.Item.InventoryUOMId, itemm.UnitOfMeasurementId, true)
                //             .FirstOrDefault(c => c.UnitOfMeasurementId == itemm.Item.InventoryUOMId && c.UnitTwoId == itemm.UnitOfMeasurementId);
                //     if (relationship is null)
                //     {
                //         return new ServiceResponseModel<GetItemDtoV2>()
                //         {
                //             Message = $"You have not created a relationship for your unit of measure on item {itemm.Item.Name} ",
                //             Status = ResponseStatus.Failed
                //         };

                //     };
                // }
                // else
                // {
                //     var relationship2 = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(itemm.Item.InventoryUOMId, itemm.UnitOfMeasurementId, true)
                //         .FirstOrDefault(c => c.UnitOfMeasurementId == itemm.Item.InventoryUOMId && c.UnitTwoId == itemm.UnitOfMeasurementId);
                //     if (relationship2 is null)
                //     {
                //         return new ServiceResponseModel<GetItemDtoV2>()
                //         {
                //             Message = $"You have not created a relationship for your unit of measure on item {itemm.Item.Name} ",
                //             Status = ResponseStatus.Failed
                //         };

                //     };
                // }
            }


            ////var items = await _repositoryManager.ItemStoreLocation.(restaurantId, revCenterId, true, trackChanges);

            var itemsToAdd = new List<ItemStoreLocation>();


            foreach (var item in items)
            {
                if (item.Item.ItemGroup != ItemGroup.Recipe.ToString())
                {


                    var MeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.Item.InventoryUOMId, item.UnitOfMeasurementId, trackChanges)
                                    .FirstOrDefault(c => c.UnitOfMeasurementId == item.Item.InventoryUOMId && c.UnitTwoId == item.Item.UnitOfMeasurementId);
                    if (MeasurementRelationship is null)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {

                            Message = $"You have not created a relationship for your unit of measure for {item.Item.InventoryUOM.Name} on {item.Item.Name}  ",
                            Status = ResponseStatus.Failed

                        };
                    }

                    var prim2 = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
                    .FirstOrDefaultAsync(c => c.ItemId == item.ItemId && c.StoreLocation.RevenueCenterId == revCenterId);
                    if (prim2 is null)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {

                            Message = $"{item.Item.Name} Revenue Center Does Not Have a Primary Store Location",
                            Status = ResponseStatus.Failed

                        };
                    }


                    var itemStock = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
                    .FirstOrDefaultAsync(c => c.ItemId == item.ItemId && c.StoreLocationId == prim2.StoreLocationId);

                    if (itemStock is null)
                    {

                        var itemStoreLocationToAdd = new ItemStoreLocation()
                        {
                            AvailableQuantity = 1,
                            StoreLocationId = prim2.StoreLocationId,
                            ItemId = item.ItemId,
                            UnitOfMeasurementId = item.UnitOfMeasurementId,
                            RestaurantId = item.RestaurantId,
                            UnitOfMeasurementRelationshipId = item.UnitOfMeasurementRelationshipId
                        };

                        // var createResult = await _repositoryManager.ItemStoreLocation
                        // .AddItemStoreLocation(itemStoreLocationToAdd, trackChanges); 

                        itemsToAdd.Add(itemStoreLocationToAdd);

                    }
                    else
                    {
                        continue;
                    }




                }


            }


            var addStock = await _repositoryManager.ItemStoreLocation.AddItemStoreLocations(itemsToAdd, trackChanges);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                //Data = mapper.Map<GetItemDtoV2>(createResult.Data),
                Message = addStock.Message,
                Status = addStock.Status
            };


        }

        public async Task<Item> GetItemIncStockById(string revenueCenterId, string itemId, double quantity, bool trackChanges)
        {
            var item = await _repositoryManager.Item.ListItems(trackChanges)
                             .AsNoTracking()
                             .Include(c => c.Components)
                             .ThenInclude(c => c.ItemBody.Item)
                             .Include(c => c.Components)
                             .ThenInclude(c => c.ItemBody.UnitOfMeasurement)
                             .Include(c => c.InventoryUOM)
                                .Include(c => c.Components)
                                .ThenInclude(c => c.ItemBody.Item.InventoryUOM)
                             .FirstOrDefaultAsync(c => c.Id == itemId);

            var res = await _repositoryManager.Restaurant.GetRestaurant(item.RestaurantId, trackChanges);

            if (item.ItemGroup != ItemGroup.Recipe.ToString())
            {
                var MeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.InventoryUOMId, item.UnitOfMeasurementId, trackChanges)
                                    .FirstOrDefault(c => c.UnitOfMeasurementId == item.InventoryUOMId && c.UnitTwoId == item.UnitOfMeasurementId);
                if (MeasurementRelationship is null)
                {
                    return null;
                }

                // var prim = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
                //     .FirstOrDefaultAsync(c => c.ItemId == itemId && c.StoreLocation.RevenueCenterId == revenueCenterId);
                var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
                .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

                var itemStock = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
                .FirstOrDefaultAsync(c => c.ItemId == itemId && c.StoreLocationId == prim.Id);

                if (itemStock is null)
                {
                    var itemStoreLocationToAdd = new ItemStoreLocation()
                    {
                        AvailableQuantity = quantity * MeasurementRelationship.Ratio,
                        StoreLocationId = prim.Id,
                        ItemId = itemId,
                        UnitOfMeasurementId = item.InventoryUOMId,
                        RestaurantId = item.RestaurantId,
                        UnitOfMeasurementRelationshipId = MeasurementRelationship.Id
                    };

                    var createResult = await _repositoryManager.ItemStoreLocation
                    .AddItemStoreLocation(itemStoreLocationToAdd, trackChanges);

                    if (createResult.Status != ResponseStatus.Success)
                    {
                        return null;
                    }

                    

                    item.ItemStock = new ItemStock(itemStoreLocationToAdd.RestaurantId, itemStoreLocationToAdd.ItemId, itemStoreLocationToAdd.AvailableQuantity, itemStoreLocationToAdd.UnitOfMeasurementId, itemStoreLocationToAdd.ThresholdQuantity);
                }

                else if (itemStock is not null)
                {
                    // if(item.UnitOfMeasurementId != itemStock.UnitOfMeasurementId)
                    // {
                    //     var unitOfMeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.UnitOfMeasurementId, trackChanges)
                    //     .FirstOrDefault(c => c.UnitOfMeasurementId == item.UnitOfMeasurementId);;
                    //     if (unitOfMeasurementRelationship is null)
                    //     {
                    //         return null;
                    //     }

                    //     itemStock.AvailableQuantity *= unitOfMeasurementRelationship.Ratio; 

                    // }

                    item.ItemStock = new ItemStock(itemStock.RestaurantId, itemStock.ItemId, itemStock.AvailableQuantity, itemStock.UnitOfMeasurementId, itemStock.ThresholdQuantity);
                }

            }



            if (item.Components.Count > 0)
            {
                foreach (var _comp in item.Components)
                {
                    // var compPrim = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
                    //                 .FirstOrDefaultAsync(c => c.ItemId == _comp.ItemBody.ItemId && c.StoreLocation.RevenueCenterId == revenueCenterId);

                    var compPrim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
                                .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

                    if (compPrim is null)
                    {
                        return null;
                    }

                    var uom = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(_comp.ItemBody.Item.InventoryUOMId, _comp.ItemBody.Item.UnitOfMeasurementId, trackChanges)
                            .FirstOrDefault(c => c.UnitOfMeasurementId == _comp.ItemBody.Item.InventoryUOMId && c.UnitTwoId == _comp.ItemBody.Item.UnitOfMeasurementId);
                    if (uom is null)
                    {
                        return null;
                    }


                    var _compItemStock = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
                    .FirstOrDefaultAsync(c => c.ItemId == _comp.ItemBody.ItemId && c.StoreLocationId == compPrim.Id);
                    if (_compItemStock is null && res.Data.RestaurantSetting.StockOversell == true)
                    {
                        var itemStoreLocationToAdd = new ItemStoreLocation()
                        {
                            AvailableQuantity = 0,
                            StoreLocationId = compPrim.Id,
                            ItemId = _comp.ItemBody.ItemId,
                            UnitOfMeasurementId = _comp.ItemBody.Item.InventoryUOMId,
                            RestaurantId = item.RestaurantId,
                            UnitOfMeasurementRelationshipId = uom.Id
                        };

                        var createResult = await _repositoryManager.ItemStoreLocation
                        .AddItemStoreLocation(itemStoreLocationToAdd, trackChanges);

                        if (createResult.Status != ResponseStatus.Success)
                        {
                            return null;
                        }

                        _compItemStock = createResult.Data;
                    }
                    else if (_compItemStock is null && res.Data.RestaurantSetting.StockOversell == false)
                    {
                        return null;
                    }


                    // if(_comp.ItemBody.UnitOfMeasurementId != _compItemStock.UnitOfMeasurementId)
                    // {
                    //     var unitOfMeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(_comp.ItemBody.UnitOfMeasurementId, trackChanges)
                    //     .FirstOrDefault(c => c.UnitOfMeasurementId == _comp.ItemBody.UnitOfMeasurementId);
                    //     if (unitOfMeasurementRelationship is null)
                    //     {
                    //         return null;
                    //     }

                    //     _comp.ItemBody.Quantity *= unitOfMeasurementRelationship.Ratio;
                    // }

                    _comp.ItemBody.Item.ItemStock = new ItemStock(_compItemStock.RestaurantId, _compItemStock.ItemId, _compItemStock.AvailableQuantity, _compItemStock.UnitOfMeasurementId, _compItemStock.ThresholdQuantity);
                }
                return item;
            }
            else
            {
                return item;
            }


        }

        // public async Task<Item> GetItemRecipeIncStockById(string revenueCenterId, string itemRecipeId, double quantity, bool trackChanges)
        // {

        //     var item = await _repositoryManager.ItemRecipe.ListItemRecipes(trackChanges)
        //                      .AsNoTracking()
        //                      .Include(c => c.Components)
        //                      .ThenInclude(c => c.ItemBody.ItemId)
        //                      .FirstOrDefaultAsync(c => c.Id == itemRecipeId);

        //     foreach (var res in item.Components)
        //     {
        //         var MeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.UnitOfMeasurementId, trackChanges)
        //             .FirstOrDefault(c => c.UnitOfMeasurementId == item.UnitOfMeasurementId);
        //         if (MeasurementRelationship is null)
        //         {
        //             return null;
        //         }

        //         var prim = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
        //             .FirstOrDefaultAsync(c => c.ItemId == res.ItemBody.ItemId && c.StoreLocation.RevenueCenterId == revenueCenterId);

        //         var itemStock = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
        //         .FirstOrDefaultAsync(c => c.ItemId == res.ItemBody.ItemId && c.StoreLocationId == prim.StoreLocationId);

        //         if (itemStock is null)
        //         {
        //             var itemStoreLocationToAdd = new ItemStoreLocation()
        //             {
        //                 AvailableQuantity = quantity * MeasurementRelationship.Ratio,
        //                 StoreLocationId = prim.StoreLocationId,
        //                 ItemId = res.ItemBody.ItemId,
        //                 UnitOfMeasurementId = item.UnitOfMeasurementId,
        //                 RestaurantId = item.RestaurantId,
        //                 UnitOfMeasurementRelationshipId = MeasurementRelationship.Id
        //             };

        //             var createResult = await _repositoryManager.ItemStoreLocation
        //             .AddItemStoreLocation(itemStoreLocationToAdd, trackChanges);

        //             if (createResult.Status != ResponseStatus.Success)
        //             {
        //                 return null;
        //             }

        //             if (res.ItemBody.Item.UnitOfMeasurementId != itemStoreLocationToAdd.UnitOfMeasurementId)
        //             {
        //                 var unitOfMeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(res.ItemBody.Item.UnitOfMeasurementId, trackChanges)
        //                 .FirstOrDefault(c => c.UnitOfMeasurementId == res.ItemBody.Item.UnitOfMeasurementId); ;
        //                 if (unitOfMeasurementRelationship is null)
        //                 {
        //                     return null;
        //                 }

        //                 itemStoreLocationToAdd.AvailableQuantity *= unitOfMeasurementRelationship.Ratio;

        //             }

        //             res.ItemBody.Item.ItemStock = new ItemStock(itemStoreLocationToAdd.RestaurantId, itemStoreLocationToAdd.ItemId, itemStoreLocationToAdd.AvailableQuantity, itemStoreLocationToAdd.UnitOfMeasurementId, itemStoreLocationToAdd.ThresholdQuantity);
        //         }

        //         else if (itemStock is not null)
        //         {
        //             if (res.ItemBody.Item.UnitOfMeasurementId != itemStock.UnitOfMeasurementId)
        //             {
        //                 var unitOfMeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(res.ItemBody.Item.UnitOfMeasurementId, trackChanges)
        //                 .FirstOrDefault(c => c.UnitOfMeasurementId == res.ItemBody.Item.UnitOfMeasurementId); ;
        //                 if (unitOfMeasurementRelationship is null)
        //                 {
        //                     return null;
        //                 }

        //                 itemStock.AvailableQuantity *= unitOfMeasurementRelationship.Ratio;

        //             }

        //             res.ItemBody.Item.ItemStock = new ItemStock(itemStock.RestaurantId, itemStock.ItemId, itemStock.AvailableQuantity, itemStock.UnitOfMeasurementId, itemStock.ThresholdQuantity);
        //         }

        //         if (item.Components.Count > 0)
        //         {
        //             foreach (var _comp in item.Components)
        //             {
        //                 var _compItemStock = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
        //                 .FirstOrDefaultAsync(c => c.ItemId == _comp.ItemBody.ItemId && c.StoreLocationId == prim.StoreLocationId);
        //                 if (_comp.ItemBody.UnitOfMeasurementId != _compItemStock.UnitOfMeasurementId)
        //                 {
        //                     var unitOfMeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(_comp.ItemBody.UnitOfMeasurementId, trackChanges)
        //                     .FirstOrDefault(c => c.UnitOfMeasurementId == _comp.ItemBody.UnitOfMeasurementId);
        //                     if (unitOfMeasurementRelationship is null)
        //                     {
        //                         return null;
        //                     }

        //                     _comp.ItemBody.Quantity *= unitOfMeasurementRelationship.Ratio;
        //                 }

        //                 _comp.ItemBody.Item.ItemStock = new ItemStock(_compItemStock.RestaurantId, _compItemStock.ItemId, _compItemStock.AvailableQuantity, _compItemStock.UnitOfMeasurementId, _compItemStock.ThresholdQuantity);
        //             }
        //             return res.ItemBody.Item;
        //         }
        //         else
        //         {
        //             return res.ItemBody.Item;
        //         }

        //     }



        // }

        public async Task<ServiceResponseModel<List<GetTotalItemDtoV2>>> GetAllItems()
        {
            var items = await _repositoryManager.Item
                .GetAllItems(false);

            return new ServiceResponseModel<List<GetTotalItemDtoV2>>()
            {
                Data = mapper.Map<List<GetTotalItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }
        public async Task<ServiceResponseModel<List<GetItemOrderDto>>> GetAllItemOrdersPerDay(string restaurantId, bool trackChanges)
        {
            var orders = await _repositoryManager.ItemOrder
                .GetAllItemOrdersPerDay(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetItemOrderDto>>()
            {
                Data = mapper.Map<List<GetItemOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> AddMultipleItems(List<AddItemDtoV2> itemDto, bool trackChanges)
        {
            var itemsToAdd = new List<Item>();

            foreach (var item in itemDto)
            {
                //var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, trackChanges);
                //if (revenueCenter.Status == ResponseStatus.NotFound)
                //{
                //    return new ServiceResponseModel<GetItemDto>()
                //    {
                //        Message = "RevenueCenter Does Not Exist",
                //        Status = ResponseStatus.NotFound
                //    };
                //}

                var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, trackChanges);
                if (unitOfMeasurement.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Unit Of Measurement Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var existingItem = await _repositoryManager.Item.GetItemByName(item.Name, item.RestaurantId, trackChanges);
                if (existingItem.Status == ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Item Name is already taken",
                        Status = ResponseStatus.Failed
                    };
                }

                var itemClass = await _repositoryManager.ItemClass.GetItemClass(item.ItemClassId, trackChanges);
                if (itemClass.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "ItemClass Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var restaurant = await _repositoryManager.Restaurant.GetRestaurant(item.RestaurantId, trackChanges);
                if (restaurant.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Restaurant Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var tax = await _repositoryManager.Tax.GetTax(item.TaxId, trackChanges);
                if (tax.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Tax Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                //var location = await _repositoryManager.StoreLocation.GetStoreLocation(item.StoreLocationId, trackChanges);
                //if (location.Status == ResponseStatus.NotFound)
                //{
                //    return new ServiceResponseModel<GetItemDto>()
                //    {
                //        Message = "Store Location Does Not Exist",
                //        Status = ResponseStatus.NotFound
                //    };
                //}



                var itemToAdd = new Item()
                {
                    Name = item.Name.Trim(),
                    ImageUrl = item.ImageUrl,
                    SlideImage = item.SlideImage,
                    IsVariablePrice = item.IsVariablePrice,
                    HasRecipeParents = item.HasRecipeParents,
                    //RevenueCenterId = item.RevenueCenterId,
                    ItemClassId = item.ItemClassId,
                    ItemType = item.ItemType,
                    ItemGroup = item.ItemGroup,
                    //ItemPreparationAreaId = item.ItemPreparationAreaId,
                    RestaurantId = item.RestaurantId,
                    TaxId = item.TaxId,
                    CostPrice = item.CostPrice,
                    SellingPrice = item.SellingPrice,
                    UnitOfMeasurementId = item.UnitOfMeasurementId,
                    Unit = item.Unit,
                    Limit = item.Limit,
                    BaseUnit = item.BaseUnit
                    //StoreLocationId = item.StoreLocationId

                };

                var itemRevsToAdd = new List<ItemRevenueCenter>();

                foreach (var revs in item.RevenueCenters)
                {
                    var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revs.RevenueCenterId, trackChanges);
                    if (revenueCenter.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {
                            Message = "RevenueCenter Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemRevsToAdd.Add(new ItemRevenueCenter()
                    {
                        ItemId = itemToAdd.Id,
                        RevenueCenterId = revenueCenter.Data.Id,

                    });


                }

                itemToAdd.RevenueCenters = itemRevsToAdd;

                var itemLocationsToAdd = new List<ItemLocation>();

                foreach (var locs in item.StoreLocations)
                {
                    var location = await _repositoryManager.StoreLocation.GetStoreLocation(locs.StoreLocationId, trackChanges);
                    if (location.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {
                            Message = "Store Location Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemLocationsToAdd.Add(new ItemLocation()
                    {
                        ItemId = itemToAdd.Id,
                        StoreLocationId = location.Data.Id,
                        IsPrimary = locs.IsPrimary,

                    });


                }

                itemToAdd.StoreLocations = itemLocationsToAdd;

                var itemPrepToAdd = new List<RevCenterArea>();


                foreach (var prep in item.PreparationAreas)
                {

                    itemPrepToAdd.Add(new RevCenterArea()
                    {
                        ItemPreparationAreaId = prep.ItemPreparationAreaId,
                        ItemId = itemToAdd.Id

                    });

                }

                itemToAdd.PreparationAreas = itemPrepToAdd;


                var itemVendorsToAdd = new List<ItemVendor>();

                foreach (var vendor in item.Vendors)
                {
                    var existingVendor = await _repositoryManager.Vendor.GetVendor(vendor.VendorId, trackChanges);

                    if (existingVendor.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {
                            Message = "Vendor Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemVendorsToAdd.Add(new ItemVendor()
                    {
                        ItemId = itemToAdd.Id,
                        VendorId = existingVendor.Data.Id,

                    });


                }

                itemToAdd.Vendors = itemVendorsToAdd;

                var itemSourcesToAdd = new List<ItemSource>();

                foreach (var source in item.Sources)
                {
                    var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                    if (existingSource.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {
                            Message = "Source Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemSourcesToAdd.Add(new ItemSource()
                    {
                        ItemId = itemToAdd.Id,
                        SourceId = existingSource.Data.Id,

                    });


                }

                itemToAdd.Sources = itemSourcesToAdd;

                var itemCompsToAdd = new List<ItemComponent>();
                //var body = new List<>

                foreach (var comp in item.Components)
                {

                    itemCompsToAdd.Add(new ItemComponent()
                    {
                        ItemBody = new ItemComponentBody()
                        {
                            ItemId = itemToAdd.Id,
                            UnitOfMeasurementId = comp.UnitOfMeasurementId,
                            Unit = comp.Unit,
                            Quantity = comp.Quantity,
                            Cost = comp.Cost
                        }

                    });

                }
                //itemToAdd.RecipeItems = null;

                if (itemToAdd.CostPrice < 0)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Prices cannot be less than 0",
                        Status = ResponseStatus.Failed
                    };
                }

                itemsToAdd.Add(itemToAdd);

            }

            var createResult = await _repositoryManager.Item
                .AddMultipleItems(itemsToAdd, trackChanges);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                //Data = mapper.Map<GetItemDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemOrderDto>>> GetAllItemOrdersByOrder(string orderId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemOrder
                .GetAllItemOrdersByOrder(orderId, trackChanges);

            return new ServiceResponseModel<List<GetItemOrderDto>>()
            {
                Data = mapper.Map<List<GetItemOrderDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> GetAllItemByRestaurant(string restaurantId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;


            var items = await _repositoryManager.Item
                .GetAllItemsByRestaurant(restaurantId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemDtoV2>>()
            {
                Data = mapper.Map<List<GetOfficeItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> WhatsappOfficeItems(string restaurantId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var items = await _repositoryManager.Item
                .WhatsappItems(restaurantId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemDtoV2>>()
            {
                Data = mapper.Map<List<GetOfficeItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> AddToCatalog(string restaurantId, bool trackChanges)
        {
            // var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            // setting = res.Data.RestaurantSetting;

            var itemclasses = await _repositoryManager.ItemClass.GetAllClassByRestaurant(restaurantId, trackChanges);

            foreach (var itemclass in itemclasses.Data)
            {

                var items = await _repositoryManager.Item
                    .WhatsappItemsByClass(restaurantId, itemclass.Id, trackChanges);

                if (res.Data.WhatsappEnabled)
                {
                    var catalogs = new List<AddToCatalogDto>();

                    foreach (var item in items.Data)
                    {
                        
                            
                            decimal price = item.RevenueCenters.First().Price;
                            var revs = new List<string>();
                            foreach (var rev in item.RevenueCenters)
                            {
                                revs.Add(rev.RevenueCenterId);
                            }

                            catalogs.Add(new AddToCatalogDto()
                            {
                                RetailerId = item.Id,
                                Name = item.Name,
                                Price = price,
                                Currency = "NGN",
                                Description = item.Description,
                                Category = item.ItemClass.Name,
                                ImageUrl = item.ImageUrl,
                                SalePrice = price,
                                Availability = "in stock",
                                Subcategory = NameProcessor.ReduceNameByOneWord(item.Name),
                                Status = "active",
                                RevenueCenterIds = revs

                            });

                            var result = await _whatsappService.AddToCatalog(res.Data.BusinessId, catalogs);

                            catalogs.Clear();
                        
                        //var result = await _whatsappService.EditCatalogItem(res.Data.BusinessId, item.Id, catalogItem);
                    }

                    if (catalogs.Count > 0)
                    {
                        var result = await _whatsappService.AddToCatalog(res.Data.BusinessId, catalogs);
                    }
                }
            }

            return new ServiceResponseModel<List<GetOfficeItemDtoV2>>()
            {
                //Data = mapper.Map<List<GetOfficeItemDtoV2>>(itemclasses.Data),
                Message = "Uploaded Successfully",
                Status = itemclasses.Status
            };

        }

        public async Task<ServiceResponseModel<List<SearchByName>>> GetByName(string restaurantId, string name, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var getItems = _repositoryManager.Item.ListItems(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.IsActive == true || c.IsActive == setting.ShowInActive)
            .Include(c => c.UnitOfMeasurement)
            .Include(c => c.ItemClass)
            .Include(c => c.InventoryUOM);

            var items = ItemSearch.SearchByName(getItems, name);


            // var items = await _repositoryManager.Item
            //     .GetAllItemsByRestaurant(restaurantId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<SearchByName>>()
            {
                Data = mapper.Map<List<SearchByName>>(items.ToList()),
                Message = "Success",
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<List<GetStockItemsDto>>> GetStockItemsByRestaurant(string restaurantId, string locationId, bool trackChanges)
        {
            var location = await _repositoryManager.StoreLocation.GetStoreLocation(locationId, trackChanges);
            var revId = location.Data?.RevenueCenterId;

            var items = await _repositoryManager.Item
                .GetStockItemsByRestaurant(restaurantId, revId, trackChanges);

            return new ServiceResponseModel<List<GetStockItemsDto>>()
            {
                Data = mapper.Map<List<GetStockItemsDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStockItemsDto>>> TransformableItems(string restaurantId, bool trackChanges)
        {

            var items = await _repositoryManager.Item
                .TransformableItems(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetStockItemsDto>>()
            {
                Data = mapper.Map<List<GetStockItemsDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }
        public async Task<ServiceResponseModel<List<GetMenuItemDto>>> GetAllMenuItemByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var items = await _repositoryManager.Item
                .GetAllItemsByRevenueCenter(restaurantId, revenueCenterId, setting.ShowInActive, trackChanges);


            return new ServiceResponseModel<List<GetMenuItemDto>>()
            {
                Data = mapper.Map<List<GetMenuItemDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> GetSingItemByRev(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var items = await _repositoryManager.Item
                .GetSingItemsByRev(restaurantId, revenueCenterId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemDtoV2>>()
            {
                Data = mapper.Map<List<GetOfficeItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> GetSingItemByRes(string restaurantId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var items = await _repositoryManager.Item
                .GetSingItemsByRes(restaurantId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemDtoV2>>()
            {
                Data = mapper.Map<List<GetOfficeItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetMultipleItemDtoV2>>> GetRecipeItemByRes(string restaurantId, bool trackChanges)
        {

            var items = await _repositoryManager.Item
                .GetRecipeItemsByRes(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetMultipleItemDtoV2>>()
            {
                Data = mapper.Map<List<GetMultipleItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetMultipleItemDtoV2>>> GetComponentItemByRes(string restaurantId, bool trackChanges)
        {

            var items = await _repositoryManager.Item
                .GetComponentItemsByRes(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetMultipleItemDtoV2>>()
            {
                Data = mapper.Map<List<GetMultipleItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetMultipleItemDtoV2>>> FixRecipes(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, true);
            setting = res.Data.RestaurantSetting;

            // var items = await _repositoryManager.Item
            //     .GetAllItemsByRevenueCenter(restaurantId, revenueCenterId, setting.ShowInActive, trackChanges);

            // var fix = await _repositoryManager.Item.ListItems(trackChanges)
            // .Include(c => c.PreparationAreas)
            //     .ThenInclude(c => c.ItemPreparationArea)
            //     .ThenInclude(c => c.RevenueCenter)
            //     .Include(c => c.Sources)
            //     .ThenInclude(c => c.Source)
            //     .Include(c => c.RevenueCenters)
            //     .ThenInclude(c => c.RevenueCenter)
            //     .Include(c => c.Restaurant)
            //     .Include(c => c.ItemClass)
            //     .Include(c => c.Vendors)
            //     .ThenInclude(c => c.Vendor)
            //     .Include(c => c.StoreLocations)
            //     .ThenInclude(c => c.StoreLocation)
            //     .ThenInclude(c => c.RevenueCenter)
            //     .Include(c => c.Components)
            //     .ThenInclude(c => c.ItemBody)
            //     .ThenInclude(c => c.UnitOfMeasurement)
            //     .Include(c => c.Components)
            //     .ThenInclude(c => c.ItemBody.Item)
            //     .Include(c => c.RecipeParents)
            //     .ThenInclude(c => c.ItemParent)
            //     .ThenInclude(c => c.ItemsInParent)
            //     .ThenInclude(c => c.Item)
            //     .ThenInclude(c => c.PreparationAreas)
            //     .ThenInclude(c => c.ItemPreparationArea)
            //     .Include(c => c.RecipeParents)
            //     .ThenInclude(c => c.ItemParent)
            //     .ThenInclude(c => c.ParentRecipes)
            //     .ThenInclude(c => c.ItemRecipe)
            //     .ThenInclude(c => c.ItemsInRecipe)
            //     .Include(c => c.RecipeParents)
            //     .ThenInclude(c => c.ItemParent)
            //     .ThenInclude(c => c.ItemClass)
            //     .Include(c => c.UnitOfMeasurement)
            //     .Include(c => c.RecipeParents)
            //     .ThenInclude(c => c.ItemParent.UnitOfMeasurement)
            //     .Include(c => c.ToppingClass)
            //     .Where(c => c.RestaurantId == restaurantId && c.ItemGroup== "Recipe")
            //     .Where(c => c.IsActive == true)
            //     .ToListAsync();

            //     foreach (var item in fix)
            //     {
            //         foreach (var comp in item.Components)
            //         {
            //             var orgItem = await _repositoryManager.Item.GetItem(comp.ItemBody.ItemId, trackChanges);

            //             if (orgItem.Status == ResponseStatus.Success)
            //             {
            //                 comp.ItemBody.Cost = orgItem.Data.CostPrice;
            //             }
            //         }
            //     }

            var comps = await _repositoryManager.ItemComponentBody.ListItems(true)
            .Where(c => c.Item.RestaurantId == restaurantId)
            .OrderBy(c => c.DateCreated).Take(50)
            .ToListAsync();

            var toUp = new List<ItemComponentBody> ();


            foreach (var comp in comps)
                    {
                        var orgItem = await _repositoryManager.Item.GetItem(comp.ItemId, true);

                        if (orgItem.Status == ResponseStatus.Success && orgItem.Data.CostPrice != comp.Cost)
                        {
                            comp.Cost = orgItem.Data.CostPrice;
                        }

                        toUp.Add(comp);

                        var updatecomp = await _repositoryManager.ItemComponentBody.UpdateItemComponentBody(comp, true);
                    }

            var update = await _repositoryManager.ItemComponentBody.Updatecomps(toUp, true);

            return new ServiceResponseModel<List<GetMultipleItemDtoV2>>()
            {
                //Data = mapper.Map<List<GetMultipleItemDtoV2>>(items.Data),
                Message = update.Message,
                Status = update.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetMultipleItemDtoV2>>> GetAllItemByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var items = await _repositoryManager.Item
                .GetAllItemsByRevenueCenter(restaurantId, revenueCenterId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetMultipleItemDtoV2>>()
            {
                Data = mapper.Map<List<GetMultipleItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> POSGetAllItemByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            string cacheKey = $"Items_{restaurantId}_{revenueCenterId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetSimplifiedItemDtoV2>> cachedResult))
            {
                return cachedResult;
            }


            var items = await _repositoryManager.Item
                .POSGetAllItemsByRevenueCenter(restaurantId, revenueCenterId, trackChanges);

            var result = new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };

            // Store the result in cache
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            return result;
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetCallCenterItems(string restaurantId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            var items = await _repositoryManager.Item
                .GetCallCenterItems(restaurantId, revenueCenterId, sourceId, trackChanges);

            return new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemDtoV2>>> GetAllItemByItemClass(string itemClassId, string revenueCenterId, string sourceId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            setting = res.Data.Restaurant.RestaurantSetting;

            var items = await _repositoryManager.Item
                .GetAllItemsByItemClass(itemClassId, revenueCenterId, setting.ShowInActive, sourceId, trackChanges);

            return new ServiceResponseModel<List<GetItemDtoV2>>()
            {
                Data = mapper.Map<List<GetItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetAllItemByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            setting = res.Data.Restaurant.RestaurantSetting;

            var items = await _repositoryManager.Item
                .GetAllItemsByItemGroup(itemGroup, revenueCenterId, setting.ShowInActive, trackChanges);

            return new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetAllItemByClassGroup(string toppingClassId, string itemGroup, string revenueCenterId, bool trackChanges)
        {

            var items = await _repositoryManager.Item
                .GetAllItemsByClassGroup(toppingClassId, revenueCenterId, itemGroup, trackChanges);

            return new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetAllItemBySource(string sourceId, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var items = await _repositoryManager.Item
                .GetAllItemsBySource(sourceId, restaurantId, revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSlideShowDto>>> GetSlideShowItemBySource(string sourceId, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetSlideShowDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var items = await _repositoryManager.Item
                .GetAllItemsBySource(sourceId, restaurantId, revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetSlideShowDto>>()
            {
                Data = mapper.Map<List<GetSlideShowDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> CachedGetAllItemBySource(string sourceId, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            // Create a cache key
            string cacheKey = $"Items_{sourceId}_{restaurantId}_{revenueCenterId}";

            // Try to get the result from cache
            if (_memoryCache.TryGetValue(cacheKey, out ServiceResponseModel<List<GetSimplifiedItemDtoV2>> cachedResult))
            {
                return cachedResult;
            }

            // If not in cache, proceed with the original logic
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var items = await _repositoryManager.Item
                .GetAllItemsBySource(sourceId, restaurantId, revenueCenterId, trackChanges);

            var result = new ServiceResponseModel<List<GetSimplifiedItemDtoV2>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemDtoV2>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };

            // Store the result in cache
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(5)) //temp cache for 15 seconds 
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); //temp but no longer than 1 hour // But no longer than 23 hours

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            return result;
        }


        public async Task<ServiceResponseModel<List<GetItemOrderDto>>> GetAllItemOrdersByPrepArea(string prepAreaId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemOrder
                .GetAllItemOrdersByPrepArea(prepAreaId, trackChanges);

            return new ServiceResponseModel<List<GetItemOrderDto>>()
            {
                Data = mapper.Map<List<GetItemOrderDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> GetItem(string itemId, bool trackChanges)
        {
            var result = await _repositoryManager.Item.GetItem(itemId, trackChanges);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                Data = mapper.Map<GetItemDtoV2>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemDtoLite>> GetItemLite(string itemId, bool trackChanges)
        {
            var result = await _repositoryManager.Item.GetItem(itemId, trackChanges);

            return new ServiceResponseModel<GetItemDtoLite>()
            {
                Data = mapper.Map<GetItemDtoLite>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> ToggleItem(string itemId)
        {
            var checkForItem = await _repositoryManager.Item.GetItem(itemId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Item not found",
                    Status = ResponseStatus.NotFound
                };
            }

            //checkForItem.Data.ItemStatus = ItemStatus.InActive;
            checkForItem.Data.IsActive = !checkForItem.Data.IsActive;
            var updateResult = await _repositoryManager.Item.UpdateItem(checkForItem.Data, true);

            if(checkForItem.Data.Sources.Any(c => c.Source.Name.ToLower() == "whatsapp") && !checkForItem.Data.IsActive)
            {
                var items = new List<string>();

                items.Add(updateResult.Data.Id);
                
                var result = await _whatsappService.RemoveFromCatalog(updateResult.Data.Restaurant.BusinessId, items);
                
            }
            else
            if (checkForItem.Data.Sources.Any(c => c.Source.Name.ToLower() == "whatsapp") && checkForItem.Data.IsActive)
            {
                var catalogs = new List<AddToCatalogDto>();

                decimal price = updateResult.Data.RevenueCenters.First().Price;

                var revs = new List<string>();

                foreach (var rev in updateResult.Data.RevenueCenters)
                {
                    revs.Add(rev.RevenueCenterId);
                }


                var item = (new AddToCatalogDto()
                {
                    //RetailerId = updateResult.Data.Id,
                    Name = updateResult.Data.Name,
                    Price = price,
                    Currency = "NGN",
                    Description = updateResult.Data.Name,
                    Category = updateResult.Data.ItemClass.Name,
                    ImageUrl = updateResult.Data.ImageUrl,
                    SalePrice = price,
                    Availability = "in stock",
                    Subcategory = NameProcessor.ReduceNameByOneWord(updateResult.Data.Name),
                    Status = "active",
                    RevenueCenterIds = revs

                });

                catalogs.Add(item);

                var result = await _whatsappService.AddToCatalog(updateResult.Data.Restaurant.BusinessId, catalogs);


            }

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                Data = mapper.Map<GetItemDtoV2>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> RejectItem(RejectItem rejectItem)
        {
            var checkForItem = await _repositoryManager.ItemOrder.GetItemOrder(rejectItem.ItemOrderId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Order Item not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForItem.Data.ItemStatus != ItemStatus.Fulfilled)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Only Fulfilled Items can be rejected",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItem.Data.RejectReason = rejectItem.RejectReason;
            checkForItem.Data.ItemStatus = ItemStatus.Rejected;
            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForItem.Data, true);

            return new ServiceResponseModel<GetItemOrderDto>()
            {
                Data = mapper.Map<GetItemOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetKdsItemOrderDto>> FulfillItem(string itemOrderId)
        {
            var checkForItem = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetKdsItemOrderDto>()
                {
                    Message = "Order Item not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItem.Data.ItemStatus = ItemStatus.Fulfilled;
            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForItem.Data, true);

            return new ServiceResponseModel<GetKdsItemOrderDto>()
            {
                Data = mapper.Map<GetKdsItemOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> ReadyItem(string itemOrderId)
        {
            var checkForItem = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Order Item not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItem.Data.ItemStatus = ItemStatus.Ready;
            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForItem.Data, true);

            return new ServiceResponseModel<GetItemOrderDto>()
            {
                Data = mapper.Map<GetItemOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> AddSlideImages(string itemId, List<AddSlideImageDto> images)
        {
            var checkForItem = await _repositoryManager.Item.GetItem(itemId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Item does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            await _repositoryManager.SlideImage.RemoveSlideImages(checkForItem.Data.SlideImages);

            var imageAdd = new List<SlideImage>();

            foreach (var image in images)
            {


                imageAdd.Add(new SlideImage
                {
                    ImageUrl = image.ImageUrl,
                    ItemId = checkForItem.Data.Id

                });




            }

            checkForItem.Data.SlideImages = imageAdd;

            // if(imageAdd.Count == 0)
            // {
            //     return new ServiceResponseModel<GetItemDtoV2>()
            //     {
            //         //Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
            //         Message = "Success",
            //         Status = ResponseStatus.Success
            //     };
            // }

            var updateResult = await _repositoryManager.Item.UpdateItem(checkForItem.Data, true);


            return new ServiceResponseModel<GetItemDtoV2>()
            {
                Data = mapper.Map<GetItemDtoV2>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> UpdateItem(string itemId, string staffId, UpdateItemDtoV2 model)
        {
            var itemClass = await _repositoryManager.ItemClass.GetItemClass(model.ItemClassId, true);
            if (itemClass.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Item Class Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var checkForItem = await _repositoryManager.Item.GetItem(itemId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Item does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if(!string.IsNullOrWhiteSpace(model.Name) && model.Name != checkForItem.Data.Name)
            {
                var existingItem = await _repositoryManager.Item.GetItemByName(model.Name, checkForItem.Data.RestaurantId, true);
                if (existingItem.Status == ResponseStatus.Success && existingItem.Data.Id != checkForItem.Data.Id)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Item Name is already taken",
                        Status = ResponseStatus.Failed
                    };
                }
                
            }

            checkForItem.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForItem.Data.Name : model.Name;
            checkForItem.Data.ShortName = String.IsNullOrWhiteSpace(model.ShortName) ? checkForItem.Data.ShortName : model.ShortName;
            checkForItem.Data.ItemClassId = String.IsNullOrWhiteSpace(model.ItemClassId) ? checkForItem.Data.ItemClassId : model.ItemClassId;
            checkForItem.Data.ToppingClassId = String.IsNullOrWhiteSpace(model.ToppingClassId) ? checkForItem.Data.ToppingClassId : model.ToppingClassId;
            checkForItem.Data.UnitOfMeasurementId = String.IsNullOrWhiteSpace(model.UnitOfMeasurementId) ? checkForItem.Data.UnitOfMeasurementId : model.UnitOfMeasurementId;
            checkForItem.Data.CostPrice = model.CostPrice;
            checkForItem.Data.LastModifiedDate = DateTime.UtcNow;
            checkForItem.Data.TaxId = model.TaxId;
            checkForItem.Data.IsVariablePrice = model.IsVariablePrice;
            checkForItem.Data.ToppingRequired = model.ToppingRequired;
            checkForItem.Data.HasRecipeParents = model.HasRecipeParents;
            //checkForItem.Data.MaxQty = model.MaxQty;
            checkForItem.Data.BaseUnit = model.BaseUnit;
            checkForItem.Data.Limit = model.Limit;
            checkForItem.Data.ImageUrl = model.ImageUrl;
            checkForItem.Data.SlideImage = model.SlideImage; ;
            checkForItem.Data.Description = model.Description;
            checkForItem.Data.Unit = model.Unit;
            checkForItem.Data.InventoryUOMId = String.IsNullOrWhiteSpace(model.InventoryUOMId) ? checkForItem.Data.InventoryUOMId : model.InventoryUOMId;
            checkForItem.Data.PrepTime = model.PrepTime;
            checkForItem.Data.ItemType = model.ItemType;
            checkForItem.Data.IsTransformable = model.IsTransformable;

            var sourcesToDelete = await _repositoryManager.ItemSource.RemoveItemSources(checkForItem.Data.Sources);

            var sourcesToAdd = new List<ItemSource>();

            foreach (var source in model.Sources)
            {
                var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, true);

                if (existingSource.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Source Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                sourcesToAdd.Add(new ItemSource()
                {
                    ItemId = itemId,
                    SourceId = existingSource.Data.Id,

                });

            }
            checkForItem.Data.Sources = sourcesToAdd;

            var centerToDelete = await _repositoryManager.ItemRevenueCenter.RemoveItemRevenueCenters(checkForItem.Data.RevenueCenters);

            var centersToAdd = new List<ItemRevenueCenter>();

            foreach (var center in model.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(center.RevenueCenterId, true);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (centersToAdd.Any(c => c.RevenueCenterId == revenueCenter.Data.Id))
                {
                    continue;
                }
                else
                {
                    centersToAdd.Add(new ItemRevenueCenter()
                    {
                        ItemId = itemId,
                        RevenueCenterId = revenueCenter.Data.Id,
                        Price = center.SellingPrice,
                        CostPrice = center.CostPrice

                    });

                }
            }
            checkForItem.Data.RevenueCenters = centersToAdd;

            var areasToDelete = await _repositoryManager.RevCenterArea.RemoveRevCenterAreas(checkForItem.Data.PreparationAreas);

            var areasToAdd = new List<RevCenterArea>();

            foreach (var area in model.PreparationAreas)
            {
                var prepArea = await _repositoryManager.ItemPreparationArea.GetItemPreparationArea(area.ItemPreparationAreaId, true);
                if (prepArea.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Prep Area Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                areasToAdd.Add(new RevCenterArea()
                {
                    ItemId = itemId,
                    ItemPreparationAreaId = prepArea.Data.Id,

                });

            }

            checkForItem.Data.PreparationAreas = areasToAdd;

            var locsToDelete = await _repositoryManager.ItemLocation.RemoveItemLocations(checkForItem.Data.StoreLocations);

            var locsToAdd = new List<ItemLocation>();

            foreach (var loc in model.StoreLocations)
            {
                var location = await _repositoryManager.StoreLocation.GetStoreLocation(loc.StoreLocationId, true);
                if (location.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Store Location Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                locsToAdd.Add(new ItemLocation()
                {
                    ItemId = itemId,
                    StoreLocationId = location.Data.Id,

                });

            }
            checkForItem.Data.StoreLocations = locsToAdd;

            var compsToDelete = await _repositoryManager.ItemComponent.RemoveItemComponents(checkForItem.Data.Components);

            var compsToAdd = new List<ItemComponent>();

            foreach (var comp in model.Components)
            {
                compsToAdd.Add(new ItemComponent()
                {
                    ItemBody = new ItemComponentBody()
                    {
                        ItemId = comp.ItemId,
                        UnitOfMeasurementId = comp.UnitOfMeasurementId,
                        Unit = comp.Unit,
                        Quantity = comp.Quantity,
                        Cost = comp.Cost
                    }

                });

            }

            checkForItem.Data.Components = compsToAdd;

            var parsToDelete = await _repositoryManager.RecipeParent.RemoveRecipeParentItems(checkForItem.Data.RecipeParents);

            var parsToAdd = new List<RecipeParent>();

            foreach (var par in model.RecipeParents)
            {
                var existingParentItem = await _repositoryManager.ItemParent.GetItemParent(par.ItemParentId, true);

                if (existingParentItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Parent Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                parsToAdd.Add(new RecipeParent()
                {
                    Name = existingParentItem.Data.Name,
                    ItemParentId = existingParentItem.Data.Id,
                    SellingPrice = par.SellingPrice,
                    ItemId = checkForItem.Data.Id,
                    Quantity = par.Quantity,
                    MaxQty = par.MaxQty,
                    Unit = 1

                });

            }

            checkForItem.Data.RecipeParents = parsToAdd;

            var updateResult = await _repositoryManager.Item.UpdateItem(checkForItem.Data, true);

            if (updateResult.Status == ResponseStatus.Success)
            {
                if (updateResult.Data.Restaurant.WhatsappEnabled)
                {
                    decimal price = updateResult.Data.RevenueCenters.First().Price;
                    var revs = new List<string>();
                    foreach (var rev in updateResult.Data.RevenueCenters)
                    {
                        revs.Add(rev.RevenueCenterId);
                    }


                    var item = new AddToCatalogDto()
                    {
                        RetailerId = updateResult.Data.Id,
                        Name = updateResult.Data.Name,
                        Price = price,
                        Currency = "NGN",
                        Description = !string.IsNullOrWhiteSpace(updateResult.Data.Description) ? updateResult.Data.Description : updateResult.Data.Name,
                        Category = updateResult.Data.ItemClass.Name,
                        ImageUrl = updateResult.Data.ImageUrl,
                        SalePrice = price,
                        Availability = "in stock",
                        Subcategory = NameProcessor.ReduceNameByOneWord(updateResult.Data.Name),
                        Status = "active",
                        RevenueCenterIds = revs
                    };

                    var result = await _whatsappService.EditCatalogItem(updateResult.Data.Restaurant.BusinessId, updateResult.Data.Id, item);

                    if (result.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetItemDtoV2>()
                        {
                            Data = mapper.Map<GetItemDtoV2>(updateResult.Data),
                            Message = "Item Updated Successfully but " + result.Message,
                            Status = ResponseStatus.Success,
                        };
                    }
                }
            }

            #region log 

            var itemLog = new ItemLog()
            {
                RestaurantId = checkForItem.Data.RestaurantId,
                ItemId = checkForItem.Data.Id,
                Activity = "Item Updated",
                StaffId = staffId

            };

            await _repositoryManager.ItemLog.AddItemLog(itemLog, true);
            #endregion

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                Data = mapper.Map<GetItemDtoV2>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> WhatsappEnable(string itemId, UpdateItemDtoV2 model)
        {
            var itemClass = await _repositoryManager.ItemClass.GetItemClass(model.ItemClassId, true);
            if (itemClass.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "ItemClass Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var checkForItem = await _repositoryManager.Item.GetItem(itemId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Item does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItem.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForItem.Data.Name : model.Name;
            checkForItem.Data.ShortName = String.IsNullOrWhiteSpace(model.ShortName) ? checkForItem.Data.ShortName : model.ShortName;
            checkForItem.Data.ItemClassId = String.IsNullOrWhiteSpace(model.ItemClassId) ? checkForItem.Data.ItemClassId : model.ItemClassId;
            checkForItem.Data.ToppingClassId = String.IsNullOrWhiteSpace(model.ToppingClassId) ? checkForItem.Data.ToppingClassId : model.ToppingClassId;
            checkForItem.Data.UnitOfMeasurementId = String.IsNullOrWhiteSpace(model.UnitOfMeasurementId) ? checkForItem.Data.UnitOfMeasurementId : model.UnitOfMeasurementId;
            checkForItem.Data.CostPrice = model.CostPrice;
            checkForItem.Data.LastModifiedDate = DateTime.UtcNow;
            checkForItem.Data.TaxId = model.TaxId;
            checkForItem.Data.IsVariablePrice = model.IsVariablePrice;
            checkForItem.Data.HasRecipeParents = model.HasRecipeParents;
            //checkForItem.Data.MaxQty = model.MaxQty;
            checkForItem.Data.BaseUnit = model.BaseUnit;
            checkForItem.Data.Limit = model.Limit;
            checkForItem.Data.ImageUrl = model.ImageUrl;
            checkForItem.Data.SlideImage = model.SlideImage; ;
            checkForItem.Data.Description = model.Description;
            checkForItem.Data.Unit = model.Unit;
            checkForItem.Data.InventoryUOMId = String.IsNullOrWhiteSpace(model.InventoryUOMId) ? checkForItem.Data.InventoryUOMId : model.InventoryUOMId;
            checkForItem.Data.PrepTime = model.PrepTime;

            var sourcesToDelete = await _repositoryManager.ItemSource.RemoveItemSources(checkForItem.Data.Sources);

            var sourcesToAdd = new List<ItemSource>();

            foreach (var source in model.Sources)
            {
                var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, true);

                if (existingSource.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Source Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                sourcesToAdd.Add(new ItemSource()
                {
                    ItemId = itemId,
                    SourceId = existingSource.Data.Id,

                });

            }
            checkForItem.Data.Sources = sourcesToAdd;

            var centerToDelete = await _repositoryManager.ItemRevenueCenter.RemoveItemRevenueCenters(checkForItem.Data.RevenueCenters);

            var centersToAdd = new List<ItemRevenueCenter>();

            foreach (var center in model.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(center.RevenueCenterId, true);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                centersToAdd.Add(new ItemRevenueCenter()
                {
                    ItemId = itemId,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = center.SellingPrice,
                    CostPrice = center.CostPrice

                });

            }
            checkForItem.Data.RevenueCenters = centersToAdd;

            var areasToDelete = await _repositoryManager.RevCenterArea.RemoveRevCenterAreas(checkForItem.Data.PreparationAreas);

            var areasToAdd = new List<RevCenterArea>();

            foreach (var area in model.PreparationAreas)
            {
                var prepArea = await _repositoryManager.ItemPreparationArea.GetItemPreparationArea(area.ItemPreparationAreaId, true);
                if (prepArea.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Prep Area Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                areasToAdd.Add(new RevCenterArea()
                {
                    ItemId = itemId,
                    ItemPreparationAreaId = prepArea.Data.Id,

                });

            }

            checkForItem.Data.PreparationAreas = areasToAdd;

            var locsToDelete = await _repositoryManager.ItemLocation.RemoveItemLocations(checkForItem.Data.StoreLocations);

            var locsToAdd = new List<ItemLocation>();

            foreach (var loc in model.StoreLocations)
            {
                var location = await _repositoryManager.StoreLocation.GetStoreLocation(loc.StoreLocationId, true);
                if (location.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Store Location Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                locsToAdd.Add(new ItemLocation()
                {
                    ItemId = itemId,
                    StoreLocationId = location.Data.Id,

                });

            }
            checkForItem.Data.StoreLocations = locsToAdd;

            var compsToDelete = await _repositoryManager.ItemComponent.RemoveItemComponents(checkForItem.Data.Components);

            var compsToAdd = new List<ItemComponent>();

            foreach (var comp in model.Components)
            {
                compsToAdd.Add(new ItemComponent()
                {
                    ItemBody = new ItemComponentBody()
                    {
                        ItemId = comp.ItemId,
                        UnitOfMeasurementId = comp.UnitOfMeasurementId,
                        Unit = comp.Unit,
                        Quantity = comp.Quantity,
                        Cost = comp.Cost
                    }

                });

            }

            checkForItem.Data.Components = compsToAdd;

            var parsToDelete = await _repositoryManager.RecipeParent.RemoveRecipeParentItems(checkForItem.Data.RecipeParents);

            var parsToAdd = new List<RecipeParent>();

            foreach (var par in model.RecipeParents)
            {
                var existingParentItem = await _repositoryManager.ItemParent.GetItemParent(par.ItemParentId, true);

                if (existingParentItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemDtoV2>()
                    {
                        Message = "Parent Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                parsToAdd.Add(new RecipeParent()
                {
                    Name = existingParentItem.Data.Name,
                    ItemParentId = existingParentItem.Data.Id,
                    SellingPrice = par.SellingPrice,
                    ItemId = checkForItem.Data.Id,
                    Quantity = par.Quantity,
                    MaxQty = par.MaxQty,
                    Unit = 1

                });

            }

            checkForItem.Data.RecipeParents = parsToAdd;

            var updateResult = await _repositoryManager.Item.UpdateItem(checkForItem.Data, true);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                Data = mapper.Map<GetItemDtoV2>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }


        public async Task<ServiceResponseModel<GetItemDtoV2>> MigUpdateItem(string itemId, MigUpdateItemDtoV2 model)
        {

            var checkForItem = await _repositoryManager.Item.GetItem(itemId, true);

            if (checkForItem.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemDtoV2>()
                {
                    Message = "Item does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItem.Data.LastModifiedDate = DateTime.UtcNow;
            //checkForItem.Data.SlideImage = model.SlideImage;

            await _repositoryManager.SlideImage.RemoveSlideImages(checkForItem.Data.SlideImages);

            var imageAdd = new List<SlideImage>();

            foreach (var image in model.Images)
            {

                imageAdd.Add(new SlideImage
                {
                    ImageUrl = image.ImageUrl,
                    ItemId = checkForItem.Data.Id

                });


            }

            checkForItem.Data.SlideImages = imageAdd;

            var updateResult = await _repositoryManager.Item.UpdateItem(checkForItem.Data, true);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                Data = mapper.Map<GetItemDtoV2>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemDtoV2>> DeleteMulti( bool trackChanges)
        {
            var items = await _repositoryManager.Item.GetAllItemsByRestaurant("d91e02ba-50f3-4cd6-8607-8ffbbeeda2da", true, trackChanges);

            var itemsToUpdate = new List<Item>();

            foreach (var item in items.Data)
            {
                var remsource = await _repositoryManager.ItemSource.RemoveItemSources(item.Sources);
                var centerToDelete = await _repositoryManager.ItemRevenueCenter.RemoveItemRevenueCenters(item.RevenueCenters);

                var areasToDelete = await _repositoryManager.RevCenterArea.RemoveRevCenterAreas(item.PreparationAreas);

                var locsToDelete = await _repositoryManager.ItemLocation.RemoveItemLocations(item.StoreLocations);


                var compsToDelete = await _repositoryManager.ItemComponent.RemoveItemComponents(item.Components);

                var parsToDelete = await _repositoryManager.RecipeParent.RemoveRecipeParentItems(item.RecipeParents);

                itemsToUpdate.Add(item);


            }

            var update = await _repositoryManager.Item.RemoveItems(itemsToUpdate);

            return new ServiceResponseModel<GetItemDtoV2>()
            {
                //Data = mapper.Map<GetItemDtoV2>(createResult.Data),
                Message = update.Message,
                Status = update.Status
            };

               
        }
    }
    
    
}
