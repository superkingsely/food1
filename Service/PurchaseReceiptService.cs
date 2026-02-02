using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Service
{
    public class PurchaseReceiptService : IPurchaseReceiptService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICommsService _commsService;
        
        private readonly IMapper mapper;

        public PurchaseReceiptService(IRepositoryManager repositoryManager, ICommsService commsService, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _commsService = commsService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetPurchaseReceiptDto>> AddPurchaseReceipt(CreatePurchaseReceiptDto purchaseReceiptDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(purchaseReceiptDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if(purchaseReceiptDto.ReceiptType == ReceiptTypes.Internal.ToString())
            {

                var purchaseOrder = await _repositoryManager.PurchaseOrder.GetPurchaseOrder(purchaseReceiptDto.PurchaseOrderId, trackChanges);
                if (purchaseOrder.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetPurchaseReceiptDto>()
                    {
                        Message = "Purchase Order Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (purchaseOrder.Data.Status != PurchaseOrderStatus.Completed)
                {
                    return new ServiceResponseModel<GetPurchaseReceiptDto>()
                    {
                        Message = "You cannot create a stock receipt on an incomplete purchase order",
                        Status = ResponseStatus.NotFound
                    };
                }

            }

            

            var receiver = await _repositoryManager.Staff.GetStaff(purchaseReceiptDto.ReceivedById, trackChanges);


            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, purchaseReceiptDto.RestaurantId, trackChanges);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("CREATE_STOCK_RECEIPT")))
            // {
            //     return new ServiceResponseModel<GetPurchaseReceiptDto>()
            //     {
            //         Message = "You are not authorized to create stock receipts",
            //         Status = ResponseStatus.NotFound
            //     };
            // }
            
            var purchaseReceiptToAdd = new PurchaseReceipt()
            {
                ReceivedById = purchaseReceiptDto.ReceivedById,
                RestaurantId = purchaseReceiptDto.RestaurantId,
                PurchaseOrderId = purchaseReceiptDto.PurchaseOrderId,
                DeliveryLocationId = purchaseReceiptDto.DeliveryLocationId,
                VendorId = purchaseReceiptDto.VendorId,
                InvoiceDate = purchaseReceiptDto.InvoiceDate,
                ItemsReceived = purchaseReceiptDto.ItemsReceived,
                TaxInclusive = purchaseReceiptDto.TaxInclusive,
                Total = purchaseReceiptDto.Total,
                Reference = purchaseReceiptDto.Reference,
                VendorReceipt = purchaseReceiptDto.VendorReceipt,
                ReceiptType = purchaseReceiptDto.ReceiptType,
                ImageUrl = purchaseReceiptDto.ImageUrl,
                Pdf = purchaseReceiptDto.Pdf,
                Status = StockReceiptStatus.Pending.ToString()
                
               
            };

            var itemsToAdd = new List<ItemPurchaseReceipt>();
            var itemId = "";
            var uom = "";

            foreach (var item in purchaseReceiptDto.Items)
            {
                if(purchaseReceiptDto.ReceiptType == ReceiptTypes.External.ToString())
                {

                    var itemCheck = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);
                    if (itemCheck.Status != ResponseStatus.Success)
                    {
                            return new ServiceResponseModel<GetPurchaseReceiptDto>()
                            {
                                Message = "Item Not Found",
                                Status = ResponseStatus.NotFound
                            };
                    }

                    itemId = itemCheck.Data.Id;
                    uom = item.UnitOfMeasurementId;
                }
                else 
                {
                    var purchaseRequest = await _repositoryManager.ItemPurchaseRequest.GetItemPurchaseRequest(item.ItemPurchaseRequestId, trackChanges);
                    if(purchaseRequest.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetPurchaseReceiptDto>()
                        {
                            Message = "Item Purchase Request Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemId = purchaseRequest.Data.ItemRequest.ItemId;
                    uom = purchaseRequest.Data.UnitOfMeasurementId;

                }

               
                itemsToAdd.Add(new ItemPurchaseReceipt()
                {
                    ItemPurchaseRequestId = item.ItemPurchaseRequestId,
                    ItemId = itemId,
                    UnitOfMeasurementId = uom,
                    ReceivedQuantity = item.ReceivedQuantity,
                    PriceQty = item.PriceQty,
                    Description = item.Description,
                    Quantity = item.Quantity,
                    Tax = item.Tax,
                    UnitPrice = item.UnitPrice,
                    SubTotal = item.SubTotal,
                    Total = item.Total,
                    ExpiryDate = item.ExpiryDate,
                    BatchNo = item.BatchNo

                });

            }

            purchaseReceiptToAdd.Items = itemsToAdd;
            purchaseReceiptToAdd.ReceivedBy = receiver.Data.User;

            var count =  _repositoryManager.PurchaseReceipt.ListAllPurchaseReceipt(true)
                            .Where(c => c.RestaurantId == purchaseReceiptDto.RestaurantId)
                            .Count();

                        purchaseReceiptToAdd.Id = $"PR-{restaurant.Data.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count)}";



            var createResult = await _repositoryManager.PurchaseReceipt
                .AddPurchaseReceipt(purchaseReceiptToAdd, trackChanges);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.CreatePurchaseReceipt, RestaurantId = purchaseReceiptDto.RestaurantId, UserId = purchaseReceiptDto.ReceivedById, PurchaseReceiptId = purchaseReceiptToAdd.Id}, true);

            var staffs =  _repositoryManager.Staff.ListAllStaff(false)
            .Where(c => c.RestaurantId == purchaseReceiptDto.RestaurantId & c.IsActive == true)
            .Where(c => c.RevenueCenterId == receiver.Data.RevenueCenterId)
            .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
            .ToList();

            var emailReceivers = new List<Staff>();

            foreach (var staff in staffs)
            {
                // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                    purchaseReceiptDto.RestaurantId, false);

                if (getClaimsResult.Data.Any(c => c.Claim.Name == "APPROVE_STOCK_RECEIPT"))
                {
                    emailReceivers.Add(staff);
                }


            }

            // var emailReceivers =  _repositoryManager.Staff.ListAllStaff(trackChanges)
            // .Where(c => c.RestaurantId == purchaseReceiptDto.RestaurantId)
            // .Where(c => c.RoleName == Roles.Admin || c.RoleName == Roles.InventoryManager || c.RoleName == Roles.SoftwareDev);

            if (emailReceivers is not null)
            {
                foreach (var emailReceiver in emailReceivers)
                {
                    await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Hi {emailReceiver.FirstName}, \n\n" +
                                  $"The Stock Receipt {purchaseReceiptToAdd.Id}, received by {createResult.Data.ReceivedBy.FirstName+" "+ createResult.Data.ReceivedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Receipt Notification",
                        ReciepeintAddress = emailReceiver.Email,
                        IsHtml = false
                    });
                }
            }

            if (purchaseReceiptDto.Emails is not null)
            {
                foreach(var recipi in purchaseReceiptDto.Emails)
                {
                    await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Good Day, \n\n" +
                                  $"The Stock Receipt {purchaseReceiptToAdd.Id}, received by {createResult.Data.ReceivedBy.FirstName+" "+ createResult.Data.ReceivedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Receipt Notification",
                        ReciepeintAddress = recipi,
                        IsHtml = false
                    });

                }
            }

            if(purchaseReceiptDto.ReceiptType == ReceiptTypes.External.ToString())
            {
                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                {
                    //Data = mapper.Map<GetPurchaseReceiptDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };
            }

            return new ServiceResponseModel<GetPurchaseReceiptDto>()
            {
                Data = mapper.Map<GetPurchaseReceiptDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPurchaseReceiptDto>>> GetAllPurchaseReceipt(DateFilter model,string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetPurchaseReceiptDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var purchaseReceipt = await _repositoryManager.PurchaseReceipt
                .GetAllPurchaseReceiptsByRestaurant(model, restaurantId, false);

            return new ServiceResponseModel<List<GetPurchaseReceiptDto>>()
            {
                Data = mapper.Map<List<GetPurchaseReceiptDto>>(purchaseReceipt.Data),
                Message = purchaseReceipt.Message,
                Status = purchaseReceipt.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPurchaseReceiptDto>>> GetAllPurchaseReceiptByVendor(DateFilter model,string restaurantId, string vendorId, string storeLocationId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetPurchaseReceiptDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var purchaseReceipt = await _repositoryManager.PurchaseReceipt
                .GetAllPurchaseReceiptsByVendor(model, restaurantId, vendorId, storeLocationId, false);

            return new ServiceResponseModel<List<GetPurchaseReceiptDto>>()
            {
                Data = mapper.Map<List<GetPurchaseReceiptDto>>(purchaseReceipt.Data),
                Message = purchaseReceipt.Message,
                Status = purchaseReceipt.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseReceiptDto>> GetPurchaseReceipt(string purchaseReceiptId, bool trackChanges)
        {
            var result = await _repositoryManager.PurchaseReceipt.GetPurchaseReceipt(purchaseReceiptId, trackChanges);

            return new ServiceResponseModel<GetPurchaseReceiptDto>()
            {
                Data = mapper.Map<GetPurchaseReceiptDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseReceiptDto>> TogglePurchaseReceipt(string purchaseReceiptId)
        {
            var checkForPurchaseReceipt = await _repositoryManager.PurchaseReceipt.GetPurchaseReceipt(purchaseReceiptId, true);

            if (checkForPurchaseReceipt.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                {
                    Message = "PurchaseReceipt not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForPurchaseReceipt.Data.IsActive = !checkForPurchaseReceipt.Data.IsActive;
            var updateResult = await _repositoryManager.PurchaseReceipt.UpdatePurchaseReceipt(checkForPurchaseReceipt.Data, true);

            return new ServiceResponseModel<GetPurchaseReceiptDto>()
            {
                Data = mapper.Map<GetPurchaseReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseReceiptDto>> UpdatePurchaseReceipt(string purchaseReceiptId, UpdatePurchaseReceiptDto model)
        {
            var checkForPurchaseReceipt = await _repositoryManager.PurchaseReceipt.GetPurchaseReceipt(purchaseReceiptId, true);

                if (checkForPurchaseReceipt.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetPurchaseReceiptDto>()
                    {
                        Message = "PurchaseReceipt does not exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (checkForPurchaseReceipt.Data.Status == StockReceiptStatus.Completed.ToString())
                {
                    return new ServiceResponseModel<GetPurchaseReceiptDto>()
                    {
                        Message = "You cannot edit a completed stock receipt",
                        Status = ResponseStatus.Failed
                    };
                }

          
            //checkForPurchaseReceipt.Data.Amount = model.Amount;
            checkForPurchaseReceipt.Data.ImageUrl = model.ImageUrl;
            checkForPurchaseReceipt.Data.Pdf = model.Pdf;
            checkForPurchaseReceipt.Data.InvoiceDate = model.InvoiceDate;
            checkForPurchaseReceipt.Data.ItemsReceived = model.ItemsReceived;
            checkForPurchaseReceipt.Data.TaxInclusive = model.TaxInclusive;
            //checkForPurchaseReceipt.Data.Reference = model.Reference;
            checkForPurchaseReceipt.Data.Total = model.Total;
            checkForPurchaseReceipt.Data.VendorId = model.VendorId;

            //var toUpdate = new List<ItemPurchaseReceipt>();
            var del = await _repositoryManager.ItemPurchaseReceipt.RemoveItemPurchaseReceipts(checkForPurchaseReceipt.Data.Items);
            var itemsToAdd = new List<ItemPurchaseReceipt>();

            var itemId = "";
            var uom = "";

            foreach (var item in model.Items)
            {
                if(checkForPurchaseReceipt.Data.ReceiptType == ReceiptTypes.External.ToString())
                {

                    var itemCheck = await _repositoryManager.Item.GetItem(item.ItemId, true);
                    if (itemCheck.Status != ResponseStatus.Success)
                    {
                            return new ServiceResponseModel<GetPurchaseReceiptDto>()
                            {
                                Message = "Item Not Found",
                                Status = ResponseStatus.NotFound
                            };
                    }

                    itemId = itemCheck.Data.Id;
                    uom = item.UnitOfMeasurementId;

                    itemsToAdd.Add(new ItemPurchaseReceipt()
                    {
                        ItemPurchaseRequestId = null,
                        ItemId = itemId,
                        UnitOfMeasurementId = uom,
                        ReceivedQuantity = item.ReceivedQuantity,
                        PriceQty = item.PriceQty,
                        Description = item.Description,
                        Quantity = item.Quantity,
                        Tax = item.Tax,
                        UnitPrice = item.UnitPrice,
                        SubTotal = item.SubTotal,
                        Total = item.Total,
                        ExpiryDate = item.ExpiryDate,
                        BatchNo = item.BatchNo

                    });
                }
                else 
                {
                    var purchaseRequest = await _repositoryManager.ItemPurchaseRequest.GetItemPurchaseRequest(item.ItemPurchaseRequestId, true);
                    if(purchaseRequest.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetPurchaseReceiptDto>()
                        {
                            Message = "Item Purchase Request Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemId = purchaseRequest.Data.ItemRequest.ItemId;
                    uom = purchaseRequest.Data.UnitOfMeasurementId;

                    itemsToAdd.Add(new ItemPurchaseReceipt()
                    {
                        ItemPurchaseRequestId = item.ItemPurchaseRequestId,
                        ItemId = itemId,
                        UnitOfMeasurementId = uom,
                        ReceivedQuantity = item.ReceivedQuantity,
                        Description = item.Description,
                        Quantity = item.Quantity,
                        Tax = item.Tax,
                        UnitPrice = item.UnitPrice,
                        SubTotal = item.SubTotal,
                        Total = item.Total,
                        ExpiryDate = item.ExpiryDate,
                        BatchNo = item.BatchNo
                    
                    });

                }
            }

            checkForPurchaseReceipt.Data.Items = itemsToAdd;
            checkForPurchaseReceipt.Data.Status = StockReceiptStatus.Pending.ToString();


            // foreach (var item in model.Items)
            // {
            //     var check = await _repositoryManager.ItemPurchaseReceipt.GetItemPurchaseReceipt(item.ItemId, true);
            //     if (check.Status != ResponseStatus.Success)
            //     {
            //         return new ServiceResponseModel<GetPurchaseReceiptDto>()
            //         {
            //             Message = "Item Purchase Receipt does not exist",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }

            //     check.Data.ReceivedQuantity = item.ReceivedQuantity;
            //     check.Data.Description = item.Description;
            //     check.Data.Quantity = item.Quantity;
            //     check.Data.UnitPrice = item.UnitPrice;
            //     check.Data.Tax = item.Tax;
            //     check.Data.SubTotal = item.SubTotal;
            //     check.Data.Total = item.Total;
            //     check.Data.BatchNo = item.BatchNo;
            //     check.Data.ExpiryDate = item.ExpiryDate;
            //     check.Data.UnitOfMeasurementId = item.UnitOfMeasurementId;

            //     toUpdate.Add(check.Data);


            // }

            var updateResult = await _repositoryManager.PurchaseReceipt.UpdatePurchaseReceipt(checkForPurchaseReceipt.Data, true);
            // if (updateResult.Status == ResponseStatus.Success)
            // {

            //     var up = await _repositoryManager.ItemPurchaseReceipt.UpdateItems(toUpdate, true);

            //     if (up.Status != ResponseStatus.Success)
            //     {
            //         return new ServiceResponseModel<GetPurchaseReceiptDto>()
            //         {
            //             Message = up.Message,
            //             Status = ResponseStatus.Failed
            //         };
            //     }

            // }


            return new ServiceResponseModel<GetPurchaseReceiptDto>()
            {
                Data = mapper.Map<GetPurchaseReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseReceiptDto>> UpdateReceiptImage(string purchaseReceiptId, UpdateReceiptImageDto model)
        {
            var checkForPurchaseReceipt = await _repositoryManager.PurchaseReceipt.GetPurchaseReceipt(purchaseReceiptId, true);

            if (checkForPurchaseReceipt.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                {
                    Message = "PurchaseReceipt does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
          
            
            checkForPurchaseReceipt.Data.ImageUrl = model.ImageUrl;

            var toUpdate = new List<ItemPurchaseReceipt>();

            
        
            var updateResult = await _repositoryManager.PurchaseReceipt.UpdatePurchaseReceipt(checkForPurchaseReceipt.Data, true);


            return new ServiceResponseModel<GetPurchaseReceiptDto>()
            {
                Data = mapper.Map<GetPurchaseReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseReceiptDto>> ApprovePurchaseReceipt(string PurchaseReceiptId, ApprovePurchaseReceipt model)
        {
            var checkForPurchaseReceipt = await _repositoryManager.PurchaseReceipt.GetPurchaseReceipt(PurchaseReceiptId, true);

            if (checkForPurchaseReceipt.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                {
                    Message = "Stock Receipt does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (model.ApprovedById == checkForPurchaseReceipt.Data.ReceivedById)
            {

                var staff = await _repositoryManager.Staff.GetStaff(model.ApprovedById, true);
                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.Data.RoleId, checkForPurchaseReceipt.Data.RestaurantId, false);

                if (!getClaimsResult.Data.Any(c => c.Claim.Name == "CAN_APPROVE_OWN_RECEIPT"))
                {
                    return new ServiceResponseModel<GetPurchaseReceiptDto>()
                    {
                        Message = "You Do Not Have Access To Approve Your Own Stock Receipt",
                        Status = ResponseStatus.Failed
                    };
                }
            }


            if (checkForPurchaseReceipt.Data.Status != StockReceiptStatus.Pending.ToString())
            {
                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                {
                    Message = "Only Pending Stock Receipt Can Be Accepted",
                    Status = ResponseStatus.NotFound
                };
            }

            var receiver = await _repositoryManager.Staff.GetStaff(model.ApprovedById, true);


            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, checkForPurchaseReceipt.Data.RestaurantId, true);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("APPROVE_STOCK_RECEIPT")))
            // {
            //     return new ServiceResponseModel<GetPurchaseReceiptDto>()
            //     {
            //         Message = "You are not authorized to approve stock receipts",
            //         Status = ResponseStatus.NotFound
            //     };
            // }
          
            //checkForPurchaseReceipt.Data.Status = StockReceiptStatus.Completed.ToString();
            checkForPurchaseReceipt.Data.DateCompleted = DateTime.UtcNow;
            checkForPurchaseReceipt.Data.ApprovedById = model.ApprovedById;

            var movementLog = new List<StockMovementLog>();
            var storeLocs = new List<ItemStoreLocation>();

            // foreach (var item in checkForPurchaseReceipt.Data.Items)
            // {
            //     //double avquantity = 0;

            //     if (item.Item.InventoryUOMId == null)
            //     {
            //         return new ServiceResponseModel<GetPurchaseReceiptDto>()
            //         {
            //             Message = $"{item.Item.Name} Does Not Have Inventory UOM ",
            //             Status = ResponseStatus.Failed
            //         };
            //     }


            //     if (item.UnitOfMeasurementId == item.Item.InventoryUOMId)
            //     {
            //         var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.Item.InventoryUOMId, item.UnitOfMeasurementId, true)
            //                    .FirstOrDefault(c => c.UnitOfMeasurementId == item.Item.InventoryUOMId && c.UnitTwoId == item.UnitOfMeasurementId);
            //         if (relationship is null)
            //         {
            //             return new ServiceResponseModel<GetPurchaseReceiptDto>()
            //             {
            //                 Message = $"You have not created a relationship for your unit of measure on item {item.Item.Name} ",
            //                 Status = ResponseStatus.Failed
            //             };

            //         };
            //     }
            //     else
            //     {
            //         var relationship2 = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.Item.InventoryUOMId, item.UnitOfMeasurementId, true)
            //                .FirstOrDefault(c => c.UnitOfMeasurementId == item.Item.InventoryUOMId && c.UnitTwoId == item.UnitOfMeasurementId);
            //         if (relationship2 is null)
            //         {
            //             return new ServiceResponseModel<GetPurchaseReceiptDto>()
            //             {
            //                 Message = $"You have not created a relationship for your unit of measure on item {item.Item.Name} ",
            //                 Status = ResponseStatus.Failed
            //             };

            //         };
            //     }

            // }

            foreach (var item in checkForPurchaseReceipt.Data.Items)
            {
                double avquantity = 0;

                if (item.Item.InventoryUOMId == null)
                {
                    return new ServiceResponseModel<GetPurchaseReceiptDto>()
                    {
                        Message = $"{item.Item.Name} Does Not Have Inventory UOM ",
                        Status = ResponseStatus.Failed
                    };
                }

                if (item.UnitOfMeasurementId == item.Item.InventoryUOMId)
                    {

                            if (checkForPurchaseReceipt.Data.ReceiptType == ReceiptTypes.External.ToString())
                            {
                                
                                var itemStoreLocation =  _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                                .FirstOrDefault(c => c.StoreLocationId == checkForPurchaseReceipt.Data.DeliveryLocationId && c.ItemId == item.ItemId);

                                var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.Item.InventoryUOMId, item.UnitOfMeasurementId, true)
                                .FirstOrDefault(c => c.UnitOfMeasurementId == item.Item.InventoryUOMId && c.UnitTwoId == item.UnitOfMeasurementId) ;
                                if (relationship is null)
                                {
                                    return new ServiceResponseModel<GetPurchaseReceiptDto>()
                                        {
                                            Message = $"You have not created a relationship for your unit of measure {item.Item.InventoryUOM.Name} on item {item.Item.Name} ",
                                            Status = ResponseStatus.Failed
                                        };

                                };

                            
                                if (itemStoreLocation is null)
                                {
                                    storeLocs.Add(new ItemStoreLocation()
                                    {
                                        AvailableQuantity = item.ReceivedQuantity , 
                                        StoreLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId, 
                                        ItemId = item.ItemId, 
                                        UnitOfMeasurementId = item.Item.InventoryUOMId, 
                                        RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                        UnitOfMeasurementRelationshipId = relationship.Id
                                    });

                                    
                                }
                                else 
                                {
                                    avquantity = itemStoreLocation.AvailableQuantity;
                                    itemStoreLocation.AvailableQuantity += item.ReceivedQuantity;
                                    var updateStore = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(itemStoreLocation, true);
                                }

                                var deductLog = new DeductionLog ()
                                { 
                                    Activity = StockActions.StockAddition,
                                    RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                    ItemId = item.ItemId,
                                    QuantityAdded = item.ReceivedQuantity ,
                                    QuantityDeducted = 0,
                                    Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                    OpeningQuantity = avquantity,
                                    ClosingQuantity = avquantity + item.ReceivedQuantity ,
                                    UnitOfMeasurementId = item.Item.InventoryUOMId,
                                    StoreLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId,
                                    OriginLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId,
                                };

                                await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);

                                var inventoryShift = new InventoryShift ()
                                {
                                    Activity = StockActions.StockAddition,
                                    Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                    RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                    ItemId = item.ItemId,
                                    UnitOfMeasurementId = item.Item.InventoryUOMId,
                                    OpeningQuantity = avquantity,
                                    Purchase = item.ReceivedQuantity,
                                    Received = 0,
                                    ClosingExpected = avquantity + item.ReceivedQuantity,
                                    StoreLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId,
                                    TransferIn = 0,
                                    TransferOut = 0,
                                    QuantitySold = 0,
                                    //DateCreated = DateTime.UtcNow + new TimeSpan(01, 00, 00)
                                };

                                await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShift, true);

                                var foodCost = new FoodCost ()
                                {
                                    Activity = StockActions.StockAddition,
                                    Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                    RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                    ItemId = item.ItemId,
                                    UnitOfMeasurementId = item.Item.InventoryUOMId,
                                    OpeningQuantity = avquantity,
                                    ClosingExpected = avquantity + item.ReceivedQuantity,
                                    StoreLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId,
                                    ActualCost = item.UnitPrice,
                                    ReceiptQuantity = item.ReceivedQuantity,
                                    TransferIn = 0,
                                    TransferOut = 0,
                                    QuantitySold = 0,
                                    PricePerItem = 0,
                                    PricePerUnit = 0
                                };

                                await _repositoryManager.FoodCost.AddFoodCost(foodCost, true);

                            }
                            else
                            {
                                var itemStoreLocation =  _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                                .FirstOrDefault(c => c.StoreLocationId == item.ItemPurchaseRequest.PurchaseOrder.StockRequest.DeliveryLocationId && c.ItemId == item.ItemPurchaseRequest
                                .ItemRequest.ItemId);

                                var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId, item.ItemPurchaseRequest.ItemRequest.Item.UnitOfMeasurementId, true)
                                .FirstOrDefault(c => c.UnitOfMeasurementId == item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId &&  c.UnitTwoId == item.ItemPurchaseRequest.ItemRequest.Item.UnitOfMeasurementId);
                                if (relationship is null)
                                {
                                    return new ServiceResponseModel<GetPurchaseReceiptDto>()
                                        {
                                            Message = $"You have not created a relationship for your unit of measure for {item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOM.Name} on item {item.ItemPurchaseRequest.ItemRequest.Item.Name}",
                                            Status = ResponseStatus.Failed
                                        };

                                };

                                //movementLog.Add(new StockMovementLog(item.ItemPurchaseRequest.ItemRequest.ItemId, item.ReceivedQuantity, StockMovement.Remove,item.ItemPurchaseRequest.UnitOfMeasurementId, checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId, checkForPurchaseReceipt.Data.RestaurantId));

                                // stock control
                            
                                if (itemStoreLocation is null)
                                {
                                    storeLocs.Add(new ItemStoreLocation()
                                    {
                                        AvailableQuantity = item.ReceivedQuantity, 
                                        StoreLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId, 
                                        ItemId = item.ItemPurchaseRequest.ItemRequest.ItemId, 
                                        UnitOfMeasurementId = item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId, 
                                        RestaurantId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.RestaurantId,
                                        UnitOfMeasurementRelationshipId = relationship.Id
                                    });

                                    //var createResult = await _repositoryManager.ItemStoreLocation
                                    //.AddItemStoreLocation(itemStoreLocationToAdd, true);
                                    
                                    //if (createResult.Status != ResponseStatus.Success)
                                    //{
                                    //        return new ServiceResponseModel<GetPurchaseReceiptDto>()
                                    //            {
                                    //                Message = "An Error Occured",
                                    //                Status = ResponseStatus.Failed
                                    //            };
                                    //}
                                }
                                else 
                                {
                                    avquantity = itemStoreLocation.AvailableQuantity;
                                    itemStoreLocation.AvailableQuantity += item.ReceivedQuantity;
                                    var updateStore = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(itemStoreLocation, true);
                                }

                                var deductLog = new DeductionLog ()
                                { 
                                    Activity = StockActions.StockAddition,
                                    RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                    ItemId = item.ItemPurchaseRequest.ItemRequest.ItemId,
                                    QuantityAdded = item.ReceivedQuantity,
                                    QuantityDeducted = 0,
                                    Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                    OpeningQuantity = avquantity,
                                    ClosingQuantity = avquantity + item.ReceivedQuantity,
                                    UnitOfMeasurementId = item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId,
                                    StoreLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId,
                                    OriginLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId
                                };

                                await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);

                                var inventoryShift = new InventoryShift ()
                                {
                                    Activity = StockActions.StockAddition,
                                    Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                    RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                    ItemId = item.ItemPurchaseRequest.ItemRequest.ItemId,
                                    UnitOfMeasurementId =  item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId,
                                    OpeningQuantity = avquantity,
                                    Purchase = item.ReceivedQuantity,
                                    Received = 0,
                                    ClosingExpected = avquantity + item.ReceivedQuantity,
                                    StoreLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId,
                                    TransferIn = 0,
                                    TransferOut = 0,
                                    QuantitySold = 0,
                                };

                                await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShift, true);


                                var foodCost = new FoodCost ()
                                {
                                    Activity = StockActions.StockItem,
                                    Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                    RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                    ItemId = item.ItemPurchaseRequest.ItemRequest.ItemId,
                                    UnitOfMeasurementId =  item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId,
                                    OpeningQuantity = avquantity,
                                    ClosingExpected = avquantity + item.ReceivedQuantity,
                                    StoreLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId,
                                    ActualCost = item.UnitPrice,
                                    ReceiptQuantity = item.ReceivedQuantity,
                                    TransferIn = 0,
                                    TransferOut = 0,
                                    QuantitySold = 0,
                                    PricePerItem = 0,
                                    PricePerUnit = 0
                                };

                                await _repositoryManager.FoodCost.AddFoodCost(foodCost, true);

                            }
                    }
                    else
                    {
                        if (checkForPurchaseReceipt.Data.ReceiptType == ReceiptTypes.External.ToString())
                        {
                            
                            var itemStoreLocation =  _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                            .FirstOrDefault(c => c.StoreLocationId == checkForPurchaseReceipt.Data.DeliveryLocationId && c.ItemId == item.ItemId);

                            var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.Item.UnitOfMeasurementId, item.Item.InventoryUOMId, true)
                            .FirstOrDefault(c => c.UnitOfMeasurementId == item.UnitOfMeasurementId && c.UnitTwoId == item.Item.InventoryUOMId);
                            if (relationship is null)
                            {
                                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                                    {
                                        Message = $"You have not created a relationship for your unit of measure {item.UnitOfMeasurement.Name} on item {item.Item.Name} ",
                                        Status = ResponseStatus.Failed
                                    };

                            };

                            var relationship2 = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.Item.InventoryUOMId, item.UnitOfMeasurementId, true)
                            .FirstOrDefault(c => c.UnitOfMeasurementId == item.Item.InventoryUOMId && c.UnitTwoId == item.UnitOfMeasurementId);
                            if (relationship2 is null)
                            {
                                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                                    {
                                        Message = $"You have not created a relationship for your unit of measure {item.Item.InventoryUOM.Name} on item {item.Item.Name} ",
                                        Status = ResponseStatus.Failed
                                    };

                            };

                        
                            if (itemStoreLocation is null)
                            {
                                storeLocs.Add(new ItemStoreLocation()
                                {
                                    AvailableQuantity = item.ReceivedQuantity, 
                                    StoreLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId, 
                                    ItemId = item.ItemId, 
                                    UnitOfMeasurementId = item.Item.InventoryUOMId, 
                                    RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                    UnitOfMeasurementRelationshipId = relationship2.Id
                                });

                                
                            }
                            else 
                            {
                                avquantity = itemStoreLocation.AvailableQuantity;
                                itemStoreLocation.AvailableQuantity += item.ReceivedQuantity * relationship.Ratio;
                                var updateStore = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(itemStoreLocation, true);
                            }

                            var deductLog = new DeductionLog ()
                            { 
                                Activity = StockActions.StockAddition,
                                RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                ItemId = item.ItemId,
                                QuantityAdded = item.ReceivedQuantity * relationship.Ratio,
                                QuantityDeducted = 0,
                                Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                OpeningQuantity = avquantity,
                                ClosingQuantity = avquantity + item.ReceivedQuantity * relationship.Ratio,
                                UnitOfMeasurementId = item.Item.InventoryUOMId,
                                StoreLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId,
                                OriginLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId,
                            };

                            await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);

                            var inventoryShift = new InventoryShift ()
                            {
                                Activity = StockActions.StockAddition,
                                Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                ItemId = item.ItemId,
                                UnitOfMeasurementId = item.Item.InventoryUOMId,
                                OpeningQuantity = avquantity,
                                Purchase = item.ReceivedQuantity * relationship.Ratio,
                                Received = 0,
                                ClosingExpected = avquantity + item.ReceivedQuantity * relationship.Ratio,
                                StoreLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId,
                                TransferIn = 0,
                                TransferOut = 0,
                                QuantitySold = 0,
                            };

                            await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShift, true);

                            var foodCost = new FoodCost ()
                                {
                                    Activity = StockActions.StockAddition,
                                    Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                    RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                    ItemId = item.ItemId,
                                    UnitOfMeasurementId = item.Item.InventoryUOMId,
                                    OpeningQuantity = avquantity,
                                    ClosingExpected = avquantity + item.ReceivedQuantity * relationship.Ratio,
                                    StoreLocationId = checkForPurchaseReceipt.Data.DeliveryLocationId,
                                    ActualCost = item.UnitPrice,
                                    ReceiptQuantity = item.ReceivedQuantity * relationship.Ratio,
                                    TransferIn = 0,
                                    TransferOut = 0,
                                    QuantitySold = 0,
                                    PricePerItem = 0,
                                    PricePerUnit = 0
                                };

                                await _repositoryManager.FoodCost.AddFoodCost(foodCost, true);

                        }
                        else
                        {
                            var itemStoreLocation =  _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                            .FirstOrDefault(c => c.StoreLocationId == item.ItemPurchaseRequest.PurchaseOrder.StockRequest.DeliveryLocationId && c.ItemId == item.ItemPurchaseRequest
                            .ItemRequest.ItemId);

                            var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.ItemPurchaseRequest.ItemRequest.Item.UnitOfMeasurementId, item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId, true)
                            .FirstOrDefault(c => c.UnitOfMeasurementId == item.ItemPurchaseRequest.ItemRequest.Item.UnitOfMeasurementId &&  c.UnitTwoId == item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId);
                            if (relationship is null)
                            {
                                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                                    {
                                        Message = $"You have not created a relationship for your unit of measure for {item.ItemPurchaseRequest.ItemRequest.Item.UnitOfMeasurement.Name} on item {item.ItemPurchaseRequest.ItemRequest.Item.Name}",
                                        Status = ResponseStatus.Failed
                                    };

                            };

                            var relationship2 = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId, item.ItemPurchaseRequest.ItemRequest.Item.UnitOfMeasurementId, true)
                            .FirstOrDefault(c => c.UnitOfMeasurementId == item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId &&  c.UnitTwoId == item.ItemPurchaseRequest.ItemRequest.Item.UnitOfMeasurementId);
                            if (relationship2 is null)
                            {
                                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                                    {
                                        Message = $"You have not created a relationship for your unit of measure for {item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOM.Name} on item {item.ItemPurchaseRequest.ItemRequest.Item.Name}",
                                        Status = ResponseStatus.Failed
                                    };

                            };

                            //movementLog.Add(new StockMovementLog(item.ItemPurchaseRequest.ItemRequest.ItemId, item.ReceivedQuantity, StockMovement.Remove,item.ItemPurchaseRequest.UnitOfMeasurementId, checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId, checkForPurchaseReceipt.Data.RestaurantId));

                            // stock control
                        
                            if (itemStoreLocation is null)
                            {
                                storeLocs.Add(new ItemStoreLocation()
                                {
                                    AvailableQuantity = item.ReceivedQuantity * relationship.Ratio, 
                                    StoreLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId, 
                                    ItemId = item.ItemPurchaseRequest.ItemRequest.ItemId, 
                                    UnitOfMeasurementId = item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId, 
                                    RestaurantId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.RestaurantId,
                                    UnitOfMeasurementRelationshipId = relationship2.Id
                                });

                                //var createResult = await _repositoryManager.ItemStoreLocation
                                //.AddItemStoreLocation(itemStoreLocationToAdd, true);
                                
                                //if (createResult.Status != ResponseStatus.Success)
                                //{
                                //        return new ServiceResponseModel<GetPurchaseReceiptDto>()
                                //            {
                                //                Message = "An Error Occured",
                                //                Status = ResponseStatus.Failed
                                //            };
                                //}
                            }
                            else 
                            {
                                avquantity = itemStoreLocation.AvailableQuantity;
                                itemStoreLocation.AvailableQuantity += item.ReceivedQuantity * relationship.Ratio;
                                var updateStore = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(itemStoreLocation, true);
                            }

                            var deductLog = new DeductionLog ()
                            { 
                                Activity = StockActions.StockAddition,
                                RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                ItemId = item.ItemPurchaseRequest.ItemRequest.ItemId,
                                QuantityAdded = item.ReceivedQuantity * relationship.Ratio,
                                QuantityDeducted = 0,
                                Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                OpeningQuantity = avquantity,
                                ClosingQuantity = avquantity + item.ReceivedQuantity * relationship.Ratio,
                                UnitOfMeasurementId = item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId,
                                StoreLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId,
                                OriginLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId
                            };

                            await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);

                            var inventoryShift = new InventoryShift ()
                            {
                                Activity = StockActions.StockAddition,
                                Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                ItemId = item.ItemPurchaseRequest.ItemRequest.ItemId,
                                UnitOfMeasurementId =  item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId,
                                OpeningQuantity = avquantity,
                                Purchase = item.ReceivedQuantity,
                                Received = 0,
                                ClosingExpected = avquantity + item.ReceivedQuantity * relationship.Ratio,
                                StoreLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId,
                                TransferIn = 0,
                                TransferOut = 0,
                                QuantitySold = 0,
                            };

                            await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShift, true);


                            var foodCost = new FoodCost ()
                            {
                                Activity = StockActions.StockItem,
                                Reason = $"Stock Addition through Stock Receipt {checkForPurchaseReceipt.Data.Id}",
                                RestaurantId = checkForPurchaseReceipt.Data.RestaurantId,
                                ItemId = item.ItemPurchaseRequest.ItemRequest.ItemId,
                                UnitOfMeasurementId =  item.ItemPurchaseRequest.ItemRequest.Item.InventoryUOMId,
                                OpeningQuantity = avquantity,
                                ClosingExpected = avquantity + item.ReceivedQuantity * relationship.Ratio,
                                StoreLocationId = checkForPurchaseReceipt.Data.PurchaseOrder.StockRequest.DeliveryLocationId,
                                ActualCost = item.UnitPrice,
                                ReceiptQuantity = item.ReceivedQuantity,
                                TransferIn = 0,
                                TransferOut = 0,
                                QuantitySold = 0,
                                PricePerItem = 0,
                                PricePerUnit = 0
                            };

                            await _repositoryManager.FoodCost.AddFoodCost(foodCost, true);

                    }
                    
                }
            }
            checkForPurchaseReceipt.Data.Status = StockReceiptStatus.Completed.ToString();
        
            var updateResult = await _repositoryManager.PurchaseReceipt.UpdatePurchaseReceipt(checkForPurchaseReceipt.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                await _repositoryManager.ItemStoreLocation.AddItemStoreLocations(storeLocs, true);

                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.ApprovePurchaseReceipt, RestaurantId = checkForPurchaseReceipt.Data.RestaurantId, UserId = model.ApprovedById, PurchaseReceiptId = checkForPurchaseReceipt.Data.Id}, true);
                // if (movementLog.Count > 0)
                // {
                //     await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, true);
                // }

                

            }

            return new ServiceResponseModel<GetPurchaseReceiptDto>()
            {
                Data = mapper.Map<GetPurchaseReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseReceiptDto>> RejectPurchaseReceipt(string purchaseReceiptId, RejectPurchaseReceipt model)
        {
            var checkForPurchaseReceipt = await _repositoryManager.PurchaseReceipt.GetPurchaseReceipt(purchaseReceiptId, true);

            if (checkForPurchaseReceipt.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                {
                    Message = "Stock Receipt does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var receiver = await _repositoryManager.Staff.GetStaff(model.UserId, true);


            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, checkForPurchaseReceipt.Data.RestaurantId, true);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("APPROVE_STOCK_RECEIPT")))
            // {
            //     return new ServiceResponseModel<GetPurchaseReceiptDto>()
            //     {
            //         Message = "You are not authorized to reject stock receipts",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            if (checkForPurchaseReceipt.Data.Status != StockReceiptStatus.Pending.ToString())
            {
                return new ServiceResponseModel<GetPurchaseReceiptDto>()
                {
                    Message = "Only Pending Stock Receipt Can Be Rejected",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForPurchaseReceipt.Data.Status = StockReceiptStatus.Rejected.ToString();
            checkForPurchaseReceipt.Data.DateRejected = DateTime.UtcNow;
            checkForPurchaseReceipt.Data.RejectReason = model.RejectReason;
            checkForPurchaseReceipt.Data.RejectedById = model.UserId;
        
            var updateResult = await _repositoryManager.PurchaseReceipt.UpdatePurchaseReceipt(checkForPurchaseReceipt.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.RejectPurchaseReciept, RestaurantId = checkForPurchaseReceipt.Data.RestaurantId, UserId = model.UserId , PurchaseReceiptId = checkForPurchaseReceipt.Data.Id }, true);

            return new ServiceResponseModel<GetPurchaseReceiptDto>()
            {
                Data = mapper.Map<GetPurchaseReceiptDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
