using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;


namespace Service
{
    public class StockTransferReceiptService : IStockTransferReceiptService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICommsService _commsService;
        private readonly IItemStoreLocationService _itemStoreLocationService;
        private readonly IStockTransferService _stockTransferService;
        private readonly IMapper mapper;

        public StockTransferReceiptService(IRepositoryManager repositoryManager, ICommsService commsService, IItemStoreLocationService itemStoreLocationService, IStockTransferService stockTransferService, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _commsService = commsService;
            _itemStoreLocationService = itemStoreLocationService;
            _stockTransferService = stockTransferService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetStockTransferReceiptDto>> AddStockTransferReceipt(AddStockTransferReceiptDto stockTransferReceiptDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(stockTransferReceiptDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferReceiptDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            

            if (stockTransferReceiptDto.ReceiptType == ReceiptTypes.Internal.ToString())
            {
                var stocktr = await _repositoryManager.StockTransfer.GetStockTransfer(stockTransferReceiptDto.StockTransferId, trackChanges);
                if (stocktr.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockTransferReceiptDto>()
                    {
                        Message = "Stock Transfer Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (stocktr.Data.Status != StockTransferStatus.InTransit)
                {
                    return new ServiceResponseModel<GetStockTransferReceiptDto>()
                    {
                        Message = "You cannot create a stock transfer receipt on a non ready stock transfer",
                        Status = ResponseStatus.NotFound
                    };
                }


            }

            // var delLocation = await _repositoryManager.StoreLocation.GetStoreLocation(stockTransferReceiptDto.StoreLocationId, trackChanges);
            // if (delLocation.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetStockTransferReceiptDto>()
            //     {
            //         Message = "Desitination Store Location Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            // var origin = await _repositoryManager.StoreLocation.GetStoreLocation(stockTransferReceiptDto.OriginStoreLocationId, trackChanges);
            // if (origin.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetStockTransferReceiptDto> ()
            //     {
            //         Message = "Origin Store Location Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var receiver = await _repositoryManager.Staff.GetStaff(stockTransferReceiptDto.ReceivedById, trackChanges);

            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, stockTransferReceiptDto.RestaurantId, true);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("APPROVE_STOCK_TRANSFER_RECEIPT")))
            // {
            //     return new ServiceResponseModel<GetStockTransferReceiptDto>()
            //     {
            //         Message = "You are not authorized to approve stock transfer receipts",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            if (receiver.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferReceiptDto>()
                {
                    Message = "Received By Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            
            var StockTransferReceiptToAdd = new StockTransferReceipt()
            {
                RestaurantId = stockTransferReceiptDto.RestaurantId,
                StoreLocationId = stockTransferReceiptDto.StoreLocationId,
                StockTransferId = stockTransferReceiptDto.StockTransferId,
                ItemsReceived = stockTransferReceiptDto.ItemsReceived,
                ReceivedById = stockTransferReceiptDto.ReceivedById,
                OriginLocationId = stockTransferReceiptDto.SenderLocationId,
                ReceiptType = stockTransferReceiptDto.ReceiptType,

            };

            var itemRequestsToAdd = new List<ItemStockTransferReceipt>();

            foreach (var item in stockTransferReceiptDto.Items)
            {
                if (stockTransferReceiptDto.ReceiptType == ReceiptTypes.Internal.ToString())
                {
                    var items = await _repositoryManager.ItemStockTransfer.GetItemStockTransfer(item.ItemStockTransferId, trackChanges);
                    if (items.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetStockTransferReceiptDto>()
                        {
                            Message = "Item Stock Transfer does not exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                }    

                var qtyCheck =  await _repositoryManager.ItemStoreLocation.GetByItemId(stockTransferReceiptDto.SenderLocationId, item.ItemId, true);
                if (qtyCheck.Status == ResponseStatus.Success)
                {
                    if(qtyCheck.Data.AvailableQuantity <= item.ReceivedQuantity)
                    {
                        return new ServiceResponseModel<GetStockTransferReceiptDto>()
                            {
                                Message = "Received Quantity greater than Sender Location Available Quantity on item "+ qtyCheck.Data.Item.Name,
                                Status = ResponseStatus.Failed
                            };
                    }
                }

                itemRequestsToAdd.Add(new ItemStockTransferReceipt()
                {
                   ItemStockTransferId = item.ItemStockTransferId,
                   ItemId = item.ItemId,
                   ReceivedQuantity = item.ReceivedQuantity,
                   ExpiryDate = item.ExpiryDate,
                   BatchNo = item.BatchNo
                });
            }

            StockTransferReceiptToAdd.Items = itemRequestsToAdd; 
            StockTransferReceiptToAdd.ReceivedBy = receiver.Data.User;

            var count = _repositoryManager.StockTransferReceipt.ListAllStockTransferReceipt(trackChanges)
            .Where(c => c.RestaurantId == stockTransferReceiptDto.RestaurantId)
            .Count();


            StockTransferReceiptToAdd.STRId = $"STR-{restaurant.Data.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count)}";

            // var check = await _repositoryManager.StockTransferReceipt.GetStockTransferReceipt(StockTransferReceiptToAdd.Id, trackChanges);
            // if (check.Status == ResponseStatus.Success)
            // {
            //     StockTransferReceiptToAdd.Id = $"STR-{restaurant.Data.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count + 1)}";
            // }

            var createResult = await _repositoryManager.StockTransferReceipt
                .AddStockTransferReceipt(StockTransferReceiptToAdd, trackChanges);

            if (stockTransferReceiptDto.ItemsReceived && createResult.Status == ResponseStatus.Success)
            {
                await _stockTransferService.Complete(stockTransferReceiptDto.StockTransferId, stockTransferReceiptDto.ReceivedById);
            }

            var stockLogToAdd = new StockLog()
            {
                Activity = StockActions.CreateStockTransferReciept,
                UserId = StockTransferReceiptToAdd.ReceivedById,
                StockTransferReceiptId = StockTransferReceiptToAdd.Id,
                RestaurantId = StockTransferReceiptToAdd.RestaurantId
            };

            var createLog = await _repositoryManager.StockLog.AddStockLog(stockLogToAdd, trackChanges);

            // var emailReceivers =  _repositoryManager.Staff.ListAllStaff(trackChanges)
            // .Where(c => c.RestaurantId == stockTransferReceiptDto.RestaurantId)
            // .Where(c => c.RoleName == Roles.Admin || c.RoleName == Roles.InventoryManager || c.RoleName == Roles.SoftwareDev || c.RoleName == Roles.Manager);

            var staffs =  _repositoryManager.Staff.ListAllStaff(false)
            .Where(c => c.RestaurantId == stockTransferReceiptDto.RestaurantId & c.IsActive == true)
            .Where(c => c.RevenueCenterId == receiver.Data.RevenueCenterId)
            .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
            .ToList();

            var emailReceivers = new List<Staff>();

            foreach (var staff in staffs)
            {
                // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                    stockTransferReceiptDto.RestaurantId, false);

                if (getClaimsResult.Data.Any(c => c.Claim.Name == "APPROVE_STOCK_TRANSFER_RECEIPT"))
                {
                    emailReceivers.Add(staff);
                }


            }

            if (emailReceivers is not null)
            {
                foreach (var emailReceiver in emailReceivers)
                {
                    await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Hi {emailReceiver.FirstName}, \n\n" +
                                  $"The Stock Transfer {StockTransferReceiptToAdd.Id}, received by {createResult.Data.ReceivedBy.FirstName+" "+ createResult.Data.ReceivedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Transfer Receipt Notification",
                        ReciepeintAddress = emailReceiver.Email,
                        IsHtml = false
                    });
                }
            }

            if (stockTransferReceiptDto.Emails is not null)
            {
                foreach(var email in stockTransferReceiptDto.Emails)
                {
                    await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Good Day, \n\n" +
                                  $"The Stock Transfer Receipt {StockTransferReceiptToAdd.Id}, received by {createResult.Data.ReceivedBy.FirstName+" "+ createResult.Data.ReceivedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Transfer Receipt Notification",
                        ReciepeintAddress = email,
                        IsHtml = false
                    });
                }
            }

            return new ServiceResponseModel<GetStockTransferReceiptDto>()
            {
                Data = mapper.Map<GetStockTransferReceiptDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStockTransferReceiptDto>>> GetAllStockTransferReceiptsByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetStockTransferReceiptDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var StockTransferReceipt = await _repositoryManager.StockTransferReceipt
                .GetAllStockTransferReceiptsByRestaurant(model,restaurantId, false);

            return new ServiceResponseModel<List<GetStockTransferReceiptDto>>()
            {
                Data = mapper.Map<List<GetStockTransferReceiptDto>>(StockTransferReceipt.Data),
                Message = StockTransferReceipt.Message,
                Status = StockTransferReceipt.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetStockTransferReceiptDto>> GetStockTransferReceipt(string stockTransferReceiptId, bool trackChanges)
        {
            var result = await _repositoryManager.StockTransferReceipt.GetStockTransferReceipt(stockTransferReceiptId, trackChanges);

            return new ServiceResponseModel<GetStockTransferReceiptDto>()
            {
                Data = mapper.Map<GetStockTransferReceiptDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferReceiptDto>> GetBySTRId(string sTRId, bool trackChanges)
        {
            var result = await _repositoryManager.StockTransferReceipt.GetBySTRId(sTRId, trackChanges);

            return new ServiceResponseModel<GetStockTransferReceiptDto>()
            {
                Data = mapper.Map<GetStockTransferReceiptDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<string>> GenId(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);

            var count = _repositoryManager.StockTransferReceipt.ListAllStockTransferReceipt(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Count();

            var str = $"STR-{restaurant.Data.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count)}";


            return new ServiceResponseModel<string>()
            {
                Data = str,
                Message = "success",
                Status = restaurant.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferReceiptDto>> ToggleStockTransferReceipt(string stockTransferReceiptId)
        {
            var checkForStockTransferReceipt = await _repositoryManager.StockTransferReceipt.GetStockTransferReceipt(stockTransferReceiptId, true);

            if (checkForStockTransferReceipt.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferReceiptDto>()
                {
                    Message = "Stock transfer receipt not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockTransferReceipt.Data.IsActive = !checkForStockTransferReceipt.Data.IsActive;
            var updateResult = await _repositoryManager.StockTransferReceipt.UpdateStockTransferReceipt(checkForStockTransferReceipt.Data, true);

            return new ServiceResponseModel<GetStockTransferReceiptDto>()
            {
                Data = mapper.Map<GetStockTransferReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferReceiptDto>> UpdateStockTransferReceipt(string stockTransferReceiptId, UpdateStockTransferReceiptDto model)
        {
            var checkForStockTransferReceipt = await _repositoryManager.StockTransferReceipt.GetStockTransferReceipt(stockTransferReceiptId, true);

            if (checkForStockTransferReceipt.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferReceiptDto>()
                {
                    Message = "Stock Transfer Receipt does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockTransferReceipt.Data.ItemsReceived = model.ItemsReceived;
            checkForStockTransferReceipt.Data.Reference = model.Reference;
            

            var itemRequestsToAdd = new List<ItemStockTransferReceipt>();

            foreach (var item in model.Items)
            {

                var itemReceipt = await _repositoryManager.ItemStockTransferReceipt.GetItemStockTransferReceipt(item.Id, true);
                if (itemReceipt.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockTransferReceiptDto>()
                    {
                        Message = "Item Receipt Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemReceipt.Data.ReceivedQuantity = item.ReceivedQuantity;
                itemReceipt.Data.ExpiryDate = item.ExpiryDate;
                itemReceipt.Data.BatchNo = item.BatchNo;


                itemRequestsToAdd.Add(itemReceipt.Data);
            }

            await _repositoryManager.ItemStockTransferReceipt.UpdateItemStockTransferReceipts(itemRequestsToAdd);

            //checkForStockTransferReceipt.Data.Items = itemRequestsToAdd;
        
            var updateResult = await _repositoryManager.StockTransferReceipt.UpdateStockTransferReceipt(checkForStockTransferReceipt.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.UpdateStockTransferReciept, RestaurantId = checkForStockTransferReceipt.Data.RestaurantId, UserId = model.UserId, StockTransferReceiptId = checkForStockTransferReceipt.Data.Id }, true); 
                
            }


            return new ServiceResponseModel<GetStockTransferReceiptDto>()
            {
                Data = mapper.Map<GetStockTransferReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferReceiptDto>> AcceptStockTransferReceipt(string stockTransferReceiptId, AcceptStockTransferReceiptDto model)
        {
            var checkForStockTransferReceipt = await _repositoryManager.StockTransferReceipt.GetStockTransferReceipt(stockTransferReceiptId, true);

            if (checkForStockTransferReceipt.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferReceiptDto>()
                {
                    Message = "Stock Transfer Receipt does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockTransferReceipt.Data.Status != StockReceiptStatus.Pending)
            {
               return new ServiceResponseModel<GetStockTransferReceiptDto>()
               {
                   Message = "Only Pending Stock Transfer Receipt Can Be Accepted",
                   Status = ResponseStatus.NotFound
               };
            }

            var receiver = await _repositoryManager.Staff.GetStaff(model.ApprovedById, true);


            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, checkForStockTransferReceipt.Data.RestaurantId, true);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("APPROVE_STOCK_TRANSFER_RECEIPT")))
            // {
            //     return new ServiceResponseModel<GetStockTransferReceiptDto>()
            //     {
            //         Message = "You are not authorized to approve stock transfer receipts",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            checkForStockTransferReceipt.Data.Status = StockReceiptStatus.Completed;
            checkForStockTransferReceipt.Data.DateCompleted = DateTime.UtcNow;
            checkForStockTransferReceipt.Data.ApprovedById = model.ApprovedById;
            
            var movementLog = new List<StockMovementLog>();
            //Stock Reconciliation
            foreach(var item in checkForStockTransferReceipt.Data.Items)
            { 
                double avquantity = 0;
                if (checkForStockTransferReceipt.Data.ReceiptType == ReceiptTypes.External.ToString())
                {

                    var stockItem = await _repositoryManager.ItemStoreLocation.GetByItemId(checkForStockTransferReceipt.Data.OriginLocationId, item.ItemId, true);
                    if (stockItem.Status == ResponseStatus.Success)
                    {
                        var quantityBalance = item.ReceivedQuantity;
                        var remainder = stockItem.Data.AvailableQuantity - quantityBalance;
                        if ( remainder < stockItem.Data.ThresholdQuantity)
                        {
                            return new ServiceResponseModel<GetStockTransferReceiptDto>()
                            {
                                Message = $"The item {item.Item.Name} requested is not sufficient for a transfer with only {stockItem.Data.AvailableQuantity} available, and {item.ReceivedQuantity} requested",
                                Status = ResponseStatus.Failed
                            };
                        }

                        movementLog.Add(new StockMovementLog(item.ItemId, item.ReceivedQuantity, StockMovement.Remove, item.Item.InventoryUOMId, stockItem.Data.StoreLocationId, stockItem.Data.RestaurantId, "Stock Transfer", stockItem.Data.AvailableQuantity, 0, null, true));
                    }

                    var itemStoreLocation = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                    .FirstOrDefaultAsync(c => c.StoreLocationId == checkForStockTransferReceipt.Data.StoreLocationId && c.ItemId == item.ItemId);
                    if (itemStoreLocation is not null)
                    {
                        avquantity = itemStoreLocation.AvailableQuantity;
                    }

                     var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.Item.InventoryUOMId, item.Item.UnitOfMeasurementId, true)
                                .FirstOrDefault(c => c.UnitOfMeasurementId == item.Item.InventoryUOMId && c.UnitTwoId == item.Item.UnitOfMeasurementId) ;
                                if (relationship is null)
                                {
                                    return new ServiceResponseModel<GetStockTransferReceiptDto>()
                                        {
                                            Message = $"You have not created a relationship for your unit of measure {item.Item.InventoryUOM.Name} on item {item.Item.Name} ",
                                            Status = ResponseStatus.NotFound
                                        };

                                };

                
                    // var origin =   _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.Item.InventoryUOMId, item.Item.UnitOfMeasurementId, true)
                    //             .FirstOrDefault(c => c.UnitOfMeasurementId == item.Item.InventoryUOMId && c.UnitTwoId == stockItem.Data.UnitOfMeasurementId) ;
                    //             if (origin is null)
                    //             {
                    //                 return new ServiceResponseModel<GetStockTransferReceiptDto>()
                    //                     {
                    //                         Message = $"You have not created a relationship for your unit of measure {item.Item.InventoryUOM.Name} on item {item.Item.Name} ",
                    //                         Status = ResponseStatus.NotFound
                    //                     };

                    //             };

                    await _itemStoreLocationService.CreateItemInLocation(item.ItemId, item.ReceivedQuantity, item.Item.InventoryUOMId, relationship.Id, checkForStockTransferReceipt.Data.StoreLocationId,checkForStockTransferReceipt.Data.RestaurantId, true);

                    var location = await _repositoryManager.StoreLocation.GetStoreLocation(checkForStockTransferReceipt.Data.StoreLocationId, true);
                    if(location.Data.IsWarehouse == true)
                    {
                        var inventoryShiftIn = new InventoryShift ()
                        {
                            Activity = StockActions.StockAddition,
                            Reason = $"Stock Addition from Warehouse through Transfer Receipt {checkForStockTransferReceipt.Data.Id}",
                            RestaurantId = checkForStockTransferReceipt.Data.RestaurantId,
                            ItemId = item.ItemId,
                            UnitOfMeasurementId =  item.Item.UnitOfMeasurementId,
                            OpeningQuantity = avquantity,
                            Purchase = 0,
                            Received = item.ReceivedQuantity,
                            ClosingExpected = item.ReceivedQuantity + avquantity,
                            StoreLocationId = checkForStockTransferReceipt.Data.StoreLocationId,
                            TransferIn = 0,
                            TransferOut = 0,
                            QuantitySold = 0,
                        };

                        await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShiftIn, true);

                    }
                    else
                    {
                        var inventoryShiftIn = new InventoryShift ()
                        {
                            Activity = StockActions.StockAddition,
                            Reason = $"Stock Addition through Transfer Receipt {checkForStockTransferReceipt.Data.Id}",
                            RestaurantId = checkForStockTransferReceipt.Data.RestaurantId,
                            ItemId = item.ItemId,
                            UnitOfMeasurementId =  item.Item.UnitOfMeasurementId,
                            OpeningQuantity = avquantity,
                            Purchase = 0,
                            Received = 0,
                            ClosingExpected = item.ReceivedQuantity + avquantity,
                            StoreLocationId = checkForStockTransferReceipt.Data.StoreLocationId,
                            TransferIn = item.ReceivedQuantity,
                            TransferOut = 0,
                            QuantitySold = 0,
                        };

                        await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShiftIn, true);

                        var foodCost = new FoodCost ()
                        {
                            Activity = StockActions.StockAddition,
                            Reason = $"Stock Addition through Transfer Receipt {checkForStockTransferReceipt.Data.Id}",
                            RestaurantId = checkForStockTransferReceipt.Data.RestaurantId,
                            ItemId = item.ItemId,
                            UnitOfMeasurementId =  item.Item.UnitOfMeasurementId,
                            OpeningQuantity = avquantity,
                            ClosingExpected = item.ReceivedQuantity + avquantity,
                            StoreLocationId = checkForStockTransferReceipt.Data.StoreLocationId,
                            TransferIn = item.ReceivedQuantity ,
                            TransferOut = 0,
                            QuantitySold = 0,
                            PricePerItem = (double)item.Item.SellingPrice,
                            PricePerUnit = (double)item.Item.CostPrice,
                            ActualCost = item.Item.CostPrice,
                        };

                        await _repositoryManager.FoodCost.AddFoodCost(foodCost, true);
                    }
                

                    var deductLog = new DeductionLog ()
                        { 
                            Activity = StockActions.StockAddition,
                            RestaurantId = checkForStockTransferReceipt.Data.RestaurantId,
                            ItemId = item.ItemId,
                            QuantityAdded = item.ReceivedQuantity,
                            QuantityDeducted = 0,
                            Reason = $"Stock Addition through Transfer Receipt {checkForStockTransferReceipt.Data.Id}",
                            OpeningQuantity = avquantity,
                            ClosingQuantity = item.ReceivedQuantity + avquantity,
                            UnitOfMeasurementId = item.Item.UnitOfMeasurementId,
                            StoreLocationId = checkForStockTransferReceipt.Data.StoreLocationId,
                            OriginLocationId = checkForStockTransferReceipt.Data.OriginLocationId
                        };

                        await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);

                }
                else
                {

                    var stockItem = await _repositoryManager.ItemStoreLocation.GetByItemId(checkForStockTransferReceipt.Data.StockTransfer.OriginatingTransferRequestId, item.ItemStockTransfer.ItemId, true);
                    if (stockItem.Status == ResponseStatus.Success)
                    {
                        var quantityBalance = item.ReceivedQuantity;
                        var remainder = stockItem.Data.AvailableQuantity - quantityBalance;
                        if ( remainder < stockItem.Data.ThresholdQuantity)
                        {
                            return new ServiceResponseModel<GetStockTransferReceiptDto>()
                            {
                                Message = $"The item {item.ItemStockTransfer.Item.Name} requested is not sufficient for a transfer with only {stockItem.Data.AvailableQuantity} available, and {item.ReceivedQuantity} requested",
                                Status = ResponseStatus.Failed
                            };
                        }

                        movementLog.Add(new StockMovementLog(item.ItemStockTransfer.ItemId, item.ReceivedQuantity, StockMovement.Remove, item.ItemStockTransfer.Item.InventoryUOMId, stockItem.Data.StoreLocationId, stockItem.Data.RestaurantId, "Stock Transfer", stockItem.Data.AvailableQuantity, 0, null, false));
                    }

                    var itemStoreLocation = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                    .FirstOrDefaultAsync(c => c.StoreLocationId == checkForStockTransferReceipt.Data.StockTransfer.DestinationTransferRequestId && c.ItemId == item.ItemStockTransfer.ItemId);
                    if (itemStoreLocation is not null)
                    {
                        avquantity = itemStoreLocation.AvailableQuantity;
                    }
                    
                    await _itemStoreLocationService.CreateItemInLocation(item.ItemStockTransfer.ItemId, item.ReceivedQuantity, item.ItemStockTransfer.UnitOfMeasurementId, item.ItemStockTransfer.UnitOfMeasurementRelationshipId, checkForStockTransferReceipt.Data.StockTransfer.DestinationTransferRequestId,checkForStockTransferReceipt.Data.RestaurantId, true);

                    var location = await _repositoryManager.StoreLocation.GetStoreLocation(checkForStockTransferReceipt.Data.StockTransfer.DestinationTransferRequestId, true);
                    if(location.Data.IsWarehouse == true)
                    {
                        var inventoryShiftIn = new InventoryShift ()
                        {
                            Activity = StockActions.StockAddition,
                            Reason = $"Stock Addition from Warehouse through Transfer Receipt {checkForStockTransferReceipt.Data.Id}",
                            RestaurantId = checkForStockTransferReceipt.Data.RestaurantId,
                            ItemId = item.ItemStockTransfer.ItemId,
                            UnitOfMeasurementId =  item.ItemStockTransfer.UnitOfMeasurementId,
                            OpeningQuantity = avquantity,
                            Purchase = 0,
                            Received = item.ReceivedQuantity,
                            ClosingExpected = item.ReceivedQuantity + avquantity,
                            StoreLocationId = checkForStockTransferReceipt.Data.StockTransfer.DestinationTransferRequestId,
                            TransferIn = 0,
                            TransferOut = 0,
                            QuantitySold = 0,
                        };

                        await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShiftIn, true);

                    }
                    else
                    {
                        var inventoryShiftIn = new InventoryShift ()
                        {
                            Activity = StockActions.StockAddition,
                            Reason = $"Stock Addition through Transfer Receipt {checkForStockTransferReceipt.Data.Id}",
                            RestaurantId = checkForStockTransferReceipt.Data.RestaurantId,
                            ItemId = item.ItemStockTransfer.ItemId,
                            UnitOfMeasurementId =  item.ItemStockTransfer.UnitOfMeasurementId,
                            OpeningQuantity = avquantity,
                            Purchase = 0,
                            Received = 0,
                            ClosingExpected = item.ReceivedQuantity + avquantity,
                            StoreLocationId = checkForStockTransferReceipt.Data.StockTransfer.DestinationTransferRequestId,
                            TransferIn = item.ReceivedQuantity,
                            TransferOut = 0,
                            QuantitySold = 0,
                        };

                        await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShiftIn, true);

                        var foodCost = new FoodCost ()
                        {
                            Activity = StockActions.StockAddition,
                            Reason = $"Stock Addition through Transfer Receipt {checkForStockTransferReceipt.Data.Id}",
                            RestaurantId = checkForStockTransferReceipt.Data.RestaurantId,
                            ItemId = item.ItemStockTransfer.ItemId,
                            UnitOfMeasurementId =  item.ItemStockTransfer.UnitOfMeasurementId,
                            OpeningQuantity = avquantity,
                            ClosingExpected = item.ReceivedQuantity + avquantity,
                            StoreLocationId = checkForStockTransferReceipt.Data.StockTransfer.DestinationTransferRequestId,
                            TransferIn = item.ReceivedQuantity ,
                            TransferOut = 0,
                            QuantitySold = 0,
                            PricePerItem = (double)item.ItemStockTransfer.Item.SellingPrice,
                            PricePerUnit = (double)item.ItemStockTransfer.Item.CostPrice,
                            ActualCost = item.ItemStockTransfer.Item.CostPrice,
                        };

                        await _repositoryManager.FoodCost.AddFoodCost(foodCost, true);
                    }
                

                    var deductLog = new DeductionLog ()
                        { 
                            Activity = StockActions.StockAddition,
                            RestaurantId = checkForStockTransferReceipt.Data.RestaurantId,
                            ItemId = item.ItemStockTransfer.ItemId,
                            QuantityAdded = item.ReceivedQuantity,
                            QuantityDeducted = 0,
                            Reason = $"Stock Addition through Transfer Receipt {checkForStockTransferReceipt.Data.Id}",
                            OpeningQuantity = avquantity,
                            ClosingQuantity = item.ReceivedQuantity + avquantity,
                            UnitOfMeasurementId = item.ItemStockTransfer.UnitOfMeasurementRelationship.UnitOfMeasurementId,
                            StoreLocationId = checkForStockTransferReceipt.Data.StockTransfer.DestinationTransferRequestId,
                            OriginLocationId = checkForStockTransferReceipt.Data.StockTransfer.OriginatingTransferRequestId
                        };

                        await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);

                }


            }
        
            var updateResult = await _repositoryManager.StockTransferReceipt.UpdateStockTransferReceipt(checkForStockTransferReceipt.Data, true);

            return new ServiceResponseModel<GetStockTransferReceiptDto>()
            {
                Data = mapper.Map<GetStockTransferReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockTransferReceiptDto>> RejectStockTransferReceipt(string stockTransferReceiptId, RejectStockTransferDto model)
        {
            var checkForStockTransferReceipt = await _repositoryManager.StockTransferReceipt.GetStockTransferReceipt(stockTransferReceiptId, true);

            if (checkForStockTransferReceipt.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockTransferReceiptDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var receiver = await _repositoryManager.Staff.GetStaff(model.UserId, true);


            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, checkForStockTransferReceipt.Data.RestaurantId, true);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("APPROVE_STOCK_TRANSFER_RECEIPT")))
            // {
            //     return new ServiceResponseModel<GetStockTransferReceiptDto>()
            //     {
            //         Message = "You are not authorized to reject stock transfer receipts",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            if (checkForStockTransferReceipt.Data.Status != StockReceiptStatus.Pending)
            {
                return new ServiceResponseModel<GetStockTransferReceiptDto>()
                {
                    Message = "Only Pending Stock Transfer Receipt Can Be Rejected",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForStockTransferReceipt.Data.Status = StockReceiptStatus.Rejected;
            checkForStockTransferReceipt.Data.Reference = model.Reference;
            checkForStockTransferReceipt.Data.DateRejected = DateTime.UtcNow;
            checkForStockTransferReceipt.Data.RejectReason = model.RejectReason;
            checkForStockTransferReceipt.Data.RejectedById = model.UserId;
        
            var updateResult = await _repositoryManager.StockTransferReceipt.UpdateStockTransferReceipt(checkForStockTransferReceipt.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.RejectStockTransferReciept, RestaurantId = checkForStockTransferReceipt.Data.RestaurantId, UserId = model.UserId, StockTransferReceiptId = checkForStockTransferReceipt.Data.Id }, true);

            return new ServiceResponseModel<GetStockTransferReceiptDto>()
            {
                Data = mapper.Map<GetStockTransferReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }


        

        
    }
}
