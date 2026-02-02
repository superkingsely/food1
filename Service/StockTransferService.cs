using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;


namespace Service
{
    public class StockTransferService : IStockTransferService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICommsService _commsService;
        private readonly IMapper mapper;

        public StockTransferService(IRepositoryManager repositoryManager, ICommsService commsService, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _commsService = commsService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetStockTransferDto>> AddStockTransfer(CreateStockTransferDto stockTransferDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(stockTransferDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var sendRestaurant = await _repositoryManager.StoreLocation.GetStoreLocation(stockTransferDto.OriginatingTransferRequestId, trackChanges);
            if (sendRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Originating Store Location Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var sendLoc = await _repositoryManager.StoreLocation.GetStoreLocation(stockTransferDto.DestinationTransferRequestId, trackChanges);
            if(sendLoc.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Destination Store Location Does Not Exist",
                    Status = ResponseStatus.NotFound
                };

            }

            var user = await _repositoryManager.Staff.GetStaff(stockTransferDto.UserId, trackChanges);
            if(user.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = $"User with Id {stockTransferDto.UserId} Does Not Exist",
                    Status = ResponseStatus.NotFound
                };

            }

            
            var stockTransferToAdd = new StockTransfer()
            {
                //StockRequestId = stockTransferDto.
                RestaurantId = stockTransferDto.RestaurantId,
                RequestDate = DateTime.UtcNow,
                OriginatingTransferRequestId = stockTransferDto.OriginatingTransferRequestId,
                DestinationTransferRequestId = stockTransferDto.DestinationTransferRequestId,
                ScheduledDate = stockTransferDto.ScheduledDate,
                UserId = stockTransferDto.UserId,
            };

            var itemRequestsToAdd = new List<ItemStockTransfer>();

            foreach (var item in stockTransferDto.Items)
            {
                var items = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);
                if (items.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockTransferDto>()
                    {
                        Message = "Item you are requesting Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if(items.Data.InventoryUOM == null)
                {
                    return new ServiceResponseModel<GetStockTransferDto>()
                            {
                                Message = $"Item {items.Data.Name} Does Not Have An Inventory UOM",
                                Status = ResponseStatus.NotFound
                            };
                }


                var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(items.Data.InventoryUOMId, items.Data.UnitOfMeasurementId, true)
                    .FirstOrDefault(c => c.UnitOfMeasurementId == item.UnitOfMeasurementId && c.UnitTwoId == items.Data.UnitOfMeasurementId);
                    if (relationship is null)
                    {
                        return new ServiceResponseModel<GetStockTransferDto>()
                            {
                                Message = $"You have not created a relationship for your unit of measure {items.Data.InventoryUOM.Name}",
                                Status = ResponseStatus.NotFound
                            };

                    };

                if (item.QuantityNeeded > item.QuantityAvailable)
                {
                    return new ServiceResponseModel<GetStockTransferDto>()
                            {
                                Message = $"Quantity Available Exceeds Quantity Needed On Item {items.Data.Name}",
                                Status = ResponseStatus.NotFound
                            };
                }

     
                itemRequestsToAdd.Add(new ItemStockTransfer()
                {
                    ItemId = item.ItemId,
                    UnitOfMeasurementRelationshipId = relationship.Id,
                    UnitOfMeasurementId = item.UnitOfMeasurementId, 
                    QuantityNeeded = item.QuantityNeeded,
                    QuantityAvailable = item.QuantityAvailable

                    
                });
            }

            stockTransferToAdd.Items = itemRequestsToAdd;

            var count = _repositoryManager.StockTransfer.ListAllStockTransfer(trackChanges)
            .Where(c => c.RestaurantId == stockTransferDto.RestaurantId)
            .Count();

            stockTransferToAdd.Id = $"STT-{restaurant.Data.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count)}";

            var createResult = await _repositoryManager.StockTransfer
                .AddStockTransfer(stockTransferToAdd, trackChanges);

            var stockLogToAdd = new StockLog()
            {
                Activity = StockActions.CreateStockTransfer,
                UserId = stockTransferDto.UserId,
                StockTransferId = stockTransferToAdd.Id,
                RestaurantId = stockTransferDto.RestaurantId
            };

            var createLog = await _repositoryManager.StockLog.AddStockLog(stockLogToAdd, trackChanges);

            if (stockTransferDto.Emails is not null)
            {
                foreach(var recipi in stockTransferDto.Emails)
                {
                    await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Good Day, \n\n" +
                                  $"The Stock Transfer Request {stockTransferToAdd.Id}, received by {user.Data.FirstName +" "+ user.Data.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Transfer Request Notification",
                        ReciepeintAddress = recipi,
                        IsHtml = false
                    });

                }
            }

            return new ServiceResponseModel<GetStockTransferDto>()
            {
                Data = mapper.Map<GetStockTransferDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStockTransferDto>>> GetAllStockTransfersByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetStockTransferDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var StockTransfer = await _repositoryManager.StockTransfer
                .GetAllStockTransfersByRestaurant(model,restaurantId, false);

            return new ServiceResponseModel<List<GetStockTransferDto>>()
            {
                Data = mapper.Map<List<GetStockTransferDto>>(StockTransfer.Data),
                Message = StockTransfer.Message,
                Status = StockTransfer.Status
            };
        }
        public async Task<ServiceResponseModel<List<GetStockTransferDto>>> GetAllInTransit(DateFilter model, string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetStockTransferDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var StockTransfer = await _repositoryManager.StockTransfer
                .GetAllInTransit(model,restaurantId, false);

            return new ServiceResponseModel<List<GetStockTransferDto>>()
            {
                Data = mapper.Map<List<GetStockTransferDto>>(StockTransfer.Data),
                Message = StockTransfer.Message,
                Status = StockTransfer.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetStockTransferDto>> GetStockTransfer(string stockTransferId, bool trackChanges)
        {
            var result = await _repositoryManager.StockTransfer.GetStockTransfer(stockTransferId, trackChanges);

            return new ServiceResponseModel<GetStockTransferDto>()
            {
                Data = mapper.Map<GetStockTransferDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferDto>> ToggleStockTransfer(string stockTransferId)
        {
            var checkForStockTransfer = await _repositoryManager.StockTransfer.GetStockTransfer(stockTransferId, true);

            if (checkForStockTransfer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Transfer not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockTransfer.Data.IsActive = !checkForStockTransfer.Data.IsActive;
            var updateResult = await _repositoryManager.StockTransfer.UpdateStockTransfer(checkForStockTransfer.Data, true);

            return new ServiceResponseModel<GetStockTransferDto>()
            {
                Data = mapper.Map<GetStockTransferDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferDto>> UpdateStockTransfer(string stockTransferId, UpdateStockTransferDto model)
        {
            var checkForStockTransfer = await _repositoryManager.StockTransfer.GetStockTransfer(stockTransferId, true);

            if (checkForStockTransfer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Transfer does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // if (checkForStockTransfer.Data.Status != StockTransferStatus.Waiting)
            // {
            //     return new ServiceResponseModel<GetStockTransferDto>()
            //     {
            //         Message = "Only Waiting Stock Transfer Can Be Modified",
            //         Status = ResponseStatus.NotFound
            //     };
            // }
          
            checkForStockTransfer.Data.OriginatingTransferRequestId = model.OriginatingTransferRequestId;
            checkForStockTransfer.Data.DestinationTransferRequestId = model.DestinationTransferRequestId;
            checkForStockTransfer.Data.RequestDate = model.RequestDate;
            checkForStockTransfer.Data.ScheduledDate = model.ScheduledDate;
            checkForStockTransfer.Data.Status = StockTransferStatus.Ready;
            //checkForStockTransfer.Data.AvailableQuantity = model.AvailableQuantity;
            
            await _repositoryManager.ItemStockTransfer.RemoveItemStockTransfers(checkForStockTransfer.Data.Items);
            var itemRequestsToAdd = new List<ItemStockTransfer>();

            foreach (var item in model.Items)
            {
                var items = await _repositoryManager.Item.GetItem(item.ItemId, true);
                if (items.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockTransferDto>()
                    {
                        Message = "Item you are requesting Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(items.Data.InventoryUOMId, items.Data.UnitOfMeasurementId, true)
                    .FirstOrDefault(c => c.UnitOfMeasurementId == item.UnitOfMeasurementId && c.UnitTwoId == items.Data.UnitOfMeasurementId);
                    if (relationship is null)
                    {
                        return new ServiceResponseModel<GetStockTransferDto>()
                            {
                                Message = $"You have not created a relationship for your unit of measure {items.Data.InventoryUOM.Name}",
                                Status = ResponseStatus.NotFound
                            };

                    };

                itemRequestsToAdd.Add(new ItemStockTransfer()
                {
                    ItemId = item.ItemId,
                    UnitOfMeasurementRelationshipId = relationship.Id,
                    UnitOfMeasurementId = item.UnitOfMeasurementId, 
                    QuantityNeeded = item.QuantityNeeded, 
                    QuantityAvailable = item.QuantityAvailable,
                    SenderQuantity = item.SenderQuantity
                });
            }

            checkForStockTransfer.Data.Items = itemRequestsToAdd;
        
            var updateResult = await _repositoryManager.StockTransfer.UpdateStockTransfer(checkForStockTransfer.Data, true);


            return new ServiceResponseModel<GetStockTransferDto>()
            {
                Data = mapper.Map<GetStockTransferDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferDto>> AcceptStockTransfer(string stockTransferId, ApproveStockTransferDto model)
        {
            var checkForStockTransfer = await _repositoryManager.StockTransfer.GetStockTransfer(stockTransferId, true);

            if (checkForStockTransfer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTransfer.Data.IsAccepted == true)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Transfer Has Already Been Accepted",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockTransfer.Data.Status = StockTransferStatus.InTransit;
            checkForStockTransfer.Data.UserId = model.UserId;
            checkForStockTransfer.Data.IsAccepted = true;

            var movementLog = new List<StockMovementLog>();

            if (checkForStockTransfer.Data.Items.Count > 0 )
            {
                foreach (var item in checkForStockTransfer.Data.Items)
                {
                    var stockItem = await _repositoryManager.ItemStoreLocation.GetByItemId(checkForStockTransfer.Data.OriginatingTransferRequestId, item.ItemId, true);
                    if (stockItem.Status == ResponseStatus.Success)
                    {
                        var quantityBalance = item.QuantityNeeded ;
                        var remainder = stockItem.Data.AvailableQuantity - quantityBalance;
                        if ( remainder < stockItem.Data.ThresholdQuantity)
                        {
                            return new ServiceResponseModel<GetStockTransferDto>()
                            {
                                Message = $"The item {item.Item.Name} requested is not sufficient for a transfer with only {stockItem.Data.AvailableQuantity} available, and {item.QuantityNeeded} requested",
                                Status = ResponseStatus.Failed
                            };
                        }

                        movementLog.Add(new StockMovementLog(item.ItemId, item.QuantityNeeded, StockMovement.Remove, item.UnitOfMeasurementId, stockItem.Data.StoreLocationId, stockItem.Data.RestaurantId, "Stock Transfer", stockItem.Data.AvailableQuantity, 0, null, true));

                    var inventoryShift = new InventoryShift ()
                    {
                        Activity = StockActions.ApproveStockTransfer,
                        Reason = $"Stock Deduction through Stock Transfer {checkForStockTransfer.Data.Id}",
                        RestaurantId = checkForStockTransfer.Data.RestaurantId,
                        ItemId = item.ItemId,
                        UnitOfMeasurementId =  item.UnitOfMeasurementId,
                        OpeningQuantity = stockItem.Data.AvailableQuantity,
                        Purchase = 0,
                        Received = 0,
                        ClosingExpected = stockItem.Data.AvailableQuantity - quantityBalance,
                        StoreLocationId = checkForStockTransfer.Data.OriginatingTransferRequestId,
                        TransferIn = 0,
                        TransferOut = item.QuantityNeeded,
                        QuantitySold = 0,
                    };

                    await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShift, true);

                    var foodCost = new FoodCost ()
                    {
                        Activity = StockActions.ApproveStockTransfer,
                        Reason = $"Stock Deduction through Stock Transfer {checkForStockTransfer.Data.Id}",
                        RestaurantId = checkForStockTransfer.Data.RestaurantId,
                        ItemId = item.ItemId,
                        UnitOfMeasurementId =  item.UnitOfMeasurementId,
                        OpeningQuantity = stockItem.Data.AvailableQuantity,
                        ClosingExpected = stockItem.Data.AvailableQuantity - quantityBalance,
                        StoreLocationId = checkForStockTransfer.Data.OriginatingTransferRequestId,
                        TransferIn = 0,
                        TransferOut = item.QuantityNeeded,
                        QuantitySold = 0,
                        PricePerItem = (double)item.Item.SellingPrice,
                        PricePerUnit = (double)item.Item.CostPrice,
                        ActualCost = item.Item.CostPrice,
                    };

                    await _repositoryManager.FoodCost.AddFoodCost(foodCost, true);
                    
                    } 
                }
            }
        
            var updateResult = await _repositoryManager.StockTransfer.UpdateStockTransfer(checkForStockTransfer.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.ApproveStockTransfer, RestaurantId = checkForStockTransfer.Data.RestaurantId, UserId = model.UserId, StockTransferId = checkForStockTransfer.Data.Id }, true); // stock control
                if (movementLog.Count > 0)
                {
                    await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, true);
                }
            }

            return new ServiceResponseModel<GetStockTransferDto>()
            {
                Data = mapper.Map<GetStockTransferDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferDto>> CompleteStockTransfer(string stockTransferId, ApproveStockTransferDto model)
        {
            var checkForStockTransfer = await _repositoryManager.StockTransfer.GetStockTransfer(stockTransferId, true);

            if (checkForStockTransfer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Transfer does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTransfer.Data.Status != StockTransferStatus.InTransit)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Request Cannot Be Completed, Status Not Ready",
                    Status = ResponseStatus.NotFound
                };
            }

            //var receipt =  _repositoryManager.StockTransferReceipt.ListAllStockTransferReceipt(true)
            //.Where(c => c.StockTransferId == stockTransferId);

            var receipts = await _repositoryManager.StockTransferReceipt.GetByRequestId(stockTransferId, true);

            if (receipts.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Cannot complete stock transfer without a transfer receipt",
                    Status = ResponseStatus.NotFound
                };
            }
          
           
            checkForStockTransfer.Data.Status = StockTransferStatus.Completed;
            checkForStockTransfer.Data.IsAccepted = true;
            checkForStockTransfer.Data.DateCompleted = DateTime.UtcNow;

        
            var updateResult = await _repositoryManager.StockTransfer.UpdateStockTransfer(checkForStockTransfer.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.CompleteStockTransfer, RestaurantId = checkForStockTransfer.Data.RestaurantId, UserId = model.UserId, StockTransferId = checkForStockTransfer.Data.Id }, true); // stock control
                
            }


            return new ServiceResponseModel<GetStockTransferDto>()
            {
                Data = mapper.Map<GetStockTransferDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferDto>> RejectStockTransfer(string stockTransferId, ApproveStockTransferDto model)
        {
            var checkForStockTransfer = await _repositoryManager.StockTransfer.GetStockTransfer(stockTransferId, true);

            if (checkForStockTransfer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Transfer does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // if (checkForStockTransfer.Data.Status != StockTransferStatus.InTransit)
            // {
            //     return new ServiceResponseModel<GetStockTransferDto>()
            //     {
            //         Message = "Stock Request Cannot Be Completed, Status Not Ready",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            //var receipt =  _repositoryManager.StockTransferReceipt.ListAllStockTransferReceipt(true)
            //.Where(c => c.StockTransferId == stockTransferId);

            // var receipts = await _repositoryManager.StockTransferReceipt.GetByRequestId(stockTransferId, true);

            // if (receipts.Status != ResponseStatus.Success)
            // {
            //     return new ServiceResponseModel<GetStockTransferDto>()
            //     {
            //         Message = "Cannot complete stock transfer without a transfer receipt",
            //         Status = ResponseStatus.NotFound
            //     };
            // }
          
           
            checkForStockTransfer.Data.Status = StockTransferStatus.Rejected;
            checkForStockTransfer.Data.RejectReason = model.RejectReason;
            checkForStockTransfer.Data.UserId = model.UserId;

            //checkForStockTransfer.Data.IsAccepted = false;
            //checkForStockTransfer.Data.DateCompleted = DateTime.UtcNow;

        
            var updateResult = await _repositoryManager.StockTransfer.UpdateStockTransfer(checkForStockTransfer.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.RejectStockTransfer, RestaurantId = checkForStockTransfer.Data.RestaurantId, UserId = model.UserId, StockTransferId = checkForStockTransfer.Data.Id }, true); // stock control
                
            }


            return new ServiceResponseModel<GetStockTransferDto>()
            {
                Data = mapper.Map<GetStockTransferDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferDto>> Complete(string stockTransferId, string userId)
        {
            var checkForStockTransfer = await _repositoryManager.StockTransfer.GetStockTransfer(stockTransferId, true);

            if (checkForStockTransfer.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Transfer does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTransfer.Data.Status != StockTransferStatus.InTransit)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Stock Transfer Cannot Be Completed, Status Not Ready",
                    Status = ResponseStatus.NotFound
                };
            }

            //var receipt =  _repositoryManager.StockTransferReceipt.ListAllStockTransferReceipt(true)
            //.Where(c => c.StockTransferId == stockTransferId);

            var receipts = await _repositoryManager.StockTransferReceipt.GetByRequestId(stockTransferId, true);

            if (receipts.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetStockTransferDto>()
                {
                    Message = "Cannot complete stock transfer without a transfer receipt",
                    Status = ResponseStatus.NotFound
                };
            }
          
           
            checkForStockTransfer.Data.Status = StockTransferStatus.Completed;
            checkForStockTransfer.Data.IsAccepted = true;
            checkForStockTransfer.Data.DateCompleted = DateTime.UtcNow;

        
            var updateResult = await _repositoryManager.StockTransfer.UpdateStockTransfer(checkForStockTransfer.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.CompleteStockTransfer, RestaurantId = checkForStockTransfer.Data.RestaurantId, UserId = userId, StockTransferId = checkForStockTransfer.Data.Id }, true); // stock control
                
            }


            return new ServiceResponseModel<GetStockTransferDto>()
            {
                Data = mapper.Map<GetStockTransferDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        

        

         

        
    }
}
