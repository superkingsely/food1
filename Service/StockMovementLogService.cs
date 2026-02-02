using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class StockMovementLogService : IStockMovementLogService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        private readonly IItemService _itemService;

        public StockMovementLogService(IRepositoryManager repositoryManager, IMapper mapper, IItemService itemService)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
            _itemService = itemService;

        }

        /// <summary>
        /// This converts the stock movement using its destinations stock item unit of measurement relationship
        /// </summary>
        /// <param name="stockMovement"></param>
        /// <returns></returns>
        private async Task<ServiceResponseModel<GetStockMovementLogDto>> Convert(string movementLogId, bool trackChanges)
        {
            var stockMovement = await _repositoryManager.StockMovementLog.GetStockMovementLog(movementLogId, trackChanges);
            if (stockMovement.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockMovementLogDto>()
                {
                    Message = "Stock Movement Log Does Not Exist",
                    Status = ResponseStatus.NotFound
            
                };
            
            }
            var stockItem = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
            .FirstOrDefaultAsync(c => c.StoreLocationId == stockMovement.Data.StoreLocationId && c.ItemId == stockMovement.Data.ItemId);
            
            if (stockItem is null)
            {
                return null;
            }

            if (stockItem.UnitOfMeasurementId != stockMovement.Data.UnitOfMeasurementId)
            {
                var unitOfMeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(stockItem.Item.InventoryUOMId,stockItem.Item.UnitOfMeasurementId, trackChanges)
                .FirstOrDefault(c => c.UnitOfMeasurementId == stockItem.UnitOfMeasurementId);
                   
                if (unitOfMeasurementRelationship is null)
                {
                    return null;
                }

                //stockMovement.Data.Quantity *= unitOfMeasurementRelationship.Ratio;
                stockMovement.Data.UnitOfMeasurementId = stockItem.UnitOfMeasurementId;

                var updateResult = await _repositoryManager.StockMovementLog.UpdateStockMovementLog(stockMovement.Data, true);

                return new ServiceResponseModel<GetStockMovementLogDto>()
                {
                    Data = mapper.Map<GetStockMovementLogDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
            
                };
            }

            return new ServiceResponseModel<GetStockMovementLogDto>()
                {
                    Data = mapper.Map<GetStockMovementLogDto>(stockMovement.Data),
                    //Message = "Stock Movement Log Does Not Exist",
                    Status = ResponseStatus.Success
            
                };
        }

        public async Task<ServiceResponseModel<GetStockMovementLogDto>> AddStockMovementLog(List<AddStockMovementLogDto> locationDto, bool trackChanges)
        {
            var stockMovementLogToAdd = new List<StockMovementLog>();

            foreach (var log in locationDto)
            {
                var restaurant = await _repositoryManager.Restaurant.GetRestaurant(log.RestaurantId, trackChanges);
                if (restaurant.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockMovementLogDto>()
                    {
                        Message = "Restaurant Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var item = await _repositoryManager.Item.GetItem(log.ItemId, trackChanges);
                if (item.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockMovementLogDto>()
                    {
                        Message = "Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var location = await _repositoryManager.StoreLocation.GetStoreLocation(log.StoreLocationId, trackChanges);
                if (location.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockMovementLogDto>()
                    {
                        Message = "Store Location Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }


                stockMovementLogToAdd.Add(new StockMovementLog()
                {
                    ItemId = log.ItemId,
                    RestaurantId = log.RestaurantId,
                    Type = log.Type,
                    StoreLocationId = log.StoreLocationId
                    
                });

            }
                
            var createResult = await _repositoryManager.StockMovementLog
                .AddMovementLogs(stockMovementLogToAdd, trackChanges);

            foreach(var stockMovement in stockMovementLogToAdd)
            {
                await Convert(stockMovement.Id, trackChanges);
            }

            return new ServiceResponseModel<GetStockMovementLogDto>()
            {
                Data = mapper.Map<GetStockMovementLogDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<StockMovementLog>>> StockControl(string revenueCenterId, ItemOrder itemOrder, RestaurantSetting restaurantSetting, double quantity, bool trackChanges)
        {
            var movementLog = new List<StockMovementLog>();

            var checkitem = await _repositoryManager.Item.GetItem(itemOrder.ItemId, trackChanges);
            if(checkitem.Data.ItemGroup != ItemGroup.Recipe.ToString())
            {
                if (checkitem.Data.InventoryUOM  == null)
                {
                    return new ServiceResponseModel<List<StockMovementLog>>()
                                    {
                                        Message = $"{checkitem.Data.Name} does not have an inventory uom ",
                                        Status = ResponseStatus.Failed

                                    };
                }

                //  var checkprim = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
                //                     .FirstOrDefaultAsync(c => c.ItemId == checkitem.Data.Id && c.StoreLocation.RevenueCenterId == revenueCenterId);
                //                     if (checkprim is null)
                //                     {
                //                         return new ServiceResponseModel<List<StockMovementLog>>()
                //                         {
                //                             Message = $"{checkitem.Data.Name} Does Not Have A Store Location in this Rev Center",
                //                             Status = ResponseStatus.Failed

                //                         };
                //                     }

                var checkprim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
                                .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);
                                if (checkprim is null)
                                    {
                                        return new ServiceResponseModel<List<StockMovementLog>>()
                                        {
                                            Message = $"Rev Center Does Not Have a Primary Store Location",
                                            Status = ResponseStatus.Failed

                                        };
                                    }

                var MeasurementRelationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(checkitem.Data.InventoryUOMId, checkitem.Data.UnitOfMeasurementId, trackChanges)
                                        .FirstOrDefault(c => c.UnitOfMeasurementId == checkitem.Data.InventoryUOMId && c.UnitTwoId == checkitem.Data.UnitOfMeasurementId);
                                        if (MeasurementRelationship is null)
                                        {
                                           return new ServiceResponseModel<List<StockMovementLog>>()
                                            {
                                                Message = $"{checkitem.Data.InventoryUOM.Name} does not have a relationship on item {checkitem.Data.Name}",
                                                Status = ResponseStatus.Failed

                                            };
                                        }

                 var itemStock =  await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
                                .FirstOrDefaultAsync(c => c.ItemId == checkitem.Data.Id && c.StoreLocationId == checkprim.Id);
                                // if (checkitem.Data.ItemGroup != ItemGroup.Recipe.ToString() && itemStock is null)
                                // {
                                //     return new ServiceResponseModel<List<StockMovementLog>>()
                                //     {
                                //         Message = $"{checkitem.Data.Name} is not in stock",
                                //         Status = ResponseStatus.Failed

                                //     };
                                // }
                                // if(itemStock is null && restaurantSetting.StockOversell == true)
                                // {
                                    
                                
                                // }
                                // else if (itemStock is null && !restaurantSetting.StockOversell )
                                // {
                                //     return new ServiceResponseModel<List<StockMovementLog>>()
                                //     {
                                //         Message = $"{checkitem.Data.Name} is not in stock",
                                //         Status = ResponseStatus.Failed

                                //     };
                                // }
            } 
            
           if (checkitem.Data.Components.Count > 0)
           {
                foreach (var comp in checkitem.Data.Components)
                {
                    if (comp.ItemBody.Item.InventoryUOMId == null)
                    {
                        return new ServiceResponseModel<List<StockMovementLog>>()
                        {
                            Message = $"{comp.ItemBody.Item.Name} does not have an inventory uom ",
                            Status = ResponseStatus.Failed

                        };
                    }

                    // var compPrim = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
                    //                 .FirstOrDefaultAsync(c => c.ItemId == comp.ItemBody.ItemId && c.StoreLocation.RevenueCenterId == revenueCenterId);

                    //     if (compPrim is null)
                    //     {
                    //         return new ServiceResponseModel<List<StockMovementLog>>()
                    //         {
                    //             Message = $"{comp.ItemBody.Item.Name} Does Not Have A Store Location in this Rev Center",
                    //             Status = ResponseStatus.Failed

                    //         };
                    //     }

                     var compPrim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
                                .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);
                                if (compPrim is null)
                                    {
                                        return new ServiceResponseModel<List<StockMovementLog>>()
                                        {
                                            Message = "Rev Center Does Not Have a Primary Store Location",
                                            Status = ResponseStatus.Failed

                                        };
                                    }

                    var uomr = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(comp.ItemBody.Item.InventoryUOMId, comp.ItemBody.Item.UnitOfMeasurementId, trackChanges)
                            .FirstOrDefault(c => c.UnitOfMeasurementId == comp.ItemBody.Item.InventoryUOMId && c.UnitTwoId == comp.ItemBody.Item.UnitOfMeasurementId);

                        if (uomr is null)
                        {
                            return new ServiceResponseModel<List<StockMovementLog>>()
                            {
                                Message = $"{comp.ItemBody.Item.InventoryUOM.Name} Does Not Have A Relationship",
                                Status = ResponseStatus.Failed

                            };
                        }

                }
            }
            
            var item = await _itemService.GetItemIncStockById(revenueCenterId, itemOrder.ItemId, quantity, trackChanges);
            if(item is null)
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {
                    Message = $"Inventory Error: {checkitem.Data.Name} or its components have not been added to stock",
                    Status = ResponseStatus.Failed

                };
            }

            var prim = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
                .FirstOrDefaultAsync(c =>  c.StoreLocation.IsPrimary == true && c.StoreLocation.RevenueCenterId == revenueCenterId);

            if (prim is null)
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {

                    Message = "Revenue Center Does Not Have a Primary Store Location",
                    Status = ResponseStatus.Failed

                };
            }

            var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.InventoryUOMId, item.UnitOfMeasurementId, true)
                        .FirstOrDefault(c => c.UnitOfMeasurementId == item.InventoryUOMId && c.UnitTwoId == item.UnitOfMeasurementId);
                        
                        if (relationship is null)
                        {
                            return new ServiceResponseModel<List<StockMovementLog>>()
                                {
                                    Message = $"You have not created a relationship for your unit of measure for {item.InventoryUOM.Name}",
                                    Status = ResponseStatus.Failed
                                };

                        };


            if (item != null )
            {
                
                    if (item.ItemGroup != "Recipe" && ((item.ItemStock.AvailableQuantity - itemOrder.Quantity * relationship.Ratio * item.Unit) >= item.ItemStock.ThresholdQuantity || restaurantSetting.StockOversell == true))
                    {
                        movementLog.Add(new StockMovementLog(item.Id, itemOrder.Quantity * relationship.Ratio * item.Unit, StockMovement.Remove, item.InventoryUOMId, prim.StoreLocationId, item.RestaurantId, $"Deduction From Sale {itemOrder.OrderId} ", item.ItemStock.AvailableQuantity, itemOrder.Amount, itemOrder.OrderId, false));
                    }
                    else if((item.ItemGroup != "Recipe" && ((item.ItemStock.AvailableQuantity - itemOrder.Quantity * relationship.Ratio * item.Unit) < item.ItemStock.ThresholdQuantity && !restaurantSetting.StockOversell)))
                    {
                        return new ServiceResponseModel<List<StockMovementLog>>()
                        {
                            //Out of Stock Warning
                            Message = $"The available quantity for {item.Name} is not enough to process this order",
                            Status = ResponseStatus.Failed
                    
                        };

                    };

                    if (item.Components.Count > 0)
                    {
                        foreach (var itemComp in item.Components)
                        {
                            var uomr = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(itemComp.ItemBody.Item.InventoryUOMId, itemComp.ItemBody.UnitOfMeasurementId, trackChanges)
                            .FirstOrDefault(c => c.UnitOfMeasurementId == itemComp.ItemBody.Item.InventoryUOMId && c.UnitTwoId == itemComp.ItemBody.UnitOfMeasurementId);

                            if (uomr is null)
                            {
                                return new ServiceResponseModel<List<StockMovementLog>>()
                                {
                                    Message = $"{itemComp.ItemBody.Item.Name} Does Not Have A Relationship For {itemComp.ItemBody.Item.InventoryUOM.Name} to {itemComp.ItemBody.UnitOfMeasurement.Name}",
                                    Status = ResponseStatus.Failed
                                };
                            }

                            if ((itemComp.ItemBody.Item.ItemStock.AvailableQuantity - (itemComp.ItemBody.Quantity * itemOrder.Quantity * uomr.Ratio)) < itemComp.ItemBody.Item.ItemStock.ThresholdQuantity && !restaurantSetting.StockOversell)
                            {
                                //Out of Stock Warning
                                return new ServiceResponseModel<List<StockMovementLog>>()
                                {
                                    Message = $"The available quantity for {itemComp.ItemBody.Item.Name} is not enough to process this order",
                                    Status = ResponseStatus.Failed
                                };
                            }
                            movementLog.Add(new StockMovementLog(itemComp.ItemBody.ItemId, itemComp.ItemBody.Quantity * itemOrder.Quantity * uomr.Ratio, StockMovement.Remove, itemComp.ItemBody.Item.InventoryUOMId, prim.StoreLocationId,itemComp.ItemBody.Item.RestaurantId,$"Deduction From Sale {itemOrder.OrderId}", itemComp.ItemBody.Item.ItemStock.AvailableQuantity, itemOrder.Amount, itemOrder.OrderId, false));
                        };
                    }
            }
                
            else
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {
                    Message = $"Item Not Available In Stock",
                    Status = ResponseStatus.Failed
                };
            }

            return new ServiceResponseModel<List<StockMovementLog>>()
            {
                Data = movementLog,
                Message = "Success",
                Status = ResponseStatus.Success
            };

        }

        public async Task<ServiceResponseModel<List<StockMovementLog>>> RefundOrder(string revenueCenterId, ItemOrder itemOrder, RestaurantSetting restaurantSetting, double quantity, bool trackChanges)
        {
            var movementLog = new List<StockMovementLog>();
            //var deductLog = new List<DeductionLog>(); 

            // var itemOrder = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, trackChanges);
            // if (itemOrder.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<List<StockMovementLog>>()
            //     {
            //         Message = "Item Sale Not Found",
            //         Status = ResponseStatus.NotFound

            //     };
            // }

            var checkitem = await _itemService.GetItem(itemOrder.ItemId, trackChanges);
            
            var item = await _itemService.GetItemIncStockById(revenueCenterId, itemOrder.ItemId, quantity, trackChanges);
            if(item is null)
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {
                    Message = $"Inventory Error: {checkitem.Data.Name} or its components have not been added to stock",
                    Status = ResponseStatus.Failed

                };
            }
            var prim = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
                .FirstOrDefaultAsync(c =>  c.StoreLocation.IsPrimary == true && c.StoreLocation.RevenueCenterId == revenueCenterId);

            if (prim is null)
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {

                    Message = "Revenue Center Does Not Have a Primary Store Location",
                    Status = ResponseStatus.Failed

                };
            }


            if (item != null )
            {
                
                    if (item.ItemGroup != "Recipe" && ((item.ItemStock.AvailableQuantity - itemOrder.Quantity) >= item.ItemStock.ThresholdQuantity || restaurantSetting.StockOversell == true))
                    {
                        movementLog.Add(new StockMovementLog(item.Id, itemOrder.Quantity * item.Unit, StockMovement.Add, item.UnitOfMeasurementId, prim.StoreLocationId, item.RestaurantId, "Addition From Deleted Sale", item.ItemStock.AvailableQuantity, itemOrder.Amount, itemOrder.OrderId, false));
                    }
                    // else if((item.ItemGroup != "Recipe" && ((item.ItemStock.AvailableQuantity - itemOrder.Quantity) <= item.ItemStock.ThresholdQuantity && !restaurantSetting.StockOversell)))
                    // {
                    //     return new ServiceResponseModel<List<StockMovementLog>>()
                    //     {
                    //         //Out of Stock Warning
                    //         Message = $"The available quantity for {item.Name} is not enough to process this order",
                    //         Status = ResponseStatus.Failed
                    
                    //     };

                    // };

                    if (item.Components.Count > 0)
                    {
                        foreach (var itemComp in item.Components)
                        {
                            // if ((itemComp.ItemBody.Item.ItemStock.AvailableQuantity - (itemComp.ItemBody.Quantity * itemOrder.Quantity)) <= itemComp.ItemBody.Item.ItemStock.ThresholdQuantity)
                            // {
                            //     //Out of Stock Warning
                            //     return new ServiceResponseModel<List<StockMovementLog>>()
                            //     {
                            //         Message = $"The available quantity for {item.Name} is not enough to process this order",
                            //         Status = ResponseStatus.Failed
                            //     };
                            // }
                            movementLog.Add(new StockMovementLog(itemComp.ItemBody.ItemId, itemComp.ItemBody.Quantity * itemOrder.Quantity, StockMovement.Add, itemComp.ItemBody.Item.UnitOfMeasurementId, prim.StoreLocationId,itemComp.ItemBody.Item.RestaurantId,$"Deduction From Sale {itemOrder.OrderId}", itemComp.ItemBody.Item.ItemStock.AvailableQuantity, itemOrder.Amount, itemOrder.OrderId, false));
                        };
                    }
            }
                
            else
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {
                    Message = $"{itemOrder.Item.Name} Not Available In Stock",
                    Status = ResponseStatus.Failed
                };
            }

            return new ServiceResponseModel<List<StockMovementLog>>()
            {
                Data = movementLog,
                Message = "Success",
                Status = ResponseStatus.Success
            };

        }

        public async Task<ServiceResponseModel<List<GetStockMovementLogDto>>> GetAllStockMovementLogs()
        {
            var StockMovementLog = await _repositoryManager.StockMovementLog
                .GetAllStockMovementLogs(false);

            return new ServiceResponseModel<List<GetStockMovementLogDto>>()
            {
                Data = mapper.Map<List<GetStockMovementLogDto>>(StockMovementLog.Data),
                Message = StockMovementLog.Message,
                Status = StockMovementLog.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStockMovementLogDto>>> GetAllStockMovementLogsByRestaurant(string restaurantId)
        {
            var StockMovementLog = await _repositoryManager.StockMovementLog
                .GetAllStockMovementLogsByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetStockMovementLogDto>>()
            {
                Data = mapper.Map<List<GetStockMovementLogDto>>(StockMovementLog.Data),
                Message = StockMovementLog.Message,
                Status = StockMovementLog.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockMovementLogDto>> GetStockMovementLog(string StockMovementLogId, bool trackChanges)
        {
            var result = await _repositoryManager.StockMovementLog.GetStockMovementLog(StockMovementLogId, trackChanges);

            return new ServiceResponseModel<GetStockMovementLogDto>()
            {
                Data = mapper.Map<GetStockMovementLogDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        // public async Task<ServiceResponseModel<GetStockMovementLogDto>> ToggleStockMovementLog(string StockMovementLogId)
        // {
        //     var checkForStockMovementLog = await _repositoryManager.StockMovementLog.GetStockMovementLog(StockMovementLogId, true);

        //     if (checkForStockMovementLog.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<GetStockMovementLogDto>()
        //         {
        //             Message = "StockMovementLog not found",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     checkForStockMovementLog.Data.IsActive = !checkForStockMovementLog.Data.IsActive;
        //     var updateResult = await _repositoryManager.StockMovementLog.UpdateStockMovementLog(checkForStockMovementLog.Data, true);

        //     return new ServiceResponseModel<GetStockMovementLogDto>()
        //     {
        //         Data = mapper.Map<GetStockMovementLogDto>(updateResult.Data),
        //         Message = updateResult.Message,
        //         Status = updateResult.Status
        //     };
        // }

        // public async Task<ServiceResponseModel<GetStockMovementLogDto>> UpdateStockMovementLog(string StockMovementLogId, UpdateStockMovementLogDto model)
        // {
        //     var checkForStockMovementLog = await _repositoryManager.StockMovementLog.GetStockMovementLog(StockMovementLogId, true);

        //     if (checkForStockMovementLog.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<GetStockMovementLogDto>()
        //         {
        //             Message = "StockMovementLog does not exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     checkForStockMovementLog.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForStockMovementLog.Data.Name : model.Name;
        //     checkForStockMovementLog.Data.Description = String.IsNullOrWhiteSpace(model.Description) ? checkForStockMovementLog.Data.Description : model.Description;
        //     checkForStockMovementLog.Data.PhoneNumber = String.IsNullOrWhiteSpace(model.PhoneNumber) ? checkForStockMovementLog.Data.PhoneNumber : model.PhoneNumber;
        //     checkForStockMovementLog.Data.Email = String.IsNullOrWhiteSpace(model.Email) ? checkForStockMovementLog.Data.Email : model.Email;
        //     checkForStockMovementLog.Data.Location = String.IsNullOrWhiteSpace(model.Location) ? checkForStockMovementLog.Data.Location : model.Location;
        //     checkForStockMovementLog.Data.Address = String.IsNullOrWhiteSpace(model.Address) ? checkForStockMovementLog.Data.Address : model.Address;


        //     var updateResult = await _repositoryManager.StockMovementLog.UpdateStockMovementLog(checkForStockMovementLog.Data, true);


        //     return new ServiceResponseModel<GetStockMovementLogDto>()
        //     {
        //         Data = mapper.Map<GetStockMovementLogDto>(updateResult.Data),
        //         Message = updateResult.Message,
        //         Status = updateResult.Status
        //     };
        // }
    }
}
