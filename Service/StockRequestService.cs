using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using Microsoft.EntityFrameworkCore;
using System;


namespace Service
{
    public class StockRequestService : IStockRequestService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICommsService _commsService;
        private readonly IVendorService _vendorService;
        private readonly IMapper mapper;

        public StockRequestService(IRepositoryManager repositoryManager, ICommsService commsService, IVendorService vendorService, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _commsService = commsService;
            _vendorService = vendorService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetStockRequestDto>> AddStockRequest(AddStockRequestDto stockRequestDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(stockRequestDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var sendRestaurant = await _repositoryManager.Restaurant.GetRestaurant(stockRequestDto.SenderRestaurantId, trackChanges);
            // if (sendRestaurant.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetStockRequestDto>()
            //     {
            //         Message = "Restaurant Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var receiver = await _repositoryManager.Staff.GetStaff(stockRequestDto.RequestedById, trackChanges);

            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, stockRequestDto.RestaurantId, trackChanges);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("CREATE_STOCK_REQUEST")))
            // {
            //     return new ServiceResponseModel<GetStockRequestDto>()
            //     {
            //         Message = "You are not authorized to create stock requests",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            // var vendor = await _repositoryManager.Vendor.GetVendor(stockRequestDto.VendorId, trackChanges);
            // if (vendor.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetStockRequestDto>()
            //     {
            //         Message = "Vendor Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }
            // var delLocation = await _repositoryManager.StoreLocation.GetStoreLocation(stockRequestDto.DeliveryLocationId, trackChanges);
            // if (delLocation.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetStockRequestDto>()
            //     {
            //         Message = "Delivery Location Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var sendLocation = await _repositoryManager.StoreLocation.GetStoreLocation(stockRequestDto.DeliveryLocationId, trackChanges);
            if (sendLocation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Sender Location Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            
            var stockRequestToAdd = new StockRequest()
            {
                RequestDate = DateTime.UtcNow,
                SubmittedDate = DateTime.UtcNow,
                SenderLocationId = stockRequestDto.SenderLocationId,
                DeliveryLocationId = stockRequestDto.DeliveryLocationId,
                RestaurantId = stockRequestDto.RestaurantId,
                SenderRestaurantId = stockRequestDto.SenderRestaurantId,
                VendorId = stockRequestDto.VendorId,
                RequisitionType = RequisitionTypes.Purchase.ToString(),
                ApprovedById = null,
                RequestedById = stockRequestDto.RequestedById
            };

            var itemRequestsToAdd = new List<ItemRequest>();

            foreach (var item in stockRequestDto.Items)
            {
                var items = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);
                if (items.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockRequestDto>()
                    {
                        Message = "Item you are requesting Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var unitOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, trackChanges);
                if (unitOM.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockRequestDto>()
                    {
                        Message = "Unit Of Measurement Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemRequestsToAdd.Add(new ItemRequest()
                {
                    ItemId = item.ItemId,
                    Description = item.Description,
                    UnitOfMeasurementId = item.UnitOfMeasurementId, 
                    QuantityDesired = item.QuantityDesired, 
                });
            }

            stockRequestToAdd.Items = itemRequestsToAdd;
            stockRequestToAdd.RequestedBy = receiver.Data.User;

            var count = _repositoryManager.StockRequest.ListAllStockRequest(trackChanges)
            .Where(c => c.RestaurantId == stockRequestDto.RestaurantId)
            .Count();

            stockRequestToAdd.Id = $"SR-{restaurant.Data.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count)}";

            var createResult = await _repositoryManager.StockRequest
                .AddStockRequest(stockRequestToAdd, trackChanges);

            var stockLogToAdd = new StockLog()
            {
                Activity = StockActions.CreateStockRequest,
                UserId = stockRequestToAdd.RequestedById,
                StockRequestId = stockRequestToAdd.Id,
                RestaurantId = stockRequestToAdd.RestaurantId
            };

            var createLog = await _repositoryManager.StockLog.AddStockLog(stockLogToAdd, trackChanges);

            // var emailReceivers =  _repositoryManager.Staff.ListAllStaff(trackChanges)
            // //.Where( c => c.RevenueCenterId ==  sendLocation.Data.RevenueCenterId)
            // .Where(c => c.RestaurantId == stockRequestDto.RestaurantId && c.RoleName == Roles.Manager || c.RoleName == Roles.SoftwareDev);
            // //.Where(c => c.RoleName == Roles.Admin || c.RoleName == Roles.InventoryManager || c.RoleName == Roles.SoftwareDev);

            var staffs =  _repositoryManager.Staff.ListAllStaff(false)
            .Where(c => c.RestaurantId == stockRequestDto.RestaurantId & c.IsActive == true)
            .Where(c => c.RevenueCenterId == sendLocation.Data.RevenueCenterId)
            .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
            .ToList();

            var emailReceivers = new List<Staff>();

            foreach (var staff in staffs)
            {
                // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                    stockRequestDto.RestaurantId, false);

                if (getClaimsResult.Data.Any(c => c.Claim.Name == "APPROVE_STOCK_REQUEST"))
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
                                  $"The Stock Request {stockRequestToAdd.Id}, raised by {createResult.Data.RequestedBy.FirstName+" "+ createResult.Data.RequestedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Request Notification",
                        ReciepeintAddress = emailReceiver.Email,
                        IsHtml = false
                    });
                }
            }

