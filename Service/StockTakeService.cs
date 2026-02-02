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
    public class StockTakeService : IStockTakeService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public StockTakeService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetStockTakeDto>> AddStockTake(AddStockTakeDto takeDto, bool trackChanges)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(takeDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var location = await _repositoryManager.StoreLocation.GetStoreLocation(takeDto.StoreLocationId, trackChanges);
            if (location.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Store Location Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var user = await _repositoryManager.Staff.GetStaff(takeDto.UserId, trackChanges);
            if (user.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var checkExistingStockTake = await _repositoryManager.StockTake.ListAllStockTake(trackChanges)
            //     .AnyAsync(c => c.RestaurantId == takeDto.RestaurantId 
            //     && c.Status == StockTakeStatus.Pending || c.Status == StockTakeStatus.Draft 
            //     && c.StoreLocation.RevenueCenterId == location.Data.RevenueCenterId);

                //if (checkExistingStockTake)
                //{
                //    return new ServiceResponseModel<GetStockTakeDto>()
                //    {
                //        Message = "You Have A Draft or Pending Stock Take",
                //        Status = ResponseStatus.NotFound
                //    };
                //}

            var take =  _repositoryManager.StockTake.ListAllStockTake(trackChanges)
                .Where(c => c.RestaurantId == takeDto.RestaurantId 
                && c.Status == StockTakeStatus.Pending || c.Status == StockTakeStatus.Draft)
                .Where(c => c.StoreLocation.RevenueCenterId == location.Data.RevenueCenterId)
                .ToList();

            if (take.Count > 0)
                {
                   return new ServiceResponseModel<GetStockTakeDto>()
                   {
                       Message = "You Have A Draft or Pending Stock Take",
                       Status = ResponseStatus.NotFound
                   };
                }

            var stockTakeToAdd = new StockTake()
            {
               RestaurantId = takeDto.RestaurantId,
               StoreLocationId = takeDto.StoreLocationId,
               UserId = takeDto.UserId, 
               //ExpenseAccount = takeDto.ExpenseAccount,
               //Reference = takeDto.Reference,
               EffectiveDate = takeDto.EffectiveDate,
               //InclQuantityOnHand = takeDto.InclQuantityOnHand,
               Status = StockTakeStatus.Draft
                
            };

            var itemToAdd = new List<ItemStockTake>();

            if (takeDto.Items.Count <= 0)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                    {
                        Message = "Cannot Create Stock Take Without Items",
                        Status = ResponseStatus.NotFound
                    };
            }

                foreach(var item in takeDto.Items)
                {
                    var itemStore = await _repositoryManager.ItemStoreLocation.GetItemStoreLocation(item.ItemStoreId, true);
                    if (itemStore.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetStockTakeDto>()
                        {
                            Message = "Item Store Location Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    var uOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, true);
                    if (uOM.Status == ResponseStatus.NotFound )
                    {
                        return new ServiceResponseModel<GetStockTakeDto>()
                        {
                            Message = "Unit Of Measurement Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemToAdd.Add(new ItemStockTake()
                    {
                        ItemStoreId = item.ItemStoreId,
                        UnitOfMeasurementId = item.UnitOfMeasurementId,
                        QuantityOnHand = item.QuantityOnHand,
                        StockTakeQuantity = item.StockTakeQuantity,
                        Variance = item.Variance,
                        //Reason = item.Reason
                    
                    });

                }
                stockTakeToAdd.Items = itemToAdd;



            var createResult = await _repositoryManager.StockTake
                .AddStockTake(stockTakeToAdd, trackChanges);

            return new ServiceResponseModel<GetStockTakeDto>()
            {
                Data = mapper.Map<GetStockTakeDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockAdjustmentDto>> StockAdjustment(StockAdjustmentDto model)
        {
            var checkForStockTake = await _repositoryManager.StockTake.GetStockTake(model.StockTakeId, true);

            if (checkForStockTake.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockAdjustmentDto>()
                {
                    Message = "Stock Take not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTake.Data.Status != StockTakeStatus.Completed)
            {
                return new ServiceResponseModel<GetStockAdjustmentDto>()
                {
                    Message = "Only Completed Stock Take Can Be Adjusted",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTake.Data.StockAdjustment != null)
            {
                return new ServiceResponseModel<GetStockAdjustmentDto>()
                {
                    Message = "Stock Adjustment Has Already Been Effected",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockTake.Data.IsStockAdjusted = true;

            // var resetitems = await _repositoryManager.ItemStockTake.RemoveItemStockTakes(checkForStockTake.Data.Items);

            // var itemToAdd = new List<ItemStockTake>();

            //     foreach(var item in model.Items)
            //     {
            //         var itemStore = await _repositoryManager.ItemStoreLocation.GetItemStoreLocation(item.ItemStoreId, true);
            //         if (itemStore.Status == ResponseStatus.NotFound)
            //         {
            //             return new ServiceResponseModel<GetStockAdjustmentDto>()
            //             {
            //                 Message = "Item Store Location Not Found",
            //                 Status = ResponseStatus.NotFound
            //             };
            //         };

            //         var uOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, true);
            //         if (uOM.Status == ResponseStatus.NotFound )
            //         {
            //             return new ServiceResponseModel<GetStockAdjustmentDto>()
            //             {
            //                 Message = "Unit Of Measurement Not Found",
            //                 Status = ResponseStatus.NotFound
            //             };
            //         }

            //         itemToAdd.Add(new ItemStockTake()
            //         {
            //             ItemStoreId = item.ItemStoreId,
            //             UnitOfMeasurementId = item.UnitOfMeasurementId,
            //             QuantityOnHand = item.QuantityOnHand,
            //             StockTakeQuantity = item.StockTakeQuantity,
            //             Variance = item.Variance,
            //             //Reason = item.Reason
                    
            //         });

            //     }
                
            //     checkForStockTake.Data.Items = itemToAdd;

            var updateTake = await _repositoryManager.StockTake.UpdateStockTake(checkForStockTake.Data, true);

            var storeLocationItemsToUpdate = new List<ItemStoreLocation>();
            foreach(var _itemStock in checkForStockTake.Data.Items)
            {
                double avquantity = 0;
                var itemStoreLocation = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                .FirstOrDefaultAsync(c => c.Id == _itemStock.ItemStoreId);
                avquantity = itemStoreLocation.AvailableQuantity;

                if(itemStoreLocation is not null)
                {
                    itemStoreLocation.AvailableQuantity = _itemStock.StockTakeQuantity;
                    storeLocationItemsToUpdate.Add(itemStoreLocation);
                }

                if (_itemStock.QuantityOnHand < _itemStock.StockTakeQuantity)
                {
                    var deductLog = new DeductionLog ()
                    { 
                        Activity = StockActions.StockAddition,
                        RestaurantId = checkForStockTake.Data.RestaurantId,
                        ItemId = _itemStock.ItemStore.ItemId,
                        QuantityAdded = 0,
                        QuantityDeducted = _itemStock.StockTakeQuantity - _itemStock.QuantityOnHand,
                        Reason = $"Stock Addition through EOM Inventory {checkForStockTake.Data.Id}",
                        OpeningQuantity = avquantity,
                        ClosingQuantity = _itemStock.StockTakeQuantity,
                        UnitOfMeasurementId = _itemStock.UnitOfMeasurementId,
                        StoreLocationId = checkForStockTake.Data.StoreLocationId,
                        //OriginLocationId = checkForStockTransferReceipt.Data.StockTransfer.OriginatingTransferRequestId
                    };

                    await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);
                }
                else if (_itemStock.QuantityOnHand > _itemStock.StockTakeQuantity)
                {
                    var deductLog = new DeductionLog ()
                    { 
                        Activity = StockActions.StockDeduction,
                        RestaurantId = checkForStockTake.Data.RestaurantId,
                        ItemId = _itemStock.ItemStore.ItemId,
                        QuantityAdded = _itemStock.QuantityOnHand - _itemStock.StockTakeQuantity,
                        QuantityDeducted = 0,
                        Reason = $"Stock Deduction through EOM Inventory {checkForStockTake.Data.Id}",
                        OpeningQuantity = avquantity,
                        ClosingQuantity = _itemStock.StockTakeQuantity,
                        UnitOfMeasurementId = _itemStock.UnitOfMeasurementId,
                        StoreLocationId = checkForStockTake.Data.StoreLocationId,
                        //OriginLocationId = checkForStockTransferReceipt.Data.StockTransfer.OriginatingTransferRequestId
                    };

                    await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);
                }


            }

            var updateResult = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocations(storeLocationItemsToUpdate, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                var newStockAdjustment = new StockAdjustment()
                {
                    RestaurantId = checkForStockTake.Data.RestaurantId,
                    StockTakeId = checkForStockTake.Data.Id,
                    Reason = model.Reason, 
                };

                var createAdjustment = await _repositoryManager.StockAdjustment.AddStockAdjustment(newStockAdjustment, true);

                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.CreateStockAdjustment, RestaurantId = checkForStockTake.Data.RestaurantId, UserId = checkForStockTake.Data.UserId, StockTakeId = checkForStockTake.Data.Id }, true);
               
                return new ServiceResponseModel<GetStockAdjustmentDto>()
                {
                    Data = mapper.Map<GetStockAdjustmentDto>(createAdjustment.Data),
                    Message = createAdjustment.Message,
                    Status = createAdjustment.Status
                };

            }
            else
            {
                return new ServiceResponseModel<GetStockAdjustmentDto>()
                {
                    Message = "Failed To Perform Stock Adjustment ",
                    Status = ResponseStatus.NotFound
                };
            }

           
        }

        public async Task<ServiceResponseModel<List<GetStockTakeDto>>> GetAllStockTakes()
        {
            var StockTake = await _repositoryManager.StockTake
                .GetAllStockTakes(false);

            return new ServiceResponseModel<List<GetStockTakeDto>>()
            {
                Data = mapper.Map<List<GetStockTakeDto>>(StockTake.Data),
                Message = StockTake.Message,
                Status = StockTake.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStockTakeDto>>> GetAllStockTakesByRestaurant(DateFilter model, string restaurantId)
        {
            var StockTake = await _repositoryManager.StockTake
                .GetAllStockTakesByRestaurant(model, restaurantId, false);

            return new ServiceResponseModel<List<GetStockTakeDto>>()
            {
                Data = mapper.Map<List<GetStockTakeDto>>(StockTake.Data),
                Message = StockTake.Message,
                Status = StockTake.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTakeDto>> GetStockTake(string stockTakeId, bool trackChanges)
        {
            var result = await _repositoryManager.StockTake.GetStockTake(stockTakeId, trackChanges);

            return new ServiceResponseModel<GetStockTakeDto>()
            {
                Data = mapper.Map<GetStockTakeDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTakeDto>> ToggleStockTake(string stockTakeId)
        {
            var checkForStockTake = await _repositoryManager.StockTake.GetStockTake(stockTakeId, true);

            if (checkForStockTake.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Stock Take not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockTake.Data.IsActive = !checkForStockTake.Data.IsActive;
            var updateResult = await _repositoryManager.StockTake.UpdateStockTake(checkForStockTake.Data, true);

            return new ServiceResponseModel<GetStockTakeDto>()
            {
                Data = mapper.Map<GetStockTakeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTakeDto>> AcceptStockTake(string stockTakeId,string approvedById)
        {
            var checkForStockTake = await _repositoryManager.StockTake.GetStockTake(stockTakeId, true);

            if (checkForStockTake.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Stock Take not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTake.Data.Status != StockTakeStatus.Pending)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Only Pending Stock Take Can be Completed",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockTake.Data.Status = StockTakeStatus.Completed;
            checkForStockTake.Data.DateAccepted = DateTime.UtcNow;
            checkForStockTake.Data.ApprovedById = approvedById;
            var updateResult = await _repositoryManager.StockTake.UpdateStockTake(checkForStockTake.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.ApproveStockTake, RestaurantId = checkForStockTake.Data.RestaurantId, UserId = approvedById, StockTakeId = checkForStockTake.Data.Id }, true);

            return new ServiceResponseModel<GetStockTakeDto>()
            {
                Data = mapper.Map<GetStockTakeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTakeDto>> VoidStockTake(string stockTakeId, string rejectedById)
        {
            var checkForStockTake = await _repositoryManager.StockTake.GetStockTake(stockTakeId, true);

            if (checkForStockTake.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Stock Take not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTake.Data.Status != StockTakeStatus.Pending)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Only Pending Stock Take Can be Voided",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockTake.Data.Status = StockTakeStatus.Void;
            checkForStockTake.Data.DateAccepted = DateTime.UtcNow;
            checkForStockTake.Data.RejectedById = rejectedById;
            var updateResult = await _repositoryManager.StockTake.UpdateStockTake(checkForStockTake.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.RejectStockTake, RestaurantId = checkForStockTake.Data.RestaurantId, UserId = rejectedById, StockTakeId = checkForStockTake.Data.Id }, true);

            return new ServiceResponseModel<GetStockTakeDto>()
            {
                Data = mapper.Map<GetStockTakeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTakeDto>> DraftStockTake(string stockTakeId)
        {
            var checkForStockTake = await _repositoryManager.StockTake.GetStockTake(stockTakeId, true);

            if (checkForStockTake.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Stock Take not found",
                    Status = ResponseStatus.NotFound
                };
            }

            // if (checkForStockTake.Data.Status != StockTakeStatus.Pending)
            // {
            //     return new ServiceResponseModel<GetStockTakeDto>()
            //     {
            //         Message = "Only Pending Stock Take Can be Voided",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            checkForStockTake.Data.Status = StockTakeStatus.Draft;
    

            var updateResult = await _repositoryManager.StockTake.UpdateStockTake(checkForStockTake.Data, true);

            //await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.RejectStockTake, UserId = checkForStockTake.Data.UserId, StockTakeId = checkForStockTake.Data.Id }, true);

            return new ServiceResponseModel<GetStockTakeDto>()
            {
                Data = mapper.Map<GetStockTakeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTakeDto>> UpdateStockTake(string stockTakeId, UpdateStockTakeDto model)
        {
            var checkForStockTake = await _repositoryManager.StockTake.GetStockTake(stockTakeId, true);

            if (checkForStockTake.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Stock Take does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTake.Data.Status != StockTakeStatus.Draft)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                {
                    Message = "Only Draft Stock Take Can be Updated",
                    Status = ResponseStatus.NotFound
                };
            }


            if (model.Items.Count <= 0)
            {
                return new ServiceResponseModel<GetStockTakeDto>()
                    {
                        Message = "Cannot Update Stock Take Without Items",
                        Status = ResponseStatus.NotFound
                    };
            }

            checkForStockTake.Data.RestaurantId = String.IsNullOrWhiteSpace(model.RestaurantId) ? checkForStockTake.Data.RestaurantId : model.RestaurantId;
            checkForStockTake.Data.StoreLocationId = String.IsNullOrWhiteSpace(model.StoreLocationId) ? checkForStockTake.Data.StoreLocationId : model.StoreLocationId;
            //checkForStockTake.Data.Reference = String.IsNullOrWhiteSpace(model.Reference) ? checkForStockTake.Data.Reference : model.Reference;
            checkForStockTake.Data.EffectiveDate = model.EffectiveDate;
            
            checkForStockTake.Data.Status = StockTakeStatus.Pending;
            //checkForStockTake.Data.InclQuantityOnHand = model.InclQuantityOnHand;

            var resetitems = await _repositoryManager.ItemStockTake.RemoveItemStockTakes(checkForStockTake.Data.Items);

            var itemToAdd = new List<ItemStockTake>();

                foreach(var item in model.Items)
                {
                    var itemStore = await _repositoryManager.ItemStoreLocation.GetItemStoreLocation(item.ItemStoreId, true);
                    if (itemStore.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetStockTakeDto>()
                        {
                            Message = "Item Store Location Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    var uOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, true);
                    if (uOM.Status == ResponseStatus.NotFound )
                    {
                        return new ServiceResponseModel<GetStockTakeDto>()
                        {
                            Message = "Unit Of Measurement Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemToAdd.Add(new ItemStockTake()
                    {
                        ItemStoreId = item.ItemStoreId,
                        UnitOfMeasurementId = item.UnitOfMeasurementId,
                        QuantityOnHand = item.QuantityOnHand,
                        StockTakeQuantity = item.StockTakeQuantity,
                        Variance = item.Variance,
                        //Reason = item.Reason
                    
                    });

                }
                checkForStockTake.Data.Items = itemToAdd;
            


            var updateResult = await _repositoryManager.StockTake.UpdateStockTake(checkForStockTake.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.UpdateStockTake, UserId = checkForStockTake.Data.UserId, RestaurantId = checkForStockTake.Data.RestaurantId, StockTakeId = checkForStockTake.Data.Id }, true);

            return new ServiceResponseModel<GetStockTakeDto>()
            {
                Data = mapper.Map<GetStockTakeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
