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
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICommsService _commsService;
        private readonly IMapper mapper;

        public PurchaseOrderService(IRepositoryManager repositoryManager, ICommsService commsService, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _commsService = commsService;
            this.mapper = mapper;
        }

        // public async Task<ServiceResponseModel<GetPurchaseOrderDto>> AddPurchaseOrder(AddPurchaseOrderDto purchaseOrderDto, bool trackChanges)
        // {
        //     var restaurant = await _repositoryManager.Restaurant.GetRestaurant(PurchaseOrderDto.RestaurantId, trackChanges);
        //     if (restaurant.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<GetPurchaseOrderDto>()
        //         {
        //             Message = "Restaurant Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }
            
        //     var PurchaseOrderToAdd = new PurchaseOrder()
        //     {
               
        //     };

        //     var createResult = await _repositoryManager.PurchaseOrder
        //         .AddPurchaseOrder(PurchaseOrderToAdd, trackChanges);

        //     return new ServiceResponseModel<GetPurchaseOrderDto>()
        //     {
        //         Data = mapper.Map<GetPurchaseOrderDto>(createResult.Data),
        //         Message = createResult.Message,
        //         Status = createResult.Status
        //     };
        // }

        public async Task<ServiceResponseModel<GetPurchaseOrderDto>> ApprovePurchaseOrder(string purchaseOrderId, ApprovePurchaseOrder model)
        {
            var checkForPurchaseOrder = await _repositoryManager.PurchaseOrder.GetPurchaseOrder(purchaseOrderId, true);

            if (checkForPurchaseOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseOrderDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForPurchaseOrder.Data.Status == PurchaseOrderStatus.Completed)
            {
                return new ServiceResponseModel<GetPurchaseOrderDto>()
                {
                    Message = "Purchase Order Has Already been Can Approved",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForPurchaseOrder.Data.Items.Any(c => c.Quantity > 0 && c.Total <= 0))
            {
                return new ServiceResponseModel<GetPurchaseOrderDto>()
                {
                    Message = "Purchase Order Items Values Does Not Correspond, Please Check and Try Again",
                    Status = ResponseStatus.Failed
                };
            }
          
            checkForPurchaseOrder.Data.Status = PurchaseOrderStatus.Completed;
            checkForPurchaseOrder.Data.DateCompleted = DateTime.UtcNow;
            checkForPurchaseOrder.Data.ApprovedById = model.UserId;
            
        
            var updateResult = await _repositoryManager.PurchaseOrder.UpdatePurchaseOrder(checkForPurchaseOrder.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.ApprovePurchaseOrder, RestaurantId = checkForPurchaseOrder.Data.RestaurantId, UserId = model.UserId, PurchaseOrderId = checkForPurchaseOrder.Data.Id}, true);
            }

            return new ServiceResponseModel<GetPurchaseOrderDto>()
            {
                Data = mapper.Map<GetPurchaseOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseOrderDto>> RejectPurchaseOrder(string purchaseOrderId, ApprovePurchaseOrder model)
        {
            var checkForPurchaseOrder = await _repositoryManager.PurchaseOrder.GetPurchaseOrder(purchaseOrderId, true);

            if (checkForPurchaseOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseOrderDto>()
                {
                    Message = "Stock Request does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForPurchaseOrder.Data.Status == PurchaseOrderStatus.Completed)
            {
                return new ServiceResponseModel<GetPurchaseOrderDto>()
                {
                    Message = "Purchase Order Has Already been Can Approved",
                    Status = ResponseStatus.NotFound
                };
            }

            // if (checkForPurchaseOrder.Data.Items.Any(c => c.Quantity > 0 && c.Total <= 0))
            // {
            //     return new ServiceResponseModel<GetPurchaseOrderDto>()
            //     {
            //         Message = "Purchase Order Items Values Does Not Correspond, Please Check and Try Again",
            //         Status = ResponseStatus.Failed
            //     };
            // }
          
            checkForPurchaseOrder.Data.Status = PurchaseOrderStatus.Rejected;
            checkForPurchaseOrder.Data.DateCompleted = DateTime.UtcNow;
            checkForPurchaseOrder.Data.RejectedById = model.UserId;
            
        
            var updateResult = await _repositoryManager.PurchaseOrder.UpdatePurchaseOrder(checkForPurchaseOrder.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.RejectPurchaseOrder, RestaurantId = checkForPurchaseOrder.Data.RestaurantId, UserId = model.UserId, PurchaseOrderId = checkForPurchaseOrder.Data.Id}, true);
            }

            return new ServiceResponseModel<GetPurchaseOrderDto>()
            {
                Data = mapper.Map<GetPurchaseOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPurchaseOrderDto>>> GetAllPurchaseOrder(DateFilter model,string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetPurchaseOrderDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var purchaseOrder = await _repositoryManager.PurchaseOrder
                .GetAllPurchaseOrdersByRestaurant(model,restaurantId, false);

            return new ServiceResponseModel<List<GetPurchaseOrderDto>>()
            {
                Data = mapper.Map<List<GetPurchaseOrderDto>>(purchaseOrder.Data),
                Message = purchaseOrder.Message,
                Status = purchaseOrder.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPurchaseOrderDto>>> GetAllApprovedPurchaseOrder(DateFilter model,string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetPurchaseOrderDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var purchaseOrder = await _repositoryManager.PurchaseOrder
                .GetAllApprovedPurchaseOrdersByRestaurant(model,restaurantId, false);

            return new ServiceResponseModel<List<GetPurchaseOrderDto>>()
            {
                Data = mapper.Map<List<GetPurchaseOrderDto>>(purchaseOrder.Data),
                Message = purchaseOrder.Message,
                Status = purchaseOrder.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetPurchaseOrderDto>>> GetAllCompletedPurchaseOrder(DateFilter model,string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetPurchaseOrderDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var purchaseOrder = await _repositoryManager.PurchaseOrder
                .GetCompletedPurchaseOrders(model,restaurantId, false);

            return new ServiceResponseModel<List<GetPurchaseOrderDto>>()
            {
                Data = mapper.Map<List<GetPurchaseOrderDto>>(purchaseOrder.Data),
                Message = purchaseOrder.Message,
                Status = purchaseOrder.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetPurchaseOrderDto>> GetPurchaseOrder(string purchaseOrderId, bool trackChanges)
        {
            var result = await _repositoryManager.PurchaseOrder.GetPurchaseOrder(purchaseOrderId, trackChanges);

            return new ServiceResponseModel<GetPurchaseOrderDto>()
            {
                Data = mapper.Map<GetPurchaseOrderDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseOrderDto>> TogglePurchaseOrder(string purchaseOrderId)
        {
            var checkForPurchaseOrder = await _repositoryManager.PurchaseOrder.GetPurchaseOrder(purchaseOrderId, true);

            if (checkForPurchaseOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseOrderDto>()
                {
                    Message = "PurchaseOrder not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForPurchaseOrder.Data.IsActive = !checkForPurchaseOrder.Data.IsActive;
            var updateResult = await _repositoryManager.PurchaseOrder.UpdatePurchaseOrder(checkForPurchaseOrder.Data, true);

            return new ServiceResponseModel<GetPurchaseOrderDto>()
            {
                Data = mapper.Map<GetPurchaseOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseOrderDto>> DraftPurchaseOrder(string purchaseOrderId)
        {
            var checkForPurchaseOrder = await _repositoryManager.PurchaseOrder.GetPurchaseOrder(purchaseOrderId, true);

            if (checkForPurchaseOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseOrderDto>()
                {
                    Message = "PurchaseOrder not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForPurchaseOrder.Data.Status = PurchaseOrderStatus.Draft;
            var updateResult = await _repositoryManager.PurchaseOrder.UpdatePurchaseOrder(checkForPurchaseOrder.Data, true);

            return new ServiceResponseModel<GetPurchaseOrderDto>()
            {
                Data = mapper.Map<GetPurchaseOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetPurchaseOrderDto>> UpdatePurchaseOrder(string purchaseOrderId, UpdatePurchaseOrderDto model)
        {
            var checkForPurchaseOrder = await _repositoryManager.PurchaseOrder.GetPurchaseOrder(purchaseOrderId, true);

            if (checkForPurchaseOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetPurchaseOrderDto>()
                {
                    Message = "PurchaseOrder does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

          
            checkForPurchaseOrder.Data.Currency = model.Currency;
            checkForPurchaseOrder.Data.EffectiveDate = model.EffectiveDate;
            checkForPurchaseOrder.Data.PurchaseAgreement = model.PurchaseAgreement;
            checkForPurchaseOrder.Data.Total = model.Total;
            checkForPurchaseOrder.Data.ConfirmationDate = model.ConfirmationDate;
            checkForPurchaseOrder.Data.Status = PurchaseOrderStatus.Pending;
        

            var itemToAdd = new List<ItemPurchaseRequest>();

                foreach(var item in model.Items)
                {
                    var existingitem = await _repositoryManager.ItemRequest.GetItemRequest(item.ItemRequestId, true);
                    if (existingitem.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetPurchaseOrderDto>()
                        {
                            Message = "Item Request Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    var uOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, true);
                    if (uOM.Status == ResponseStatus.NotFound )
                    {
                        return new ServiceResponseModel<GetPurchaseOrderDto>()
                        {
                            Message = "Unit Of Measurement Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var location = await _repositoryManager.StoreLocation.GetStoreLocation(item.StoreLocationId, true);
                    if (location.Status == ResponseStatus.NotFound )
                    {
                        return new ServiceResponseModel<GetPurchaseOrderDto>()
                        {
                            Message = "Store Location Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    // var uOMR = await _repositoryManager.UnitOfMeasurementRelationship.GetUOMR(item.UnitOfMeasurementRelationshipId, true);
                    //  if (uOMR.Status == ResponseStatus.NotFound )
                    // {
                    //     return new ServiceResponseModel<GetPurchaseOrderDto>()
                    //     {
                    //         Message = "Unit Of Measurement Relationship Not Found",
                    //         Status = ResponseStatus.NotFound
                    //     };
                    // }

                    itemToAdd.Add(new ItemPurchaseRequest()
                    {
                        ItemRequestId = item.ItemRequestId,   
                        UnitOfMeasurementId = item.UnitOfMeasurementId,
                        //UnitOfMeasurementRelationshipId = item.UnitOfMeasurementRelationshipId,
                        StoreLocationId = item.StoreLocationId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Tax = item.Tax,
                        SubTotal = item.SubTotal,
                        Total = item.Total,
                    
                    });

                }
                checkForPurchaseOrder.Data.Items = itemToAdd;
                

                var costs = new List<PurchaseCost>();

                foreach (var cost in model.PurchaseCosts)
                {
                    costs.Add(new PurchaseCost()
                    {
                        PurchaseOrderId = checkForPurchaseOrder.Data.Id,
                        Description = cost.Description,
                        UnitPrice = cost.UnitPrice,
                        Tax = cost.Tax

                    });

                }

                checkForPurchaseOrder.Data.PurchaseCosts = costs;

            var updateResult = await _repositoryManager.PurchaseOrder.UpdatePurchaseOrder(checkForPurchaseOrder.Data, true);

            #region purchase order claims 
            if (updateResult.Status == ResponseStatus.Success)
            {
                var staffs =  _repositoryManager.Staff.ListAllStaff(false)
                .Where(c => c.RestaurantId == checkForPurchaseOrder.Data.RestaurantId & c.IsActive == true)
                .Where(c => c.RevenueCenterId == checkForPurchaseOrder.Data.StockRequest.DeliveryLocation.RevenueCenterId)
                .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
                .ToList();

                var emailReceivers = new List<Staff>();

                foreach (var staff in staffs)
                {
                    // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                    var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                        checkForPurchaseOrder.Data.RestaurantId, false);

                    if (checkForPurchaseOrder.Data.Total < checkForPurchaseOrder.Data.Restaurant.RestaurantSetting.PoThreshold &&getClaimsResult.Data.Any(c => c.Claim.Name == "LOWER_PO_THRESHOLD"))
                    {
                        emailReceivers.Add(staff);
                    }

                    else if (checkForPurchaseOrder.Data.Total > checkForPurchaseOrder.Data.Restaurant.RestaurantSetting.PoThreshold
                        && getClaimsResult.Data.Any(c => c.Claim.Name == "HIGHER_PO_THRESHOLD"))
                    {
                        emailReceivers.Add(staff);
                    }


                }

                if (emailReceivers is not null && checkForPurchaseOrder.Data.Total > checkForPurchaseOrder.Data.Restaurant.RestaurantSetting.PoThreshold)
                {
                    foreach (var emailReceiver in emailReceivers)
                    {
                        await _commsService.SendEmail(new SendEmailDto()
                        {
                            Message = $"Hi {emailReceiver.FirstName}, \n\n" +
                                    $"A Purchase Order {checkForPurchaseOrder.Data.Id}, has been raised which exceeds the threshold.\n" +
                                    $"Please login to approve or reject.\n" +
                                    $"Thank You",
                            Subject = "Purchase Order Notification",
                            ReciepeintAddress = emailReceiver.Email,
                            IsHtml = false
                        });
                    }
                }

                else if (emailReceivers is not null && checkForPurchaseOrder.Data.Total < checkForPurchaseOrder.Data.Restaurant.RestaurantSetting.PoThreshold)
                {
                    foreach (var emailReceiver in emailReceivers)
                    {
                        await _commsService.SendEmail(new SendEmailDto()
                        {
                            Message = $"Hi {emailReceiver.FirstName}, \n\n" +
                                    $"A Purchase Order {checkForPurchaseOrder.Data.Id}, has been raised which is below the threshold.\n" +
                                    $"Please login to view.\n" +
                                    $"Thank You",
                            Subject = "Purchase Order Notification",
                            ReciepeintAddress = emailReceiver.Email,
                            IsHtml = false
                        });
                    }
                }
            }
            #endregion




            return new ServiceResponseModel<GetPurchaseOrderDto>()
            {
                Data = mapper.Map<GetPurchaseOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