            if (stockRequestDto.Emails is not null)
            {
                foreach (var email in stockRequestDto.Emails)
                {
                    await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Good day, \n\n" +
                                  $"The Stock Request {stockRequestToAdd.Id}, raised by {createResult.Data.RequestedBy.FirstName+" "+ createResult.Data.RequestedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Request Notification",
                        ReciepeintAddress = email,
                        IsHtml = false
                    });
                }
            }


            if (!string.IsNullOrEmpty(createResult.Data.Items[0].Item.ItemClass.StockTeam))
            {
                var res = createResult.Data.Items[0].Item.ItemClass.StockTeam;
                var teamCheck = restaurant.Data.StockTeams.FirstOrDefault(c => c.TeamName == res);

                foreach (var email in teamCheck.EmailRecipients)
                {
                    await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Good day, \n\n" +
                                  $"The Stock Request {stockRequestToAdd.Id}, raised by {createResult.Data.RequestedBy.FirstName+" "+ createResult.Data.RequestedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Requisition Notification",
                        ReciepeintAddress = email,
                        IsHtml = false
                    });
                }
            }


            return new ServiceResponseModel<GetStockRequestDto>()
            {
                Data = mapper.Map<GetStockRequestDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetListStockRequestDto>>> GetAllStockRequestsByRestaurant(DateFilter model, string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetListStockRequestDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var stockRequest = await _repositoryManager.StockRequest
                .GetAllStockRequestsByRestaurant(model,restaurantId, false);

            return new ServiceResponseModel<List<GetListStockRequestDto>>()
            {
                Data = mapper.Map<List<GetListStockRequestDto>>(stockRequest.Data),
                Message = stockRequest.Message,
                Status = stockRequest.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetStockRequestDto>> GetStockRequest(string stockRequestId, bool trackChanges)
        {
            var result = await _repositoryManager.StockRequest.GetStockRequest(stockRequestId, trackChanges);

            return new ServiceResponseModel<GetStockRequestDto>()
            {
                Data = mapper.Map<GetStockRequestDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockRequestDto>> ToggleStockRequest(string stockRequestId)
        {
            var checkForStockRequest = await _repositoryManager.StockRequest.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Stock Request not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStockRequest.Data.IsActive = !checkForStockRequest.Data.IsActive;
            var updateResult = await _repositoryManager.StockRequest.UpdateStockRequest(checkForStockRequest.Data, true);

            return new ServiceResponseModel<GetStockRequestDto>()
            {
                Data = mapper.Map<GetStockRequestDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockRequestDto>> UpdateStockRequest(string stockRequestId, UpdateStockRequestDto model)
        {
            var checkForStockRequest = await _repositoryManager.StockRequest.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForStockRequest.Data.VendorId = model.VendorId;
            checkForStockRequest.Data.DeliveryLocationId = model.DeliveryLocationId;
            checkForStockRequest.Data.SenderLocationId = model.SenderLocationId;
            checkForStockRequest.Data.SenderRestaurantId = model.SenderRestaurantId;
            checkForStockRequest.Data.RequisitionType = model.RequisitionType;
            checkForStockRequest.Data.LastModifiedDate = DateTime.UtcNow;
            checkForStockRequest.Data.RestaurantId = model.RestaurantId;
            checkForStockRequest.Data.Status = StockRequestStatus.Pending.ToString();

            var itemRequestsToAdd = new List<ItemRequest>();

            foreach (var item in model.Items)
            {
                var items = await _repositoryManager.Item.GetItem(item.ItemId, true);
                if (items.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockRequestDto>()
                    {
                        Message = "Item you are requesting Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var unitOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, true);
                if (unitOM.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockRequestDto>()
                    {
                        Message = "Unit Of Measurement Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemRequestsToAdd.Add(new ItemRequest()
                {
                    ItemId = item.ItemId,
                    Description = item.Description,
                    UnitOfMeasurementId = item.UnitOfMeasurementId, 
                    QuantityDesired = item.QuantityDesired, 
                });
            }

            checkForStockRequest.Data.Items = itemRequestsToAdd;
        
            var updateResult = await _repositoryManager.StockRequest.UpdateStockRequest(checkForStockRequest.Data, true);


            return new ServiceResponseModel<GetStockRequestDto>()
            {
                Data = mapper.Map<GetStockRequestDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockRequestDto>> AcceptStockRequest(string stockRequestId, ApproveStockRequestDto model)
        {
            var checkForStockRequest = await _repositoryManager.StockRequest.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var receiver = await _repositoryManager.Staff.GetStaff(model.ApprovedById, true);

            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, checkForStockRequest.Data.RestaurantId, true);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("APPROVE_STOCK_REQUEST")))
            // {
            //     return new ServiceResponseModel<GetStockRequestDto>()
            //     {
            //         Message = "You are not authorized to approve stock requests",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            if (checkForStockRequest.Data.Status != StockReceiptStatus.Pending.ToString())
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Only Pending Stock Request Can Be Accepted",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForStockRequest.Data.Status = StockRequestStatus.Completed.ToString();
            checkForStockRequest.Data.IsAccepted = true;
            checkForStockRequest.Data.DateAccepted = DateTime.UtcNow;
            checkForStockRequest.Data.ApprovedById = model.ApprovedById;
        
            var updateResult = await _repositoryManager.StockRequest.UpdateStockRequest(checkForStockRequest.Data, true);

            if (checkForStockRequest.Data.RequisitionType == RequisitionTypes.Purchase.ToString())
            {
                var purchaseOrder = mapper.Map<PurchaseOrder>(checkForStockRequest.Data);
                
                // var purchaseOrderToAdd = new PurchaseOrder()
                // {
                //     RestaurantId = checkForStockRequest.Data.RestaurantId,
                //     StockRequestId = checkForStockRequest.Data.Id,
                //     //Items = checkForStockRequest.Data.Items,


                // };

                var count =  _repositoryManager.PurchaseOrder.ListAllPurchaseOrder(true)
                            .Where(c => c.RestaurantId == checkForStockRequest.Data.RestaurantId)
                            .Count();

                        purchaseOrder.Id = $"PO-{checkForStockRequest.Data.Restaurant.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count)}";

                        checkForStockRequest.Data.RequestLink = model.RequestLink;

                var createResult =  await _repositoryManager.PurchaseOrder.AddPurchaseOrder(purchaseOrder, true);

                if (createResult.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetStockRequestDto>()
                    {
                        Message = "An Error Occured",
                        Status = ResponseStatus.NotFound
                    };
                }
            }
            else
            {
                var restaurant = await _repositoryManager.Restaurant.GetRestaurant(checkForStockRequest.Data.RestaurantId, true);
                
                var stockTransfer = mapper.Map<StockTransfer>(checkForStockRequest.Data);
                stockTransfer.DateCreated = DateTime.UtcNow;
                stockTransfer.IsAccepted = false;

                var count = _repositoryManager.StockTransfer.ListAllStockTransfer(true)
                .Where(c => c.RestaurantId == checkForStockRequest.Data.RestaurantId)
                .Count();

                stockTransfer.Id = $"STT-{restaurant.Data.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count)}";

                var createResult = await _repositoryManager.StockTransfer
                    .AddStockTransfer(stockTransfer, true);
                    if (createResult.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetStockRequestDto>()
                        {
                            Message = "An Error Occured",
                            Status = ResponseStatus.NotFound
                        };
                    }


            }

            await _commsService.SendEmail(new SendEmailDto()
                {
                        Message = $"Hi {checkForStockRequest.Data.RequestedBy.FirstName}, \n\n" +
                                    $"The Stock Request {checkForStockRequest.Data.Id} you raised has been accepted.\n" +
                                    $"Thank You",
                        Subject = "Stock Request Notification",
                        ReciepeintAddress = checkForStockRequest.Data.RequestedBy.Email,
                        IsHtml = false
                });

                    //Email To Vendor For Quotation
                    var res = await _repositoryManager.Restaurant.GetRestaurant(checkForStockRequest.Data.RestaurantId, true);
                
                    var teamCheck = await _vendorService.GetRequestVendor(res.Data.Id, checkForStockRequest.Data.Items[0].ItemId, true);
                    if (teamCheck.Status == ResponseStatus.Success)
                    {
                         await _commsService.SendEmail(new SendEmailDto()
                        {
                            Message = $"Good day, \n\n" +
                                      $" {res.Data.Name}, requests for the following items in RequestId {checkForStockRequest.Data.Id}.\n" +
                                      $"Kindly reply with prices.\n" +
                                      $"Thank You",
                            Subject = "Request For Quotation",
                            ReciepeintAddress = teamCheck.Data.Email,
                            IsHtml = false
                        });
                        
                    }

            return new ServiceResponseModel<GetStockRequestDto>()
            {
                Data = mapper.Map<GetStockRequestDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockRequestDto>> RejectStockRequest(string stockRequestId, StockRequestRemarkDto model)
        {
            var checkForStockRequest = await _repositoryManager.StockRequest.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForStockRequest.Data.Status = StockRequestStatus.Rejected.ToString();
            checkForStockRequest.Data.IsAccepted = false;
            checkForStockRequest.Data.DateRejected = DateTime.UtcNow;
            checkForStockRequest.Data.Remark = model.Remark;
            checkForStockRequest.Data.RejectReason = model.RejectReason;
            checkForStockRequest.Data.RejectedById = model.RejectedById;
        
            var updateResult = await _repositoryManager.StockRequest.UpdateStockRequest(checkForStockRequest.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.RejectStockRequest, RestaurantId = checkForStockRequest.Data.RestaurantId, UserId = checkForStockRequest.Data.RequestedById, StockRequestId = checkForStockRequest.Data.Id }, true);

            await _commsService.SendEmail(new SendEmailDto()
                {
                        Message = $"Hi {checkForStockRequest.Data.RequestedBy.FirstName}, \n\n" +
                                    $"The Stock Request {checkForStockRequest.Data.Id} you raised has been rejected by {checkForStockRequest.Data.RejectedBy.FirstName}.\n" +
                                    $"Thank You",
                        Subject = "Stock Request Notification",
                        ReciepeintAddress = checkForStockRequest.Data.RequestedBy.Email,
                        IsHtml = false
                });

            return new ServiceResponseModel<GetStockRequestDto>()
            {
                Data = mapper.Map<GetStockRequestDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockRequestDto>> MakePending(string stockRequestId, EmailReceivers model)
        {
            var checkForStockRequest = await _repositoryManager.StockRequest.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForStockRequest.Data.Status != StockRequestStatus.Draft.ToString())
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Only Draft Stock Requests Can be Made Pending",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForStockRequest.Data.Status = StockRequestStatus.Pending.ToString();
           
            var updateResult = await _repositoryManager.StockRequest.UpdateStockRequest(checkForStockRequest.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.UpdateToPendingStockRequest, RestaurantId = checkForStockRequest.Data.RestaurantId, UserId = checkForStockRequest.Data.RequestedById, StockRequestId = checkForStockRequest.Data.Id }, true);

            // var emailReceivers =  _repositoryManager.Staff.ListAllStaff(true)
            // .Where(c => c.RestaurantId == checkForStockRequest.Data.RestaurantId)
            // .Where(c => c.RoleName == Roles.Admin || c.RoleName == Roles.InventoryManager || c.RoleName == Roles.SoftwareDev);

            var staffs =  _repositoryManager.Staff.ListAllStaff(false)
            .Where(c => c.RestaurantId == checkForStockRequest.Data.RestaurantId & c.IsActive == true)
            .Where(c => c.RevenueCenterId == checkForStockRequest.Data.DeliveryLocation.RevenueCenterId)
            .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
            .ToList();

            var emailReceivers = new List<Staff>();

            foreach (var staff in staffs)
            {
                // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                    checkForStockRequest.Data.RestaurantId, false);

                if (getClaimsResult.Data.Any(c => c.Claim.Name == "RECEIVE_STOCK_ALERTS"))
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
                                  $"The Stock Request {checkForStockRequest.Data.Id}, raised by {checkForStockRequest.Data.RequestedBy.FirstName+" "+ checkForStockRequest.Data.RequestedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Request Notification",
                        ReciepeintAddress = emailReceiver.Email,
                        IsHtml = false
                    });
                }
            }

            if(model.Emails is not null)
            {
                foreach(var email in model.Emails)
                {
                    await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Good day, \n\n" +
                                  $"The Stock Request {checkForStockRequest.Data.Id}, raised by {checkForStockRequest.Data.RequestedBy.FirstName+" "+ checkForStockRequest.Data.RequestedBy.LastName} is waiting for your Approval.\n" +
                                  $"Please login to approve or reject.\n" +
                                  $"Thank You",
                        Subject = "Stock Request Notification",
                        ReciepeintAddress = email,
                        IsHtml = false
                    });
                }
            }

            return new ServiceResponseModel<GetStockRequestDto>()
            {
                Data = mapper.Map<GetStockRequestDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStockRequestDto>> SaveDraft(string stockRequestId, UpdateStockRequestDto model)
        {
            var checkForStockRequest = await _repositoryManager.StockRequest.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
          
            if (checkForStockRequest.Data.Status != StockRequestStatus.Pending.ToString() && checkForStockRequest.Data.Status != StockRequestStatus.Draft.ToString())
            {
               return new ServiceResponseModel<GetStockRequestDto>()
                {
                    Message = "Stock Request cannot be modified",
                    Status = ResponseStatus.Failed
                };
            }

            await _repositoryManager.ItemRequest.RemoveItemRequests(checkForStockRequest.Data.Items);

            checkForStockRequest.Data.VendorId = model.VendorId;
            checkForStockRequest.Data.DeliveryLocationId = model.DeliveryLocationId;
            checkForStockRequest.Data.SenderLocationId = model.SenderLocationId;
            checkForStockRequest.Data.SenderRestaurantId = model.SenderRestaurantId;
            checkForStockRequest.Data.RequisitionType = model.RequisitionType;
            checkForStockRequest.Data.LastModifiedDate = DateTime.UtcNow;
            checkForStockRequest.Data.Status = StockRequestStatus.Draft.ToString();
            checkForStockRequest.Data.RestaurantId = model.RestaurantId;

            var itemRequestsToAdd = new List<ItemRequest>();

            foreach (var item in model.Items)
            {
                var items = await _repositoryManager.Item.GetItem(item.ItemId, true);
                if (items.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockRequestDto>()
                    {
                        Message = "Item you are requesting Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var unitOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, true);
                if (unitOM.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetStockRequestDto>()
                    {
                        Message = "Unit Of Measurement Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemRequestsToAdd.Add(new ItemRequest()
                {
                    ItemId = item.ItemId,
                    Description = item.Description,
                    UnitOfMeasurementId = item.UnitOfMeasurementId, 
                    QuantityDesired = item.QuantityDesired, 
                });
            }

            checkForStockRequest.Data.Items = itemRequestsToAdd;


        
            var updateResult = await _repositoryManager.StockRequest.UpdateStockRequest(checkForStockRequest.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.UpdateToDraftStockRequest, RestaurantId = checkForStockRequest.Data.RestaurantId, UserId = checkForStockRequest.Data.RequestedById, StockRequestId = checkForStockRequest.Data.Id }, true);

            return new ServiceResponseModel<GetStockRequestDto>()
            {
                Data = mapper.Map<GetStockRequestDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

    }
}
