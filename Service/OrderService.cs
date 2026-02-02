using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.ChowDeck;
using Entities.DataTransferObjects.Integrations.Embedly;
using Entities.DataTransferObjects.Integrations.FlutterWave;
using Entities.DataTransferObjects.Integrations.Mosaic;
using Entities.DataTransferObjects.Integrations.Nomba;
using Entities.DataTransferObjects.Integrations.PayStack;
using Entities.DataTransferObjects.Integrations.Synergy;
using Entities.DataTransferObjects.Integrations.Wema;

//using Entities.DataTransferObjects.Integrations.PayStack;
using Entities.NonDbModels;
using Entities.Utilities;
using Fare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ubiety.Dns.Core;

namespace Service
{
    public class OrderService : IOrderService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        private readonly IStockMovementLogService _stockMovementLog;
        private readonly IMosaicService _mosaicService;
        private readonly IPayStackService _payStackService;
        private readonly INombaService _nombaService;
        private readonly IFlutterWaveService _flutterWaveService;
        private readonly ILoyaltyService _loyaltyService;
        private readonly ICommsService _commsService;
        private readonly IWhatsappService _whatsappService;
        private readonly IWemaService _wemaService;
        private readonly IEmbedlyService _embedlyService;

        public OrderService(IRepositoryManager repositoryManager, IMapper mapper, IStockMovementLogService stockMovementLog, IMosaicService mosaic, INombaService nomba, IPayStackService payStack, IFlutterWaveService flutterWaveService, ILoyaltyService loyaltyService, ICommsService commsService, IWhatsappService whatsappService, IWemaService wemaService, IEmbedlyService embedlyService)
        {
            _stockMovementLog = stockMovementLog;
            _mosaicService = mosaic;
            _nombaService = nomba;
            _payStackService = payStack;
            _flutterWaveService = flutterWaveService;
            _loyaltyService = loyaltyService;
            _commsService = commsService;
            _whatsappService = whatsappService;
            _wemaService = wemaService;
            _repositoryManager = repositoryManager;
            _embedlyService = embedlyService;
            this.mapper = mapper;
        }


        public async Task<ServiceResponseModel<GetOrderDto>> AddOrder(AddOrderDto orderDto, bool trackChanges)
        {
            decimal totalAmount = 0;

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(orderDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(orderDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var staff = await _repositoryManager.Staff.GetStaff(orderDto.CreatedById, trackChanges);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var source = await _repositoryManager.Source.GetSource(orderDto.SourceId, trackChanges);
            if (source.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Source Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingSession =  _repositoryManager.Session.ListAllSession(trackChanges)
            .Where(c => c.DateTimeClosed == null 
            && c.Status == SessionStatus.Open.ToString())
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefault(c => c.UserId == orderDto.CreatedById);

            if (existingSession is null)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Session Not Found, Please login to restart session",
                    Status = ResponseStatus.NotFound
                };
            }

            // if (orderDto.DiscountCode is not null)
            // {
            //     var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(orderDto.DiscountCode, orderDto.RestaurantId, trackChanges);
            //     if (existingCode.Status == ResponseStatus.NotFound)
            //     {
            //         return new ServiceResponseModel<GetOrderDto>()
            //         {
            //             Message = "Applied Discount Code Not Found",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }
            // }

            

            var orderToAdd = new Order()
            {
                RestaurantId = orderDto.RestaurantId,
                GuestCount = orderDto.GuestCount,
                OrderStatus = OrderStatus.Processing,
                OrderType = orderDto.OrderType,
                CreatedById = orderDto.CreatedById,
                SalesChannel = orderDto.SalesChannel,
                RevenueCenterId = orderDto.RevenueCenterId,
                DiscountCode = null,
                CodeId = null,
                Adjustments = orderDto.Adjustments,
                Slug = await GenerateWhatsappSlug(orderDto.RestaurantId, orderDto.RevenueCenterId),
                SessionId = existingSession.Id,
                SourceId = orderDto.SourceId,
                ServiceType = orderDto.ServiceType,
                PriceListId = orderDto.PriceListId,
                Address = orderDto.Address,
                CustomerName = string.IsNullOrWhiteSpace(orderDto.CustomerName) ? "Customer" : orderDto.CustomerName,
                TaxExclusive = restaurant.Data.TaxExclusive,

                //PkgQty = orderDto.PkgQty

            }; 

            if(orderDto.OrderType == OrderType.FineDining.ToString() && orderDto.TableId is null )
            {
               return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "TableId Cannot Be Null For FineDining",
                        Status = ResponseStatus.NotFound
                    };

            }

            if(orderDto.OrderType == OrderType.FineDining.ToString() && orderDto.TableId is not null )
            {
                var table = await _repositoryManager.Table.GetTable(orderDto.TableId, trackChanges);
                if (table.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Table Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if(table.Data.TableStatus == TableStatus.Active)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Cannot Create Order On An Active Table",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TableId = orderDto.TableId;


            }
            else
            {
                orderToAdd.TableId = null;
            }
            
            var itemordersToAdd = new List<ItemOrder>();

            foreach (var item in orderDto.Items)
            {
                //var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                //var itemPackage = await _repositoryManager.ItemPackage.GetItemPackage(item.ItemPackageId, trackChanges);

                //var itemParent = await _repositoryManager.ItemParent.GetItemParent(item.ItemParentId, trackChanges);

                //var itemRecipe = await _repositoryManager.ItemRecipe.GetItemRecipe(item.ItemRecipeId, trackChanges);

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = item.Name,
                    ItemId = item.ItemId,
                    ItemClassId = item.ItemClassId,
                    ItemPackageId = item.ItemPackageId,
                    ItemParentId = item.ItemParentId,
                    ItemRecipeId = item.ItemRecipeId,
                    OriginalQuantity = item.OriginalQuantity,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    Amount = item.Amount,
                    Price = item.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = orderToAdd.SalesChannel,
                    Quantity = item.Quantity,
                    GroupingId = item.GroupingId,
                    PkgQty = item.PkgQty,
                    DiscountAmount = item.DiscountAmount,
                    DiscountCode = item.DiscountCode
                });

                var itemsTotal = item.Amount ;

                totalAmount += itemsTotal;
            }

            orderToAdd.Items = itemordersToAdd; 
            
            var movementLog = new List<StockMovementLog>();

            //orderToAdd.TotalAmount = (totalAmount * (orderToAdd.Tax/100)) + totalAmount;

            var orderTaxToAdd = new List<OrderTax>();
            decimal totalTax = 0;

            foreach (var tax in orderDto.Taxes)
            {
                var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, trackChanges);

                orderTaxToAdd.Add(new OrderTax()
                {
                    OrderId = orderToAdd.Id,   
                    TaxId = existingTax.Data.Id,
                    Amount = existingTax.Data.Amount,
                    Rate = tax.Rate
                   
                });
                
                totalTax += existingTax.Data.Amount/100;
                // totalAmount += (totalAmount * existingTax.Data.Amount/100);
            }

            orderToAdd.Taxes = orderTaxToAdd;
            if (restaurant.Data.TaxExclusive == true)
            {
                var taxedAmount = (totalAmount * totalTax);
                totalAmount += taxedAmount;
            }
            

                

            var orderChargesToAdd = new List<ChargeOrder>();

            foreach (var charge in orderDto.Charges)
            {
                var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, trackChanges);

                if (existingCharge.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "OrderCharge Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderChargesToAdd.Add(new ChargeOrder()
                {
                    OrderId = orderToAdd.Id,
                    OrderChargeId = existingCharge.Data.Id,
                    ChargeTypeId = existingCharge.Data.ChargeTypeId,
                    Amount = existingCharge.Data.Amount,
                    Name = existingCharge.Data.ChargeType.Name
                });

                totalAmount += existingCharge.Data.Amount;
            }

            orderToAdd.Charges = orderChargesToAdd;
            orderToAdd.TotalAmount = totalAmount;

            var orderChannelsToAdd = new List<OrderPaymentChannel>();

            foreach (var channel in orderDto.PaymentChannels)
            {
                
                orderChannelsToAdd.Add(new OrderPaymentChannel()
                {
                    OrderId = orderToAdd.Id,
                    RestaurantId = orderDto.RestaurantId,
                    Channel = channel.Channel,
                    AmountPaid = channel.AmountPaid
                });

            }

            orderToAdd.PaymentChannels = orderChannelsToAdd;

            //if (orderDto.OrderType == OrderType.QuickService.ToString())
            //{
            //    var transactionToAdd = new OrderTransaction()
            //    {
            //        Description = "Order Payment",
            //        RestaurantId = orderDto.RestaurantId,
            //        RevenueCenterId = orderDto.RevenueCenterId,
            //        DateCompleted = DateTime.UtcNow,
            //        IsCompleted = true,
            //        ReferenceNumber = Guid.NewGuid().ToString(),
            //        Amount = orderToAdd.TotalAmount,
            //        TransactionType = TransactionType.Credit.ToString(),
            //        SourceId = orderDto.SourceId,
            //        TransactionChannels = orderToAdd.PaymentChannels
            //    };

            //    var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
            //    if (createTransaction.Status != ResponseStatus.Success)
            //    {
            //        return new ServiceResponseModel<GetOrderDto>()
            //        {
            //            Message = "Failed To Create Transaction",
            //            Status = ResponseStatus.NotFound
            //        };
            //    }

            //    orderToAdd.TransactionId = transactionToAdd.Id;
            //}
            //else
            //{
                var transactionToAdd = new OrderTransaction()
                {
                    Description = "Order Payment",
                    RestaurantId = orderDto.RestaurantId,
                    RevenueCenterId = orderDto.RevenueCenterId,
                    //DateCompleted = DateTime.UtcNow,
                    ReferenceNumber = Guid.NewGuid().ToString(),
                    Amount = orderToAdd.TotalAmount,
                    TransactionType = TransactionType.Credit.ToString(),
                    SourceId = orderDto.SourceId,
                    TransactionChannels = orderToAdd.PaymentChannels, 
                };

                var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
                if (createTransaction.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Failed To Create Transaction",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TransactionId = transactionToAdd.Id;
          

            var createResult = await _repositoryManager.Order
            .AddOrder(orderToAdd, trackChanges);

            #region Item and Stock Control
            var restaurantSetting = restaurant.Data.RestaurantSetting;
            var stockControl = revenueCenter.Data.StockControl;

            if (stockControl == true)
            {
                foreach(var itemSale in orderToAdd.Items)
                {
                    if (itemSale.ItemId is not null)
                    {
                        var stock = await _stockMovementLog.StockControl(orderToAdd.RevenueCenterId, itemSale, restaurantSetting, itemSale.Quantity, trackChanges);
                        if (stock.Status != ResponseStatus.Success)
                        {
                            return new ServiceResponseModel<GetOrderDto>()
                                {
                                    Message = stock.Message,
                                    Status = ResponseStatus.Failed
                                };   
                        }
                        else if(stock.Status == ResponseStatus.Success)
                        {
                            movementLog.AddRange(stock.Data);

                        }
                        else
                        {
                            return new ServiceResponseModel<GetOrderDto>()
                            {
                                Message = "Stock Item Not Available",
                                Status = ResponseStatus.Failed
                            };   
                        }


                    }
                    
                }

                await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, trackChanges);
            }




            #endregion

            #region log 

            var orderLog = new OrderLog()
            {
                RestaurantId = createResult.Data.RestaurantId,
                RevenueCenterId = createResult.Data.RevenueCenterId,
                OrderId = createResult.Data.Id,
                OrderDate = DateTime.UtcNow,
                Activity = "Order Created",
                StaffId = createResult.Data.CreatedById


            };

            await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);
            #endregion



            if (orderDto.OrderType == OrderType.FineDining.ToString() && orderDto.TableId is not null)
            {

                var tableUpdate = await _repositoryManager.Table.GetTable(orderDto.TableId, trackChanges);
                tableUpdate.Data.TableStatus = TableStatus.Active;

                var updateTable = await _repositoryManager.Table.UpdateTable(tableUpdate.Data, true);

            }


            return new ServiceResponseModel<GetOrderDto>()
                {
                    Data = mapper.Map<GetOrderDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };


        }

        public async Task<ServiceResponseModel<GetOrderDto>> OrderNoSession(AddOrderDto orderDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(orderDto.RestaurantId, trackChanges);
            decimal totalAmount = 0;

            var source = await _repositoryManager.Source.GetSource(orderDto.SourceId, trackChanges);
            if (source.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Source Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            

            var orderToAdd = new Order()
            {
                RestaurantId = orderDto.RestaurantId,
                GuestCount = orderDto.GuestCount,
                OrderStatus = OrderStatus.Processing,
                OrderType = orderDto.OrderType,
                CreatedById = orderDto.CreatedById,
                SalesChannel = orderDto.SalesChannel,
                RevenueCenterId = orderDto.RevenueCenterId,
                DiscountCode = null,
                CodeId = null,
                Adjustments = orderDto.Adjustments,
                Slug = await GenerateWhatsappSlug(orderDto.RestaurantId, orderDto.RevenueCenterId),
                SessionId = null
                
            }; 

            if(orderDto.OrderType == OrderType.FineDining.ToString() && orderDto.TableId is null )
            {
               return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "TableId Cannot Be Null For FineDining",
                        Status = ResponseStatus.NotFound
                    };

            }

            if(orderDto.OrderType == OrderType.FineDining.ToString() && orderDto.TableId is not null )
            {
                var table = await _repositoryManager.Table.GetTable(orderDto.TableId, trackChanges);
                if (table.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Table Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TableId = orderDto.TableId;


            }
            else
            {
                orderToAdd.TableId = null;
            }
            
            var itemordersToAdd = new List<ItemOrder>();

            foreach (var item in orderDto.Items)
            {
                var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                var itemPackage = await _repositoryManager.ItemPackage.GetItemPackage(item.ItemPackageId, trackChanges);

                var itemParent = await _repositoryManager.ItemParent.GetItemParent(item.ItemParentId, trackChanges);

                var itemRecipe = await _repositoryManager.ItemRecipe.GetItemRecipe(item.ItemRecipeId, trackChanges);

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = item.Name,
                    ItemId = item.ItemId,
                    ItemClassId = null,
                    ItemPackageId = item.ItemPackageId,
                    ItemParentId = item.ItemParentId,
                    ItemRecipeId = item.ItemRecipeId,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    Amount = item.Amount,
                    Price = item.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = orderToAdd.SalesChannel,
                    Quantity = item.Quantity,
                    OriginalQuantity = item.OriginalQuantity,
                    GroupingId = item.GroupingId
                });

                var itemsTotal = item.Amount ;

                totalAmount += itemsTotal;
            }

            orderToAdd.Items = itemordersToAdd;
            //orderToAdd.TotalAmount = (totalAmount * (orderToAdd.Tax/100)) + totalAmount;

            var orderTaxToAdd = new List<OrderTax>();
            decimal totalTax = 0;

            foreach (var tax in orderDto.Taxes)
            {
                var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, trackChanges);

                orderTaxToAdd.Add(new OrderTax()
                {
                    OrderId = orderToAdd.Id,   
                    TaxId = existingTax.Data.Id,
                    Amount = tax.Amount

                });
                
                totalTax += existingTax.Data.Amount/100;
                // totalAmount += (totalAmount * existingTax.Data.Amount/100);
            }

            orderToAdd.Taxes = orderTaxToAdd;
            if (restaurant.Data.TaxExclusive == true)
            {
                var taxedAmount = (totalAmount * totalTax);
                totalAmount += taxedAmount;
            }
            

                

            var orderChargesToAdd = new List<ChargeOrder>();

            foreach (var charge in orderDto.Charges)
            {
                var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, trackChanges);

                if (existingCharge.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "OrderCharge Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderChargesToAdd.Add(new ChargeOrder()
                {
                    OrderId = orderToAdd.Id,
                    OrderChargeId = existingCharge.Data.Id,
                    ChargeTypeId = existingCharge.Data.ChargeTypeId,
                    Amount = existingCharge.Data.Amount,
                    Name = existingCharge.Data.ChargeType.Name
                });

                totalAmount += existingCharge.Data.Amount;
            }

            orderToAdd.Charges = orderChargesToAdd;
            orderToAdd.TotalAmount = totalAmount;

            var orderChannelsToAdd = new List<OrderPaymentChannel>();

            foreach (var channel in orderDto.PaymentChannels)
            {
                
                orderChannelsToAdd.Add(new OrderPaymentChannel()
                {
                    OrderId = orderToAdd.Id,
                    RestaurantId = orderDto.RestaurantId,
                    Channel = channel.Channel,
                    AmountPaid = channel.AmountPaid
                });

            }

            orderToAdd.PaymentChannels = orderChannelsToAdd;

                var transactionToAdd = new OrderTransaction()
                {
                    Description = "Order Payment",
                    RestaurantId = orderDto.RestaurantId,
                    RevenueCenterId = orderDto.RevenueCenterId,
                    //DateCompleted = DateTime.UtcNow,
                    ReferenceNumber = Guid.NewGuid().ToString(),
                    Amount = orderToAdd.TotalAmount,
                    TransactionType = TransactionType.Credit.ToString(),
                    SourceId = orderDto.SourceId,
                    TransactionChannels = orderToAdd.PaymentChannels
                };

                var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
                if (createTransaction.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Failed To Create Transaction",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TransactionId = transactionToAdd.Id;
          

            var createResult = await _repositoryManager.Order
            .AddOrder(orderToAdd, trackChanges);

           

            if (orderDto.OrderType == OrderType.FineDining.ToString() && orderDto.TableId is not null)
            {

                var tableUpdate = await _repositoryManager.Table.GetTable(orderDto.TableId, trackChanges);
                tableUpdate.Data.TableStatus = TableStatus.Active;

                var updateTable = await _repositoryManager.Table.UpdateTable(tableUpdate.Data, true);

            }


            return new ServiceResponseModel<GetOrderDto>()
                {
                    Data = mapper.Map<GetOrderDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };


        }

        public async Task<ServiceResponseModel<PayStackOrderResponse>> WebOrder(WebOrderDto orderDto, bool trackChanges)
        {
            decimal totalAmount = 0;

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(orderDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (restaurant.Data.DeliveryEnd >= DateTime.UtcNow)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = $"Delivery Hours Close By {DateTime.UtcNow}",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(orderDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            // var staff = await _repositoryManager.Staff.GetStaff(orderDto.CreatedById, trackChanges);
            // if (staff.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetOrderDto>()
            //     {
            //         Message = "Staff Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var source = await _repositoryManager.Source.GetSource(orderDto.SourceId, trackChanges);
            if (source.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = "Source Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }



            var orderToAdd = new Order()
            {
                RestaurantId = orderDto.RestaurantId,
                GuestCount = orderDto.GuestCount,
                OrderStatus = OrderStatus.Processing,
                OrderType = orderDto.OrderType,
                CreatedById = orderDto.CreatedById,
                SalesChannel = orderDto.SalesChannel,
                RevenueCenterId = orderDto.RevenueCenterId,
                DiscountCode = null,
                CodeId = null,
                Adjustments = orderDto.Adjustments,
                Slug = await GenerateWhatsappSlug(orderDto.RestaurantId, orderDto.RevenueCenterId),
                SessionId = null,
                SourceId = orderDto.SourceId,
                ServiceType = orderDto.ServiceType,
                TableId = null,
                PhoneNumber = orderDto.PhoneNumber,
                CustomerName = string.IsNullOrWhiteSpace(orderDto.Name) ? "Customer" : orderDto.Name,
                Address = orderDto.Address,
                Instructions = orderDto.Instructions,
                FriendNumber = orderDto.FriendNumber,
                FriendAddress = orderDto.FriendAddress,
                FriendName = orderDto.FriendName,
                OrderTime = orderDto.OrderTime,
                Email = orderDto.Email,
                TaxExclusive = restaurant.Data.TaxExclusive,

            }; 
            
            var itemordersToAdd = new List<ItemOrder>();
            var discnt = new DiscountCode (); 

            foreach (var item in orderDto.Items)
            {
                if (item.DiscountCode!= null)
                {
                    var disc = await _repositoryManager.DiscountCode.GetDiscountCodeByCode(item.DiscountCode, trackChanges);
                    if(disc.Status == ResponseStatus.Success)
                    {
                        discnt = disc.Data;
                    }
                }

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = item.Name,
                    ItemId = item.ItemId,
                    ItemClassId = item.ItemClassId,
                    ItemPackageId = item.ItemPackageId,
                    ItemParentId = item.ItemParentId,
                    ItemRecipeId = item.ItemRecipeId,
                    OriginalQuantity = item.OriginalQuantity,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    Amount = item.Amount,
                    Price = item.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = orderToAdd.SalesChannel,
                    Quantity = item.Quantity,
                    PkgQty = item.PkgQty,
                    GroupingId = item.GroupingId,
                    DiscountAmount = item.DiscountAmount,
                    CodeId = item.DiscountCode != null? discnt.Id : null,
                    DiscountCode = item.DiscountCode,
                    IsDiscounted = item.DiscountCode != null
                });

                var itemsTotal = item.Amount;

                totalAmount += itemsTotal;
            }

            orderToAdd.Items = itemordersToAdd; 
    

            var orderTaxToAdd = new List<OrderTax>();
            decimal totalTax = 0;

            foreach (var tax in orderDto.Taxes)
            {
                var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, trackChanges);

                orderTaxToAdd.Add(new OrderTax()
                {
                    OrderId = orderToAdd.Id,   
                    TaxId = existingTax.Data.Id,
                    Amount = tax.Amount,
                    Rate = tax.Rate

                });
                
                totalTax += existingTax.Data.Amount/100;
                // totalAmount += (totalAmount * existingTax.Data.Amount/100);
            }

            orderToAdd.Taxes = orderTaxToAdd;

            if(restaurant.Data.TaxExclusive == true)
            {
                var taxedAmount = (totalAmount * totalTax);
                totalAmount +=  taxedAmount;
            }
           
            

                

            var orderChargesToAdd = new List<ChargeOrder>();

            foreach (var charge in orderDto.Charges)
            {
                var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, trackChanges);

                if (existingCharge.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        Message = "Order Charge Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                decimal chargeAmt = existingCharge.Data.Amount;

                if (existingCharge.Data.EffectiveDay == DateTime.UtcNow.DayOfWeek)
                {
                    chargeAmt = existingCharge.Data.DayAmount;

                }

                orderChargesToAdd.Add(new ChargeOrder()
                {
                    OrderId = orderToAdd.Id,
                    OrderChargeId = existingCharge.Data.Id,
                    ChargeTypeId = existingCharge.Data.ChargeTypeId,
                    Amount = chargeAmt,
                    Name = existingCharge.Data.ChargeType.Name
                });

                totalAmount += chargeAmt;
            }

            orderToAdd.Charges = orderChargesToAdd;

            #region Loyalty

            if (orderDto.PhoneNumber != ""  && orderDto.LoyaltyPoints > 0)
            {
                var checkValid = await _repositoryManager.LoyaltyConfig.GetValidLoyaltyConfigByRes(orderToAdd.RestaurantId, true);
                if (checkValid != null)
                {

                    var loyalty = await _repositoryManager.LoyaltyRev.ListLoyalty(true)
                    .Include(c => c.LoyaltyConfig)
                    .FirstOrDefaultAsync(c => c.RevenueCenterId == orderToAdd.RevenueCenterId);

                    if (loyalty == null)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Revenue Center Does Not Have Loyalty",
                            Status = ResponseStatus.NotFound
                        };
                    }


                    var customer = await _repositoryManager.Customer.GetCustomerByPhone(orderToAdd.RestaurantId, orderDto.PhoneNumber, true);
                    if (customer.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Customer Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var custLoyalty = await _repositoryManager.Loyalty.GetLoyaltyByCustomer(customer.Data.Id, orderToAdd.RestaurantId, true);

                    if (custLoyalty.Status == ResponseStatus.NotFound)
                    {
                        var loyaltyToCreate = new Loyalty()
                        {
                            RestaurantId = orderToAdd.RestaurantId,
                            CustomerId = customer.Data.Id,
                            Points = loyalty.PointsToAllocate,
                            HasLimit = false,
                            MinSpend = 0
                        };

                        await _repositoryManager.Loyalty.AddLoyalty(loyaltyToCreate, true);


                        //customer.Data.LoyaltyId = loyaltyToCreate.Data.Id;

                        //await _repositoryManager.Customer.UpdateCustomer(customer.Data, true);
                    }
                    else
                    {
                        if (loyalty.MinSpend < totalAmount)
                        {
                            custLoyalty.Data.Points += (totalAmount / loyalty.MinSpend) * loyalty.PointsToAllocate;

                            await _repositoryManager.Loyalty.UpdateLoyalty(custLoyalty.Data, true);
                        }

                        if (orderDto.LoyaltyPoints > custLoyalty.Data.Points)
                        {
                            return new ServiceResponseModel<PayStackOrderResponse>()
                            {
                                Message = $"Customer Does Not Have Enough Points {custLoyalty.Data.Points}",
                                Status = ResponseStatus.Failed
                            };
                        }

                        decimal loyaltyValue = loyalty.LoyaltyValue * orderDto.LoyaltyPoints;

                        totalAmount -= loyaltyValue;

                        orderToAdd.PointsUsed = orderDto.LoyaltyPoints;

                        orderToAdd.PointsValue = loyaltyValue;

                    }
                }


            }



            #endregion


            

            if (orderDto.DiscountCode is not null)
            {
                decimal discAmt = 0;
                var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(orderDto.DiscountCode, orderDto.RestaurantId, true);
                if (existingCode.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        Message = "Applied Discount Code Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (existingCode.Data.DiscountUseType == DiscountUseType.Amount.ToString())
                {
                    discAmt = existingCode.Data.Amount;
                    totalAmount -= discAmt;

                }
                else if (existingCode.Data.DiscountUseType == DiscountUseType.Percent.ToString())
                {
                    discAmt = existingCode.Data.Value / 100;
                    var discount = totalAmount * discAmt;
                    totalAmount -= discount;
                }

                orderToAdd.TotalAmount = totalAmount;


                orderToAdd.DiscountAmount = orderDto.DiscountAmount;
                orderToAdd.DiscountCode = orderDto.DiscountCode;
                orderToAdd.CodeId = existingCode.Data.Id;
                //checkForOrder.Data.VoidedById = model.AuthById;
                orderToAdd.IsDiscounted = true;
                //totalAmount += checkForOrder.Data.TotalAmount - model.DiscountAmount;  
                //totalAmount -= model.DiscountAmount;
            }

            orderToAdd.TotalAmount = totalAmount;

            var orderChannelsToAdd = new List<OrderPaymentChannel>();

            foreach (var channel in orderDto.PaymentChannels)
            {
                
                orderChannelsToAdd.Add(new OrderPaymentChannel()
                {
                    OrderId = orderToAdd.Id,
                    RestaurantId = orderDto.RestaurantId,
                    Channel = channel.Channel,
                    AmountPaid = channel.AmountPaid,
                    TransactionId = orderToAdd.TransactionId,
                    TransactionType = TransactionType.Credit.ToString()
                });

            }

            orderToAdd.PaymentChannels = orderChannelsToAdd;


            var customChannelToAdd = new List<CustomOrderChannel>();

            foreach( var custom in orderDto.CustomChannels)
            {
                var channel = await _repositoryManager.CustomChannel.GetCustomChannel(custom.CustomChannelId, true);
                if (channel.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<PayStackOrderResponse> ()
                    {
                        Message = "Custom Channel Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                customChannelToAdd.Add(new CustomOrderChannel()
                {
                    OrderId = orderToAdd.Id,
                    Name = channel.Data.Name,
                    Percentage = custom.Percentage,
                    Description = channel.Data.Description,
                    CustomChannelId = channel.Data.Id,
                    Amount = custom.Amount

                });
            }

            orderToAdd.CustomChannels = customChannelToAdd;

                var transactionToAdd = new OrderTransaction()
                {
                    Description = "Web Order Payment",
                    RestaurantId = orderDto.RestaurantId,
                    RevenueCenterId = orderDto.RevenueCenterId,
                    //DateCompleted = DateTime.UtcNow,
                    ReferenceNumber = Guid.NewGuid().ToString(),
                    Amount = orderToAdd.TotalAmount,
                    TransactionType = TransactionType.Credit.ToString(),
                    SourceId = orderDto.SourceId,
                    TransactionChannels = orderToAdd.PaymentChannels, 
                };

                //var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
                //if (createTransaction.Status != ResponseStatus.Success)
                //{
                //    return new ServiceResponseModel<GetOrderDto>()
                //    {
                //        Message = "Failed To Create Transaction",
                //        Status = ResponseStatus.NotFound
                //    };
                //}

                //orderToAdd.TransactionId = transactionToAdd.Id;
          

            var createResult = await _repositoryManager.Order
            .AddOrder(orderToAdd, trackChanges);
            
            var movementLog = new List<StockMovementLog>();

            #region Item and Stock Control
            var restaurantSetting = restaurant.Data.RestaurantSetting;
            var stockControl = revenueCenter.Data.StockControl;

            if (stockControl == true)
            {
                foreach(var itemSale in orderToAdd.Items)
                {
                    if (itemSale.ItemId is not null)
                    {
                        var stock = await _stockMovementLog.StockControl(orderToAdd.RevenueCenterId, itemSale, restaurantSetting, itemSale.Quantity, trackChanges);
                        if (stock.Status != ResponseStatus.Success)
                        {
                            return new ServiceResponseModel<PayStackOrderResponse>()
                                {
                                    Message = stock.Message,
                                    Status = ResponseStatus.Failed
                                };   
                        }
                        else if(stock.Status == ResponseStatus.Success)
                        {
                            movementLog.AddRange(stock.Data);

                        }
                        else
                        {
                            return new ServiceResponseModel<PayStackOrderResponse>()
                            {
                                Message = "Stock Item Not Available",
                                Status = ResponseStatus.Failed
                            };   
                        }


                    }
                    
                }

                // foreach (var log in movementLog)
                // {
                //     var add = await _repositoryManager.StockMovementLog.AddStockMovementLog(log, trackChanges);
                // }

                await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, trackChanges);
            }
            

            
            
            #endregion

            var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
            if (createTransaction.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = "Failed To Create Transaction",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                createResult.Data.TransactionId = createTransaction.Data.Id;

                await _repositoryManager.Order.UpdateOrder(createResult.Data, true);
            }

            if(createResult.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        
                        Message = "Failed To Create Order",
                        Status = ResponseStatus.Failed
                    };


                }

            var resSetting = restaurant.Data.RestaurantSetting;

            foreach(var channel in orderDto.CustomChannels)
            {
                if (channel.Name.ToLower() == "sterling bank")
                {
                    //Add 5 Percent  delivery
                    // totalAmount += (totalAmount  - CD DELIVERY);

                    var fiAccount = await _repositoryManager.NombaAccount.GetNombaAccountByRes("b540d3bc-9bb4-43ab-9c7b-5869c51a9d76", trackChanges);
                    if (fiAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {

                            Message = "FI Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var embedlyAccount = await _repositoryManager.EmbedlyRevCenter.GetEmbedlyRevCenter(revenueCenter.Data.Id, trackChanges);
                    if (embedlyAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Embedly Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var sterling = await _embedlyService.CheckoutWallet( new CheckOutWalletDto ()
                    {
                        OrganizationId = fiAccount.Data.OrganizationId,
                        OrganizationPrefixMappingId = embedlyAccount.Data.OrganizationMappingId,
                        ExpectedAmount = orderToAdd.TotalAmount,
                        ExpiryDurationMinutes = 30

                        
                    });

                    if (sterling.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Payment Initialization Failed",
                            Status = ResponseStatus.Failed
                        };
                    }

                    var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
                        if (trans.Status == ResponseStatus.Success)
                        {
                            trans.Data.ReferenceNumber = sterling.Data.CheckoutRef;
                            await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

                        }

                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        Data = new PayStackOrderResponse()
                        {
                            OrderId = createResult.Data.Id,
                            //checkoutLink = sterling.Data.checkoutUrl,
                            //message = sterling.Data,
                            orderReference = sterling.Data.CheckoutRef,
                            paymentAccount = sterling.Data.walletNumber,
                            bankName = "Sterling Bank",
                            expectedAmount = sterling.Data.ExpectedAmount,
                            accountName = sterling.Data.walletName
                        },
                        Message = "Success",
                        Status = ResponseStatus.Success
                    };
                }

               else if (channel.Name ==  "Paystack")
                {
                    var nombaAccount = await _repositoryManager.NombaRevenueCenter.GetNombaRevenueCenter(revenueCenter.Data.Id, trackChanges);
                    if(nombaAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                            {   
                                Message = "Paystack Account Not Found",
                                Status = ResponseStatus.NotFound
                            };
                    }

                    var paystack = await _payStackService.InitializePayment(nombaAccount.Data.NombaAccountId, new PaymentRequest()
                    {
                        Email = orderToAdd.Email,
                        Amount = (int)(orderToAdd.TotalAmount * 100),
                        Metadata = new Metadata() { TransactionId = createResult.Data.TransactionId },
                        callback_url = $"{orderDto.callback_url}/order/my-orders/{orderToAdd.Slug}"

                    });

                    if (paystack is null)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Failed To Create Order",
                            Status = ResponseStatus.Failed
                        };
                    }


                    if (paystack.Status == ResponseStatus.Success)
                    {
                        var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
                        if (trans.Status == ResponseStatus.Success)
                        {
                            trans.Data.ReferenceNumber = paystack.Data.reference;
                            await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

                        }

                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Data = new PayStackOrderResponse()
                            {
                                OrderId = createResult.Data.Id,
                                checkoutLink = paystack.Data.authorization_url,
                                message = paystack.Data.Message,
                                orderReference = paystack.Data.reference
                            },
                            Message = "Success",
                            Status = ResponseStatus.Success
                        };
                    }

                }
                else if (channel.Name == "Nomba")
                {

                    var nombaAccount = await _repositoryManager.NombaRevenueCenter.GetNombaRevenueCenter(revenueCenter.Data.Id, trackChanges);
                    if (nombaAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {

                            Message = "Nomba Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var fiAccount = await _repositoryManager.NombaAccount.GetNombaAccountByRes("b540d3bc-9bb4-43ab-9c7b-5869c51a9d76", trackChanges);
                    if (fiAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {

                            Message = "FI Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var nomba = await _nombaService.InitializePayment(fiAccount.Data.AccountId, fiAccount.Data.ClientId, fiAccount.Data.ClientSecret, new InitializeNombaTransactionRequest ()
                    {
                        order = new NombaTransaction ()
                        {
                            orderReference = createResult.Data.TransactionId,
                            callbackUrl = $"{orderDto.callback_url}/order/my-orders/{orderToAdd.Slug}",
                            customerEmail = orderToAdd.Email,
                            amount = orderToAdd.TotalAmount,
                            currency = resSetting.CurrencyCode.ToString(),
                            accountId = nombaAccount.Data.SubAccountId//nombaAccount.IsSubAccount ? nombaAccount.AccountId : ""
                        }


                    });

                    if (nomba is null)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Failed To Create Order",
                            Status = ResponseStatus.Failed
                        };
                    }


                    if (nomba.Status == ResponseStatus.Success)
                    {
                        var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
                        if (trans.Status == ResponseStatus.Success)
                        {
                            trans.Data.ReferenceNumber = nomba.Data.orderReference;
                            await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

                        }

                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Data = new PayStackOrderResponse()
                            {
                                OrderId = createResult.Data.Id,
                                checkoutLink = nomba.Data.checkoutLink,
                                message = nomba.Data.message,
                                orderReference = nomba.Data.orderReference
                            },
                            Message = "Success",
                            Status = ResponseStatus.Success
                        };


                    }


                }
            }

            #region log 

            var orderLog = new OrderLog()
            {
                RestaurantId = createResult.Data.RestaurantId,
                RevenueCenterId = createResult.Data.RevenueCenterId,
                OrderId = createResult.Data.Id,
                OrderDate = DateTime.UtcNow,
                Activity = "Order Created",
                StaffId = createResult.Data.CreatedById


            };

            await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);
            #endregion

            

            // var nombaAccount = await _repositoryManager.NombaRevenueCenter.GetNombaRevenueCenter(revenueCenter.Data.Id, trackChanges);
            // if(nombaAccount.Status != ResponseStatus.Success)
            // {
            //     return new ServiceResponseModel<PayStackOrderResponse>()
            //         {

            //             Message = "Nomba Account Not Found",
            //             Status = ResponseStatus.NotFound
            //         };
            // }

            // var nomba = await _nombaService.InitializePayment(new InitializeNombaTransactionRequest ()
            // {
            //     order = new NombaTransaction ()
            //     {
            //         orderReference = createResult.Data.TransactionId,
            //         callbackUrl = $"{orderDto.callback_url}/order/my-orders/{orderToAdd.Slug}",
            //         customerEmail = orderToAdd.Email,
            //         amount = orderToAdd.TotalAmount,
            //         currency = resSetting.CurrencyCode.ToString(),
            //         accountId = nombaAccount.Data.SubAccountId//nombaAccount.IsSubAccount ? nombaAccount.AccountId : ""
            //     }


            // });

            // if (nomba is null)
            // {
            //     return new ServiceResponseModel<PayStackOrderResponse>()
            //     {
            //         Message = "Failed To Create Order",
            //         Status = ResponseStatus.Failed
            //     };
            // }


            //         if (nomba.Status == ResponseStatus.Success)
            //         {
            //             var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
            //             if (trans.Status == ResponseStatus.Success)
            //             {
            //                 trans.Data.ReferenceNumber = nomba.Data.orderReference;
            //                 await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

            //             }

            //             return new ServiceResponseModel<PayStackOrderResponse>()
            //             {
            //                 Data = new PayStackOrderResponse()
            //                 {
            //                     OrderId = createResult.Data.Id,
            //                     checkoutLink = nomba.Data.checkoutLink,
            //                     message = nomba.Data.message,
            //                     orderReference = nomba.Data.orderReference
            //                 },
            //                 Message = "Success",
            //                 Status = ResponseStatus.Success
            //             };


            //         }

            //CHOWDECK DELIVERY HERE 

            return new ServiceResponseModel<PayStackOrderResponse>()
            {
                Data = mapper.Map<PayStackOrderResponse>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };


        }

        public async Task<ServiceResponseModel<PayStackOrderResponse>> WhatsappOrder(WhatsappOrderDto orderDto, bool trackChanges)
        {
            decimal totalAmount = 0;

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(orderDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // if (restaurant.Data.DeliveryEnd >= DateTime.UtcNow)
            // {
            //     return new ServiceResponseModel<PayStackOrderResponse>()
            //     {
            //         Message = $"Delivery Hours Close By {DateTime.UtcNow}",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(orderDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            // var staff = await _repositoryManager.Staff.GetStaff(orderDto.CreatedById, trackChanges);
            // if (staff.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetOrderDto>()
            //     {
            //         Message = "Staff Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var source = await _repositoryManager.Source.GetSource(orderDto.SourceId, trackChanges);
            if (source.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = "Source Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // Append First 6 Digits of rev center id for unique paystack customers 
            var emailApp = orderDto.Email; //orderDto.RevenueCenterId.Substring(0, 6) + orderDto.Email;



            var orderToAdd = new Order()
            {
                RestaurantId = orderDto.RestaurantId,
                GuestCount = 1,
                OrderStatus = OrderStatus.Processing,
                OrderType = "QuickService",
                CreatedById = orderDto.CreatedById,
                SalesChannel = "Whatsapp",
                RevenueCenterId = orderDto.RevenueCenterId,
                DiscountCode = null,
                CodeId = null,
                Adjustments = orderDto.Adjustments,
                Slug = await GenerateWhatsappSlug(orderDto.RestaurantId, orderDto.RevenueCenterId),
                SessionId = null,
                SourceId = orderDto.SourceId,
                ServiceType = orderDto.ServiceType,
                TableId = null,
                PhoneNumber = orderDto.PhoneNumber,
                CustomerName = string.IsNullOrWhiteSpace(orderDto.CustomerName) ? "Customer" : orderDto.CustomerName,
                Address = orderDto.Address,
                Instructions = "",
                FriendNumber = "",
                FriendAddress = "",
                FriendName = "",
                OrderTime = null,
                Email = emailApp,
                TaxExclusive = restaurant.Data.TaxExclusive,
                ThirdPartyDelivery = orderDto.ThirdPartyDelivery,
                ThirdPartyDeliveryFee = orderDto.ThirdPartyDeliveryFee,
                FeeId = orderDto.FeeId

            }; 
            
            var itemordersToAdd = new List<ItemOrder>();
            var discnt = new DiscountCode (); 

            foreach (var item in orderDto.Items)
            {
                if (item.DiscountCode!= null)
                {
                    var disc = await _repositoryManager.DiscountCode.GetDiscountCodeByCode(item.DiscountCode, trackChanges);
                    if(disc.Status == ResponseStatus.Success)
                    {
                        discnt = disc.Data;
                    }
                }

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = item.Name,
                    ItemId = item.ItemId,
                    ItemClassId = item.ItemClassId,
                    ItemPackageId = item.ItemPackageId,
                    ItemParentId = item.ItemParentId,
                    ItemRecipeId = item.ItemRecipeId,
                    OriginalQuantity = item.OriginalQuantity,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    Amount = item.Amount,
                    Price = item.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = "Whatsapp",
                    Quantity = item.Quantity,
                    PkgQty = item.PkgQty, 
                    GroupingId = item.GroupingId,
                    DiscountAmount = item.DiscountAmount,
                    CodeId = item.DiscountCode != null? discnt.Id : null,
                    DiscountCode = item.DiscountCode,
                    IsDiscounted = item.DiscountCode != null
                });

                var itemsTotal = item.Amount;

                totalAmount += itemsTotal;
            }

            orderToAdd.Items = itemordersToAdd; 
    

            var orderTaxToAdd = new List<OrderTax>();
            decimal totalTax = 0;

            foreach (var tax in orderDto.Taxes)
            {
                var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, trackChanges);
                if (existingTax.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        Message = "Tax not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderTaxToAdd.Add(new OrderTax()
                {
                    OrderId = orderToAdd.Id,
                    TaxId = existingTax.Data.Id,
                    Amount = existingTax.Data.Amount,
                    Rate = tax.Rate

                });
                
                totalTax += existingTax.Data.Amount/100;
                // totalAmount += (totalAmount * existingTax.Data.Amount/100);
            }

            orderToAdd.Taxes = orderTaxToAdd;

            if(restaurant.Data.TaxExclusive)
            {
                var taxedAmount = (totalAmount * totalTax);
                totalAmount +=  taxedAmount;
            }
           
                

            var orderChargesToAdd = new List<ChargeOrder>();

            foreach (var charge in orderDto.Charges)
            {
                var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, trackChanges);

                if (existingCharge.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        Message = "Order Charge Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderChargesToAdd.Add(new ChargeOrder()
                {
                    OrderId = orderToAdd.Id,
                    OrderChargeId = existingCharge.Data.Id,
                    ChargeTypeId = existingCharge.Data.ChargeTypeId,
                    Amount = existingCharge.Data.Amount,
                    Name = existingCharge.Data.ChargeType.Name
                });

                totalAmount += existingCharge.Data.Amount;
            }

            orderToAdd.Charges = orderChargesToAdd;

            #region Loyalty

            if (orderDto.PhoneNumber != ""  && orderDto.LoyaltyPoints > 0)
            {
                var checkValid = await _repositoryManager.LoyaltyConfig.GetValidLoyaltyConfigByRes(orderToAdd.RestaurantId, true);
                if (checkValid != null)
                {

                    var loyalty = await _repositoryManager.LoyaltyRev.ListLoyalty(true)
                    .Include(c => c.LoyaltyConfig)
                    .FirstOrDefaultAsync(c => c.RevenueCenterId == orderToAdd.RevenueCenterId);

                    if (loyalty == null)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Revenue Center Does Not Have Loyalty",
                            Status = ResponseStatus.NotFound
                        };
                    }


                    var customer = await _repositoryManager.Customer.GetCustomerByPhone(orderToAdd.RestaurantId, orderDto.PhoneNumber, true);
                    if (customer.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Customer Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var custLoyalty = await _repositoryManager.Loyalty.GetLoyaltyByCustomer(customer.Data.Id, orderToAdd.RestaurantId, true);

                    if (custLoyalty.Status == ResponseStatus.NotFound)
                    {
                        var loyaltyToCreate = new Loyalty()
                        {
                            RestaurantId = orderToAdd.RestaurantId,
                            CustomerId = customer.Data.Id,
                            Points = loyalty.PointsToAllocate,
                            HasLimit = false,
                            MinSpend = 0
                        };

                        await _repositoryManager.Loyalty.AddLoyalty(loyaltyToCreate, true);


                        //customer.Data.LoyaltyId = loyaltyToCreate.Data.Id;

                        //await _repositoryManager.Customer.UpdateCustomer(customer.Data, true);
                    }
                    else
                    {
                        if (loyalty.MinSpend < totalAmount)
                        {
                            custLoyalty.Data.Points += (totalAmount / loyalty.MinSpend) * loyalty.PointsToAllocate;

                            await _repositoryManager.Loyalty.UpdateLoyalty(custLoyalty.Data, true);
                        }

                        if (orderDto.LoyaltyPoints > custLoyalty.Data.Points)
                        {
                            return new ServiceResponseModel<PayStackOrderResponse>()
                            {
                                Message = $"Customer Does Not Have Enough Points {custLoyalty.Data.Points}",
                                Status = ResponseStatus.Failed
                            };
                        }

                        decimal loyaltyValue = loyalty.LoyaltyValue * orderDto.LoyaltyPoints;

                        totalAmount -= loyaltyValue;

                        orderToAdd.PointsUsed = orderDto.LoyaltyPoints;

                        orderToAdd.PointsValue = loyaltyValue;

                    }
                }


            }



            #endregion


            

            if (orderDto.DiscountCode is not null)
            {
                decimal discAmt = 0;
                var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(orderDto.DiscountCode, orderDto.RestaurantId, true);
                if (existingCode.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        Message = "Applied Discount Code Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (existingCode.Data.DiscountUseType == DiscountUseType.Amount.ToString())
                {
                    discAmt = existingCode.Data.Amount;
                    totalAmount -= discAmt;

                }
                else if (existingCode.Data.DiscountUseType == DiscountUseType.Percent.ToString())
                {
                    discAmt = existingCode.Data.Value / 100;
                    var discount = totalAmount * discAmt;
                    totalAmount -= discount;
                }

                orderToAdd.TotalAmount = totalAmount;


                orderToAdd.DiscountAmount = orderDto.DiscountAmount;
                orderToAdd.DiscountCode = orderDto.DiscountCode;
                orderToAdd.CodeId = existingCode.Data.Id;
                //checkForOrder.Data.VoidedById = model.AuthById;
                orderToAdd.IsDiscounted = true;
                //totalAmount += checkForOrder.Data.TotalAmount - model.DiscountAmount;  
                //totalAmount -= model.DiscountAmount;
            }

            orderToAdd.TotalAmount = totalAmount;

            var orderChannelsToAdd = new List<OrderPaymentChannel>();

            foreach (var channel in orderDto.PaymentChannels)
            {
                
                orderChannelsToAdd.Add(new OrderPaymentChannel()
                {
                    OrderId = orderToAdd.Id,
                    RestaurantId = orderDto.RestaurantId,
                    Channel = channel.Channel,
                    AmountPaid = channel.AmountPaid,
                    TransactionId = orderToAdd.TransactionId,
                    TransactionType = TransactionType.Credit.ToString()
                });

            }

            orderToAdd.PaymentChannels = orderChannelsToAdd;


            var customChannelToAdd = new List<CustomOrderChannel>();

            foreach( var custom in orderDto.CustomChannels)
            {
                var channel = await _repositoryManager.CustomChannel.GetCustomChannel(custom.CustomChannelId, true);
                if (channel.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<PayStackOrderResponse> ()
                    {
                        Message = "Custom Channel Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                customChannelToAdd.Add(new CustomOrderChannel()
                {
                    OrderId = orderToAdd.Id,
                    Name = channel.Data.Name,
                    Percentage = custom.Percentage,
                    Description = channel.Data.Description,
                    CustomChannelId = channel.Data.Id,
                    Amount = custom.Amount

                });
            }

            orderToAdd.CustomChannels = customChannelToAdd;

                var transactionToAdd = new OrderTransaction()
                {
                    Description = "Web Order Payment",
                    RestaurantId = orderDto.RestaurantId,
                    RevenueCenterId = orderDto.RevenueCenterId,
                    //DateCompleted = DateTime.UtcNow,
                    ReferenceNumber = Guid.NewGuid().ToString(),
                    Amount = orderToAdd.TotalAmount,
                    TransactionType = TransactionType.Credit.ToString(),
                    SourceId = orderDto.SourceId,
                    TransactionChannels = orderToAdd.PaymentChannels, 
                };

                //var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
                //if (createTransaction.Status != ResponseStatus.Success)
                //{
                //    return new ServiceResponseModel<GetOrderDto>()
                //    {
                //        Message = "Failed To Create Transaction",
                //        Status = ResponseStatus.NotFound
                //    };
                //}

                //orderToAdd.TransactionId = transactionToAdd.Id;
          

            var createResult = await _repositoryManager.Order
            .AddOrder(orderToAdd, trackChanges);
            

            var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
            if (createTransaction.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Message = "Failed To Create Transaction",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                createResult.Data.TransactionId = createTransaction.Data.Id;

                await _repositoryManager.Order.UpdateOrder(createResult.Data, true);
            }

            if(createResult.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        
                        Message = "Failed To Create Order",
                        Status = ResponseStatus.Failed
                    };


                }

            var resSetting = restaurant.Data.RestaurantSetting;

            foreach (var channel in orderDto.CustomChannels)
            {
                if (channel.Name.ToLower() == "sterling bank")
                {

                    var fiAccount = await _repositoryManager.NombaAccount.GetNombaAccountByRes("b540d3bc-9bb4-43ab-9c7b-5869c51a9d76", trackChanges);
                    if (fiAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {

                            Message = "FI Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var embedlyAccount = await _repositoryManager.EmbedlyRevCenter.GetEmbedlyRevCenter(revenueCenter.Data.Id, trackChanges);
                    if (embedlyAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Embedly Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var sterling = await _embedlyService.CheckoutWallet( new CheckOutWalletDto ()
                    {
                        OrganizationId = fiAccount.Data.OrganizationId,
                        OrganizationPrefixMappingId = embedlyAccount.Data.OrganizationMappingId,
                        ExpectedAmount = orderToAdd.TotalAmount,
                        ExpiryDurationMinutes = 30

                        
                    });

                    if (sterling is null || sterling.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Payment Initialization Failed",
                            Status = ResponseStatus.Failed
                        };
                    }

                    var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
                        if (trans.Status == ResponseStatus.Success)
                        {
                            trans.Data.ReferenceNumber = sterling.Data.CheckoutRef;
                            await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

                        }


                    // #region create chowdeck delivery

                    // var bankCode = await _embedlyService.GetBankAndCode();

                    // var code = bankCode.Data.FirstOrDefault(c => c.bankName.ToLower() == "sterling bank");
                    
                    // var embedPay = await _embedlyService.InterBankTransfer( new InterBankTransferRequestDto()
                    // {
                    //     amount = orderToAdd.ThirdPartyDeliveryFee,
                    //     destinationAccountName = "CHOWDECK/FUSION INTELLIGENCE TECHNOLOGY",
                    //     destinationAccountNumber = "9732048664" ,
                    //     destinationBankCode = "069",
                    //     remarks = $"FoodEase Order {createResult.Data.Slug} Payment",
                    //     sourceAccountName = fiAccount.Data.AccountName,
                    //     sourceAccountNumber = fiAccount.Data.AccountNumber,
                    //     currencyId = resSetting.CurrencyId
                    // });


                    // var chowFee = orderToAdd.ThirdPartyDeliveryFee;
                    // if(orderToAdd.ThirdPartyDelivery.ToLower() == "chowdeck" && chowFee > 0)
                    // {
                    //     var chowdeckDelivery = await _chowdeckService.CreateDelivery( new CreateDeliveryDto()
                    //     {
                    //         fee_id =  orderToAdd.FeeId,
                    //         item_type = "food",
                    //         user_action = "create",
                    //         reference = createResult.Data.Id.ToString(),
                    //         estimated_order_amount = (int)orderToAdd.TotalAmount,
                    //         customer_delivery_note = orderToAdd.Instructions
                    //     });

                    //     if(chowdeckDelivery.Status != ResponseStatus.Success)
                    //     {
                    //         return new ServiceResponseModel<PayStackOrderResponse>()
                    //         {
                    //             Message = "ChowDeck Delivery Creation Failed",
                    //             Status = ResponseStatus.Failed
                    //         };
                    //     }
                    // }

                    // #endregion

                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        Data = new PayStackOrderResponse()
                        {
                            OrderId = createResult.Data.Id,
                            //checkoutLink = sterling.Data.checkoutUrl,
                            //message = sterling.Data,
                            orderReference = sterling.Data.CheckoutRef,
                            paymentAccount = sterling.Data.walletNumber,
                            bankName = "Sterling Bank",
                            expectedAmount = sterling.Data.ExpectedAmount,
                            accountName = sterling.Data.walletName
                        },
                        Message = "Success",
                        Status = ResponseStatus.Success
                    };


                    
                }
                else if (channel.Name.ToLower() == "wema")
                {
                    var wemaAccount = await _repositoryManager.WemaRevCenter.GetWemaRevCenter(revenueCenter.Data.Id, trackChanges);
                    if (wemaAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Wema Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var splitcode = "";
                    if(createResult.Data.TotalAmount > 5000)
                    {
                        splitcode = wemaAccount.Data.SplitCodes.SplitCodeHigh;
                    }
                    else
                    {
                        splitcode = wemaAccount.Data.SplitCodes.SplitCodeLow;
                    }


                    var wema = await _wemaService.InitializePayment(wemaAccount.Data.BusinessId, new InitializeWemaTransactionRequest()
                    {
                        BusinessId = wemaAccount.Data.BusinessId,
                        Currency = "NGN",
                        Amount = (int)orderToAdd.TotalAmount,
                        OrderId = createResult.Data.Id,
                        Description = $"Wema Order{createResult.Data.Slug} Payment",
                        Channel = "3",
                        Customer = new WemaCustomer()
                        {
                            Email = orderToAdd.Email,
                            FirstName = orderToAdd.CustomerName,
                            LastName = orderToAdd.CustomerName,
                            Phone = orderToAdd.PhoneNumber,
                            Metadata = new WemaMetadata()
                            {
                                SplitCode = splitcode,
                                ID = createResult.Data.Id
                            }
                        },
                    });

                    if (wema.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Payment Initialization Failed",
                            Status = ResponseStatus.Failed
                        };
                    }

                    return new ServiceResponseModel<PayStackOrderResponse>()
                    {
                        Data = new PayStackOrderResponse()
                        {
                            OrderId = createResult.Data.Id,
                            //checkoutLink = wema.Data.checkoutUrl,
                            message = wema.Message,
                            orderReference = wema.Data.TransactionId,
                            paymentAccount = wema.Data.VirtualBankAccountNumber
                        },
                        Message = "Success",
                        Status = ResponseStatus.Success
                    };
                }
                else if (channel.Name.ToLower() == "paystack")
                {
                    var assignedAcct = "";

                    //RevenueCenter paystack account to fetch sub account ids per rev center
                    var stackAccount = await _repositoryManager.PayStackRevCenter.GetPayStackRevCenter(revenueCenter.Data.Id, trackChanges);
                    if (stackAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Paystack Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    //FI SubAccount
                    var fiAccount = await _repositoryManager.PayStackRevCenter.GetPayStackRevCenter("98509038-543d-46b9-ac53-0cc606a2ceff", trackChanges);
                    if (fiAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "FI Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }


                    //Fetch Paystack Customer
                    var fetch = await _payStackService.FetchCustomer(emailApp);
                    // assignedAcct = fetch.Data.Data.Dedicated_account.Account_number;

                    if (fetch.Status != ResponseStatus.Success)
                    {
                        var subAccounts = new List<SubaccountDto>();
                        //Rev Center Split
                        subAccounts.Add(new SubaccountDto()
                        {
                            Subaccount = stackAccount.Data.SubAccountId,
                            Share = 50,
                            Bearer_type = "account",
                            Bearer_subaccount = stackAccount.Data.SubAccountId


                        });

                        //FI Split
                        subAccounts.Add(new SubaccountDto()
                        {
                            Subaccount = fiAccount.Data.SubAccountId,
                            Share = 50

                        });

                        var splitCode = await _payStackService.SplitCode(stackAccount.Data.NombaAccount.AuthToken, new SplitCode()
                        {
                            Name = "PayStack Split Code",
                            Type = "Percentage",
                            Currency = "NGN",
                            Subaccounts = subAccounts,
                        });

                        if(splitCode.Status != ResponseStatus.Success)
                        {
                            return new ServiceResponseModel<PayStackOrderResponse>()
                            {
                                Message = splitCode.Data.Message,
                                Status = ResponseStatus.Failed
                            };
                            
                        }


                        // Create Customer dva for non existing customer 
                        var dva = await _payStackService.AssignDVA(stackAccount.Data.NombaAccount.AuthToken, new AssignDVA()
                        {
                            Email = emailApp,
                            First_name = orderToAdd.CustomerName,
                            Middle_name = orderToAdd.CustomerName,
                            Last_name = orderToAdd.CustomerName,
                            Phone = orderToAdd.PhoneNumber,
                            Preferred_bank = "wema-bank",
                            Country = "NGN",
                            Split_code = splitCode.Data.SplitData.Split_code
                            //Subaccount = nombaAccount.Data.SubAccountId,

                        });

                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Data = new PayStackOrderResponse()
                            {
                                OrderId = createResult.Data.Id,
                                //checkoutLink = "",
                                message = "Your Order Has Been Created, Please hold on while we generate a payment account",
                                orderReference = orderToAdd.Transaction.ReferenceNumber,
                                //paymentAccount = 
                            },
                            Message = dva.Data.Message,
                            Status = dva.Status
                        };

                    }

                    assignedAcct = fetch.Data.Data.Dedicated_account.Account_number;

                    return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Data = new PayStackOrderResponse()
                            {
                                OrderId = createResult.Data.Id,
                                checkoutLink = assignedAcct,
                                message = fetch.Data.Message,
                                orderReference = orderToAdd.Transaction.ReferenceNumber,
                                paymentAccount = assignedAcct
                            },
                            Message = "Success",
                            Status = ResponseStatus.Success
                        };
                    

                    // var paystack = await _payStackService.InitializePayment(stackAccount.Data.NombaAccountId, new PaymentRequest()
                    // {
                    //     Email = orderToAdd.Email,
                    //     Amount = (int)(orderToAdd.TotalAmount * 100),
                    //     Metadata = new Metadata() { TransactionId = createResult.Data.TransactionId },
                    //     callback_url = $"{orderDto.callback_url}/order/my-orders/{orderToAdd.Slug}"

                    // });

                    // if (paystack is null)
                    // {
                    //     return new ServiceResponseModel<PayStackOrderResponse>()
                    //     {
                    //         Message = "Failed To Create Order",
                    //         Status = ResponseStatus.Failed
                    //     };
                    // }


                    // if (paystack.Status == ResponseStatus.Success)
                    // {

                    //     var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
                    //     if (trans.Status == ResponseStatus.Success)
                    //     {
                    //         trans.Data.ReferenceNumber = paystack.Data.reference;
                    //         await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

                    //     }

                    //     // var email = await _commsService.SendEmail(new SendEmailDto()
                    //     // {
                    //     //     Message = $"Hello, \n\n" +
                    //     //             $"Your Order {createResult.Data.Slug} Has Been Created Successfully\n" +
                    //     //             $"Please proceed to make your payment.\n" +
                    //     //             $"Thank You",
                    //     //     Subject = "Order Notification",
                    //     //     ReciepeintAddress = orderToAdd.Email,
                    //     //     IsHtml = false
                    //     // });

                    //     return new ServiceResponseModel<PayStackOrderResponse>()
                    //     {
                    //         Data = new PayStackOrderResponse()
                    //         {
                    //             OrderId = createResult.Data.Id,
                    //             checkoutLink = assignedAcct,
                    //             message = paystack.Data.Message,
                    //             orderReference = orderToAdd.Transaction.ReferenceNumber
                    //         },
                    //         Message = "Success",
                    //         Status = ResponseStatus.Success
                    //     };
                    // }

                }
                else if (channel.Name == "Nomba")
                {

                    var nombaAccount = await _repositoryManager.NombaRevenueCenter.GetNombaRevenueCenter(revenueCenter.Data.Id, trackChanges);
                    if (nombaAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {

                            Message = "Nomba Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }


                    var fiAccount = await _repositoryManager.NombaAccount.GetNombaAccountByRes("b540d3bc-9bb4-43ab-9c7b-5869c51a9d76", trackChanges);
                    if (fiAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {

                            Message = "FI Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    //var subAccount = await _nombaService.GetSubAccounts(nombaAccount.Data.NombaAccount.AccountId);

                    var fiAmount = ((decimal)0.015 * createResult.Data.TotalAmount) + restaurant.Data.TransactionFee; 
                    var outlet = createResult.Data.TotalAmount - (restaurant.Data.TransactionFee + ((decimal)0.015 * createResult.Data.TotalAmount));

                    var nomba = await _nombaService.InitializePayment(fiAccount.Data.AccountId, fiAccount.Data.ClientId, fiAccount.Data.ClientSecret, new InitializeNombaTransactionRequest()
                    {
                        order = new NombaTransaction()
                        {
                            orderReference = createResult.Data.TransactionId,
                            callbackUrl = $"{orderDto.callback_url}/order/my-orders/{orderToAdd.Slug}",
                            customerEmail = orderToAdd.Email,
                            amount = createResult.Data.TotalAmount,
                            currency = resSetting.CurrencyCode.ToString(),
                            accountId = "e3f64a50-2f23-45ae-acf2-90b7da1c8aec",//nombaAccount.IsSubAccount ? nombaAccount.AccountId : ""
                            splitRequest = new NombaSplitRequest()
                            {
                                splitType = "AMOUNT",
                                splitList = new List<SplitList>()
                                {
                                    new()
                                    {
                                        accountId = nombaAccount.Data.SubAccountId,
                                        value = outlet 
                                    },

                                    // new()
                                    // {
                                    //     accountId = fiAccount.Data.AccountId,
                                    //     value = fiAmount.ToString()
                                    // },
                                }
                            }
                        }
                    })
                    ;

                    if (nomba is null)
                    {
                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Message = "Failed To Create Order",
                            Status = ResponseStatus.Failed
                        };
                    }


                    if (nomba.Status == ResponseStatus.Success)
                    {
                        var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
                        if (trans.Status == ResponseStatus.Success)
                        {
                            trans.Data.ReferenceNumber = nomba.Data.orderReference;
                            await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

                        }

                        // var email = await _commsService.SendEmail(new SendEmailDto()
                        // {
                        //     Message =$"Hello, \n\n" +
                        //             $"Your Order {createResult.Data.Slug} Has Been Created Successfully\n" +
                        //             $"Please proceed to make your payment.\n" +
                        //             $"Thank You",
                        //     Subject = "Order Notification",
                        //     ReciepeintAddress = orderToAdd.Email,
                        //     IsHtml = false
                        // });

                        return new ServiceResponseModel<PayStackOrderResponse>()
                        {
                            Data = new PayStackOrderResponse()
                            {
                                OrderId = createResult.Data.Id,
                                checkoutLink = nomba.Data.checkoutLink,
                                message = nomba.Data.message,
                                orderReference = nomba.Data.orderReference
                            },
                            Message = "Success",
                            Status = ResponseStatus.Success
                        };


                    }

                }
                
                    #region log 

                    var orderLog = new OrderLog()
                    {
                        RestaurantId = createResult.Data.RestaurantId,
                        RevenueCenterId = createResult.Data.RevenueCenterId,
                        OrderId = createResult.Data.Id,
                        OrderDate = DateTime.UtcNow,
                        Activity = "Order Created",
                        StaffId = createResult.Data.CreatedById


                    };

                    await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);
                    #endregion
                }

            return new ServiceResponseModel<PayStackOrderResponse>()
                {
                    Data = mapper.Map<PayStackOrderResponse>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };


        }


        public async Task<ServiceResponseModel<InitializeFlwTransactionResponse>> SynergyOrder(WebOrderDto orderDto, bool trackChanges, CancellationToken token)
        {
            decimal totalAmount = 0;

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(orderDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (restaurant.Data.DeliveryEnd >= DateTime.UtcNow)
            {
                return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                {
                    Message = $"Delivery Hours Close By {DateTime.UtcNow}",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(orderDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var source = await _repositoryManager.Source.GetSource(orderDto.SourceId, trackChanges);
            if (source.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                {
                    Message = "Source Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var member = await _mosaicService.GetMemberByPhone(orderDto.PhoneNumber, "8606e7ea-4307-48aa-8505-e3155b611755", token);
            if (member.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                {
                    Message = "Failed To Find Member",
                    Status = ResponseStatus.Failed
                };
            }



            var orderToAdd = new Order()
            {
                RestaurantId = orderDto.RestaurantId,
                GuestCount = orderDto.GuestCount,
                OrderStatus = OrderStatus.Processing,
                OrderType = orderDto.OrderType,
                CreatedById = orderDto.CreatedById,
                SalesChannel = orderDto.SalesChannel,
                RevenueCenterId = orderDto.RevenueCenterId,
                DiscountCode = null,
                CodeId = null,
                Adjustments = orderDto.Adjustments,
                Slug = await GenerateWhatsappSlug(orderDto.RestaurantId, orderDto.RevenueCenterId),
                SessionId = null,
                SourceId = orderDto.SourceId,
                ServiceType = orderDto.ServiceType,
                TableId = null,
                PhoneNumber = orderDto.PhoneNumber,
                CustomerName = orderDto.Name,
                Address = orderDto.Address,
                Instructions = orderDto.Instructions,
                FriendNumber = orderDto.FriendNumber,
                FriendAddress = orderDto.FriendAddress,
                FriendName = orderDto.FriendName,
                OrderTime = orderDto.OrderTime,
                Email = orderDto.Email,
                MemberId = member.Data.Id,
                MemberPhoneNo = member.Data.PhoneNumber,
                TaxExclusive = restaurant.Data.TaxExclusive,

            };

            var itemordersToAdd = new List<ItemOrder>();

            foreach (var item in orderDto.Items)
            {

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = item.Name,
                    ItemId = item.ItemId,
                    ItemClassId = item.ItemClassId,
                    ItemPackageId = item.ItemPackageId,
                    ItemParentId = item.ItemParentId,
                    ItemRecipeId = item.ItemRecipeId,
                    OriginalQuantity = item.OriginalQuantity,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    Amount = item.Amount,
                    Price = item.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = orderToAdd.SalesChannel,
                    Quantity = item.Quantity,
                    PkgQty = item.PkgQty,
                    GroupingId = item.GroupingId
                });

                var itemsTotal = item.Amount;

                totalAmount += itemsTotal;
            }

            orderToAdd.Items = itemordersToAdd;

            var movementLog = new List<StockMovementLog>();

            #region Item and Stock Control
            var restaurantSetting = restaurant.Data.RestaurantSetting;
            var stockControl = revenueCenter.Data.StockControl;

            if (stockControl == true)
            {
                foreach (var itemSale in orderToAdd.Items)
                {
                    if (itemSale.ItemId is not null)
                    {
                        var stock = await _stockMovementLog.StockControl(orderToAdd.RevenueCenterId, itemSale, restaurantSetting, itemSale.Quantity, trackChanges);
                        if (stock.Status != ResponseStatus.Success)
                        {
                            return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                            {
                                Message = stock.Message,
                                Status = ResponseStatus.Failed
                            };
                        }
                        else if (stock.Status == ResponseStatus.Success)
                        {
                            movementLog.AddRange(stock.Data);

                        }
                        else
                        {
                            return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                            {
                                Message = "Stock Item Not Available",
                                Status = ResponseStatus.Failed
                            };
                        }


                    }

                }

                // await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, trackChanges);
            }




            #endregion

            var orderTaxToAdd = new List<OrderTax>();
            decimal totalTax = 0;

            foreach (var tax in orderDto.Taxes)
            {
                var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, trackChanges);

                orderTaxToAdd.Add(new OrderTax()
                {
                    OrderId = orderToAdd.Id,
                    TaxId = existingTax.Data.Id,
                    Amount = tax.Amount,
                    Rate = tax.Rate

                });

                totalTax += existingTax.Data.Amount / 100;
                // totalAmount += (totalAmount * existingTax.Data.Amount/100);
            }

            orderToAdd.Taxes = orderTaxToAdd;

            if (restaurant.Data.TaxExclusive == true)
            {
                var taxedAmount = (totalAmount * totalTax);
                totalAmount += taxedAmount;
            }





            var orderChargesToAdd = new List<ChargeOrder>();

            foreach (var charge in orderDto.Charges)
            {
                var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, trackChanges);

                if (existingCharge.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                    {
                        Message = "Order Charge Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                decimal chargeAmt = existingCharge.Data.Amount;

                if (existingCharge.Data.EffectiveDay == DateTime.UtcNow.DayOfWeek)
                {
                    chargeAmt = existingCharge.Data.DayAmount;

                }

                orderChargesToAdd.Add(new ChargeOrder()
                {
                    OrderId = orderToAdd.Id,
                    OrderChargeId = existingCharge.Data.Id,
                    ChargeTypeId = existingCharge.Data.ChargeTypeId,
                    Amount = chargeAmt,
                    Name = existingCharge.Data.ChargeType.Name
                });

                totalAmount += chargeAmt;
            }

            orderToAdd.Charges = orderChargesToAdd;


            if (orderDto.DiscountCode is not null)
            {
                decimal discAmt = 0;
                var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(orderDto.DiscountCode, orderDto.RestaurantId, true);
                if (existingCode.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                    {
                        Message = "Applied Discount Code Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (existingCode.Data.DiscountUseType == DiscountUseType.Amount.ToString())
                {
                    discAmt = existingCode.Data.Amount;
                    totalAmount -= discAmt;

                }
                else if (existingCode.Data.DiscountUseType == DiscountUseType.Percent.ToString())
                {
                    discAmt = existingCode.Data.Value / 100;
                    var discount = totalAmount * discAmt;
                    totalAmount -= discount;
                }

                orderToAdd.TotalAmount = totalAmount;


                orderToAdd.DiscountAmount = orderDto.DiscountAmount;
                orderToAdd.DiscountCode = orderDto.DiscountCode;
                orderToAdd.CodeId = existingCode.Data.Id;
                //checkForOrder.Data.VoidedById = model.AuthById;
                orderToAdd.IsDiscounted = true;
                //totalAmount += checkForOrder.Data.TotalAmount - model.DiscountAmount;  
                //totalAmount -= model.DiscountAmount;
            }

            orderToAdd.TotalAmount = totalAmount;

            var orderChannelsToAdd = new List<OrderPaymentChannel>();

            foreach (var channel in orderDto.PaymentChannels)
            {

                orderChannelsToAdd.Add(new OrderPaymentChannel()
                {
                    OrderId = orderToAdd.Id,
                    RestaurantId = orderDto.RestaurantId,
                    Channel = channel.Channel,
                    AmountPaid = channel.AmountPaid,
                    TransactionId = orderToAdd.TransactionId,
                    TransactionType = TransactionType.Credit.ToString()
                });

            }

            orderToAdd.PaymentChannels = orderChannelsToAdd;


            var customChannelToAdd = new List<CustomOrderChannel>();

            foreach (var custom in orderDto.CustomChannels)
            {
                var channel = await _repositoryManager.CustomChannel.GetCustomChannel(custom.CustomChannelId, true);
                if (channel.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                    {
                        Message = "Custom Channel Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                customChannelToAdd.Add(new CustomOrderChannel()
                {
                    OrderId = orderToAdd.Id,
                    Name = channel.Data.Name,
                    Percentage = custom.Percentage,
                    Description = channel.Data.Description,
                    CustomChannelId = channel.Data.Id,
                    Amount = custom.Amount

                });
            }

            orderToAdd.CustomChannels = customChannelToAdd;

            var transactionToAdd = new OrderTransaction()
            {
                Description = "Synergy Order Payment",
                RestaurantId = orderDto.RestaurantId,
                RevenueCenterId = orderDto.RevenueCenterId,
                //DateCompleted = DateTime.UtcNow,
                ReferenceNumber = Guid.NewGuid().ToString(),
                Amount = orderToAdd.TotalAmount,
                TransactionType = TransactionType.Credit.ToString(),
                SourceId = orderDto.SourceId,
                TransactionChannels = orderToAdd.PaymentChannels,
            };

            //var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
            //if (createTransaction.Status != ResponseStatus.Success)
            //{
            //    return new ServiceResponseModel<GetOrderDto>()
            //    {
            //        Message = "Failed To Create Transaction",
            //        Status = ResponseStatus.NotFound
            //    };
            //}

            //orderToAdd.TransactionId = transactionToAdd.Id;


            var createResult = await _repositoryManager.Order
            .AddOrder(orderToAdd, trackChanges);

            if (stockControl == true)
            {
                await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, trackChanges);
            }

            var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
            if (createTransaction.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                {
                    Message = "Failed To Create Transaction",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                createResult.Data.TransactionId = createTransaction.Data.Id;

                await _repositoryManager.Order.UpdateOrder(createResult.Data, true);
            }

            if (createResult.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                {

                    Message = "Failed To Create Order",
                    Status = ResponseStatus.Failed
                };

            }

            var channels = new List<SynergyPaymentChannelRequestDto>();
            foreach (var chan in createResult.Data.PaymentChannels)
            {
                channels.Add(new SynergyPaymentChannelRequestDto()
                {
                    AmountPaid = chan.AmountPaid,
                    Channel = chan.Channel

                });
            }

            var items = new List<SynergyOrderItemsRequestDto>();
            foreach (var itm in createResult.Data.Items)
            {
                items.Add(new SynergyOrderItemsRequestDto()
                {
                    Name = itm.Name,
                    Amount = itm.Amount,
                    Price = itm.Price,
                    Quantity = itm.Quantity,
                    SalesChannel = itm.SalesChannel,
                    OriginalQuantity = itm.OriginalQuantity,
                    SellingPrice = itm.SellingPrice
                });
            }


            var assign = await _mosaicService.AssignOrderToBooking(new FoodeaseOrderBookingRequestDto()
            {
                MemberId = member.Data.Id,
                GuestCount = createResult.Data.GuestCount,
                StaffName = "Synergy",//createResult.Data.CreatedBy.FirstName + createResult.Data.CreatedBy.LastName,
                Amount = createResult.Data.TotalAmount,
                SalesChannel = createResult.Data.SalesChannel,
                Source = createResult.Data.Source.Name,
                PaymentChannels = channels,
                OrderItems = items

            }, token);


            if (assign.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                {
                    Message = "Failed To Assign Order To Booking",
                    Status = ResponseStatus.Failed
                };

            }


            var resSetting = restaurant.Data.RestaurantSetting;
            var flutter = new InitializeFlwTransactionResponse();

            foreach (var channel in orderDto.CustomChannels)
            {
                // if (channel.Name ==  "Paystack")
                // {
                //     var nombaAccount = await _repositoryManager.NombaRevenueCenter.GetNombaRevenueCenter(revenueCenter.Data.Id, trackChanges);
                //     if(nombaAccount.Status != ResponseStatus.Success)
                //     {
                //         return new ServiceResponseModel<GetOrderDto>()
                //             {   
                //                 Message = "Paystack Account Not Found",
                //                 Status = ResponseStatus.NotFound
                //             };
                //     } 

                //     var paystack = await _payStackService.InitializePayment(nombaAccount.Data.NombaAccountId, new PaymentRequest()
                //     {
                //         Email = orderToAdd.Email,
                //         Amount = (int)(orderToAdd.TotalAmount * 100),
                //         Metadata = new Metadata() { TransactionId = createResult.Data.TransactionId },
                //         callback_url = $"{orderDto.callback_url}/order/my-orders/{orderToAdd.Slug}"

                //     });

                //     if (paystack is null)
                //     {
                //         return new ServiceResponseModel<GetOrderDto>()
                //         {
                //             Message = "Failed To Create Order",
                //             Status = ResponseStatus.Failed
                //         };
                //     }


                //     if (paystack.Status == ResponseStatus.Success)
                //     {
                //         var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
                //         if (trans.Status == ResponseStatus.Success)
                //         {
                //             trans.Data.ReferenceNumber = paystack.Data.reference;
                //             await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

                //         }

                //         return new ServiceResponseModel<GetOrderDto>()
                //         {
                //             Data = new PayStackOrderResponse()
                //             {
                //                 OrderId = createResult.Data.Id,
                //                 checkoutLink = paystack.Data.authorization_url,
                //                 message = paystack.Data.Message,
                //                 orderReference = paystack.Data.reference
                //             },
                //             Message = "Success",
                //             Status = ResponseStatus.Success
                //         };
                //     }

                // }
                // else if (channel.Name == "Nomba")
                // {

                //     var nombaAccount = await _repositoryManager.NombaRevenueCenter.GetNombaRevenueCenter(revenueCenter.Data.Id, trackChanges);
                //     if(nombaAccount.Status != ResponseStatus.Success)
                //     {
                //         return new ServiceResponseModel<GetOrderDto>()
                //             {

                //                 Message = "Nomba Account Not Found",
                //                 Status = ResponseStatus.NotFound
                //             };
                //     }

                //     var nomba = await _nombaService.InitializePayment(new InitializeNombaTransactionRequest ()
                //     {
                //         order = new NombaTransaction ()
                //         {
                //             orderReference = createResult.Data.TransactionId,
                //             callbackUrl = $"{orderDto.callback_url}/order/my-orders/{orderToAdd.Slug}",
                //             customerEmail = orderToAdd.Email,
                //             amount = orderToAdd.TotalAmount,
                //             currency = resSetting.CurrencyCode.ToString(),
                //             accountId = nombaAccount.Data.SubAccountId//nombaAccount.IsSubAccount ? nombaAccount.AccountId : ""
                //         }


                //     });

                //     if (nomba is null)
                //     {
                //         return new ServiceResponseModel<GetOrderDto>()
                //         {
                //             Message = "Failed To Create Order",
                //             Status = ResponseStatus.Failed
                //         };
                //     }


                //     if (nomba.Status == ResponseStatus.Success)
                //     {
                //         var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(createResult.Data.TransactionId, trackChanges);
                //         if (trans.Status == ResponseStatus.Success)
                //         {
                //             trans.Data.ReferenceNumber = nomba.Data.orderReference;
                //             await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

                //         }

                //         return new ServiceResponseModel<GetOrderDto>()
                //         {
                //             Data = new PayStackOrderResponse()
                //             {
                //                 OrderId = createResult.Data.Id,
                //                 checkoutLink = nomba.Data.checkoutLink,
                //                 message = nomba.Data.message,
                //                 orderReference = nomba.Data.orderReference
                //             },
                //             Message = "Success",
                //             Status = ResponseStatus.Success
                //         };


                //     }


                //}


                if (channel.Name == "FlutterWave")
                {
                    var subAccounts = new List<FlutterwaveSubaccount>();
                    var flwAccount = await _repositoryManager.FlwRevenueCenter.GetFlwRevenueCenter(revenueCenter.Data.Id, trackChanges);
                    if (flwAccount.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                        {
                            Message = "Payment Account Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    subAccounts.Add(new FlutterwaveSubaccount()
                    {
                        Id = flwAccount.Data.SubAccountId

                    });

                    var flw = await _flutterWaveService.InitiateTransaction(new InitiateFlwTransaction()
                    {
                        Tx_ref = createTransaction.Data.ReferenceNumber,
                        Amount = (int)(orderToAdd.TotalAmount),
                        Currency = Currency.NGN.ToString(),
                        Redirect_url = $"{orderDto.callback_url}",
                        Customer = new FlutterwaveCustomer()
                        {
                            Email = orderDto.Email,
                            Name = orderDto.Name,
                            Phonenumber = orderDto.PhoneNumber

                        },
                        Subaccounts = subAccounts


                    }, flwAccount.Data.NombaAccount.FlwToken, default);

                    // var paystack = await _payStackService.InitializePayment(flwAccount.Data.NombaAccountId, new PaymentRequest()
                    // {
                    //     Email = orderToAdd.Email,
                    //     Amount = (int)(orderToAdd.TotalAmount * 100),
                    //     Metadata = new Metadata() { TransactionId = createResult.Data.TransactionId },
                    //     callback_url = $"{orderDto.callback_url}/order/my-orders/{orderToAdd.Slug}"

                    // });

                    if (flw is null)
                    {
                        return new ServiceResponseModel<InitializeFlwTransactionResponse>()
                        {
                            Message = "Failed To Create Order",
                            Status = ResponseStatus.Failed
                        };
                    }

                    flutter = flw.Data;


                }
            }

            return new ServiceResponseModel<InitializeFlwTransactionResponse>()
            {
                Data = new InitializeFlwTransactionResponse()
                {
                    status = true,
                    link = flutter.link,
                    //reference = flutter.reference,
                    //message = flutter.message

                },
                Message = createResult.Message,
                Status = createResult.Status
            };
        }



        public async Task<ServiceResponseModel<GetWebOrderDto>> CallCenterOrder(WebOrderDto orderDto, bool trackChanges)
        {
            decimal totalAmount = 0;

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(orderDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetWebOrderDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(orderDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetWebOrderDto>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var staff = await _repositoryManager.Staff.GetStaff(orderDto.CreatedById, trackChanges);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetWebOrderDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var source = await _repositoryManager.Source.GetSource(orderDto.SourceId, trackChanges);
            if (source.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetWebOrderDto>()
                {
                    Message = "Source Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingSession =  _repositoryManager.Session.ListAllSession(trackChanges)
            .Where(c => c.DateTimeClosed == null 
            && c.Status == SessionStatus.Open.ToString())
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefault(c => c.UserId == orderDto.CreatedById);

            if (existingSession is null)
            {
                return new ServiceResponseModel<GetWebOrderDto>()
                {
                    Message = "Session Not Found, Please login to restart session",
                    Status = ResponseStatus.NotFound
                };
            }

            
            var orderToAdd = new Order()
            {
                RestaurantId = orderDto.RestaurantId,
                GuestCount = orderDto.GuestCount,
                OrderStatus = OrderStatus.Processing,
                OrderType = orderDto.OrderType,
                CreatedById = orderDto.CreatedById,
                SalesChannel = orderDto.SalesChannel,
                RevenueCenterId = orderDto.RevenueCenterId,
                DiscountCode = null,
                CodeId = null,
                Adjustments = orderDto.Adjustments,
                Slug = await GenerateWhatsappSlug(orderDto.RestaurantId, orderDto.RevenueCenterId),
                SessionId = existingSession.Id,
                SourceId = orderDto.SourceId,
                ServiceType = orderDto.ServiceType,
                TableId = null,
                PhoneNumber = orderDto.PhoneNumber,
                CustomerName = orderDto.Name,
                Address = orderDto.Address,
                Instructions = orderDto.Instructions,
                FriendNumber = orderDto.FriendNumber,
                FriendAddress = orderDto.FriendAddress,
                FriendName = orderDto.FriendName,
                OrderTime = orderDto.OrderTime,
                Email = orderDto.Email,
                TaxExclusive = restaurant.Data.TaxExclusive,

            }; 
            
            var itemordersToAdd = new List<ItemOrder>();

            foreach (var item in orderDto.Items)
            {

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = item.Name,
                    ItemId = item.ItemId,
                    ItemClassId = item.ItemClassId,
                    ItemPackageId = item.ItemPackageId,
                    ItemParentId = item.ItemParentId,
                    ItemRecipeId = item.ItemRecipeId,
                    OriginalQuantity = item.OriginalQuantity,
                    ItemPreparationAreaId = item.ItemPreparationAreaId,
                    Amount = item.Amount,
                    Price = item.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = orderToAdd.SalesChannel,
                    Quantity = item.Quantity,
                    GroupingId = item.GroupingId,
                    PkgQty = item.PkgQty
                });

                var itemsTotal = item.Amount ;

                totalAmount += itemsTotal;
            }

            orderToAdd.Items = itemordersToAdd; 
            
            var movementLog = new List<StockMovementLog>();

            #region Item and Stock Control
            var restaurantSetting = restaurant.Data.RestaurantSetting;
            var stockControl = revenueCenter.Data.StockControl;

            if (stockControl == true)
            {
                foreach(var itemSale in orderToAdd.Items)
                {
                    if (itemSale.ItemId is not null)
                    {
                        var stock = await _stockMovementLog.StockControl(orderToAdd.RevenueCenterId, itemSale, restaurantSetting, itemSale.Quantity, trackChanges);
                        if (stock.Status != ResponseStatus.Success)
                        {
                            return new ServiceResponseModel<GetWebOrderDto>()
                                {
                                    Message = stock.Message,
                                    Status = ResponseStatus.Failed
                                };   
                        }
                        else if(stock.Status == ResponseStatus.Success)
                        {
                            movementLog.AddRange(stock.Data);

                        }
                        else
                        {
                            return new ServiceResponseModel<GetWebOrderDto>()
                            {
                                Message = "Stock Item Not Available",
                                Status = ResponseStatus.Failed
                            };   
                        }


                    }
                    
                }

                await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, trackChanges);
            }
            

            
            
            #endregion
            //orderToAdd.TotalAmount = (totalAmount * (orderToAdd.Tax/100)) + totalAmount;

            var orderTaxToAdd = new List<OrderTax>();
            decimal totalTax = 0;

            foreach (var tax in orderDto.Taxes)
            {
                var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, trackChanges);

                orderTaxToAdd.Add(new OrderTax()
                {
                    OrderId = orderToAdd.Id,   
                    TaxId = existingTax.Data.Id,
                    Amount = tax.Amount,
                    Rate = tax.Rate
                   
                });
                
                totalTax += existingTax.Data.Amount/100;
                // totalAmount += (totalAmount * existingTax.Data.Amount/100);
            }

            orderToAdd.Taxes = orderTaxToAdd;
            if (restaurant.Data.TaxExclusive == true)
            {
                var taxedAmount = (totalAmount * totalTax);
                totalAmount += taxedAmount;
            }
            

                

            var orderChargesToAdd = new List<ChargeOrder>();

            foreach (var charge in orderDto.Charges)
            {
                var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, trackChanges);

                if (existingCharge.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetWebOrderDto>()
                    {
                        Message = "OrderCharge Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderChargesToAdd.Add(new ChargeOrder()
                {
                    OrderId = orderToAdd.Id,
                    OrderChargeId = existingCharge.Data.Id,
                    ChargeTypeId = existingCharge.Data.ChargeTypeId,
                    Amount = existingCharge.Data.Amount,
                    Name = existingCharge.Data.ChargeType.Name
                });

                totalAmount += existingCharge.Data.Amount;
            }

            orderToAdd.Charges = orderChargesToAdd;

            if (orderDto.DiscountCode is not null)
            {
                decimal discAmt = 0;
                var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(orderDto.DiscountCode, orderDto.RestaurantId, true);
                if (existingCode.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetWebOrderDto>()
                    {
                        Message = existingCode.Message,
                        Status = existingCode.Status
                    };
                }

                if(existingCode.Data.DiscountUseType == DiscountUseType.Amount.ToString())
                {
                    discAmt = existingCode.Data.Amount;
                    totalAmount -= discAmt;

                }
                else if (existingCode.Data.DiscountUseType == DiscountUseType.Percent.ToString())
                {
                    discAmt = existingCode.Data.Value / 100;
                    var discount = totalAmount * discAmt;
                    totalAmount -= discount;
                }
                
                orderToAdd.TotalAmount = totalAmount;
                

                orderToAdd.DiscountAmount = orderDto.DiscountAmount;
                orderToAdd.DiscountCode = orderDto.DiscountCode;
                orderToAdd.CodeId = existingCode.Data.Id;
                //checkForOrder.Data.VoidedById = model.AuthById;
                orderToAdd.IsDiscounted = true;
                //totalAmount += checkForOrder.Data.TotalAmount - model.DiscountAmount;  
                //totalAmount -= model.DiscountAmount;
            }

            orderToAdd.TotalAmount = totalAmount;

            var orderChannelsToAdd = new List<OrderPaymentChannel>();

            foreach (var channel in orderDto.PaymentChannels)
            {
                
                orderChannelsToAdd.Add(new OrderPaymentChannel()
                {
                    OrderId = orderToAdd.Id,
                    RestaurantId = orderDto.RestaurantId,
                    Channel = channel.Channel,
                    AmountPaid = channel.AmountPaid
                });

            }

            orderToAdd.PaymentChannels = orderChannelsToAdd;
                var transactionToAdd = new OrderTransaction()
                {
                    Description = "Call Center Order Payment",
                    RestaurantId = orderDto.RestaurantId,
                    RevenueCenterId = orderDto.RevenueCenterId,
                    //DateCompleted = DateTime.UtcNow,
                    ReferenceNumber = Guid.NewGuid().ToString(),
                    Amount = orderToAdd.TotalAmount,
                    TransactionType = TransactionType.Credit.ToString(),
                    SourceId = orderDto.SourceId,
                    TransactionChannels = orderToAdd.PaymentChannels, 
                };

                var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
                if (createTransaction.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetWebOrderDto>()
                    {
                        Message = "Failed To Create Transaction",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TransactionId = transactionToAdd.Id;
          

            var createResult = await _repositoryManager.Order
            .AddOrder(orderToAdd, trackChanges);

            return new ServiceResponseModel<GetWebOrderDto>()
                {
                    Data = mapper.Map<GetWebOrderDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };


        }


        public async Task<ServiceResponseModel<GetOrderDto>> AddOfflineOrders(List<AddOfflineOrderDto> orderDto, bool trackChanges)
        {
        
            var ordersToAdd = new List<Order> ();

            foreach (var order in orderDto)
            {
                decimal totalAmount = 0;

                var restaurant = await _repositoryManager.Restaurant.GetRestaurant(order.RestaurantId, trackChanges);
                if (restaurant.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Restaurant Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(order.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }
                
                var staff = await _repositoryManager.Staff.GetStaff(order.CreatedById, trackChanges);
                if (staff.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Staff Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }
                

                // var source = await _repositoryManager.Source.GetSource(order.SourceId, trackChanges);
                // if (source.Status == ResponseStatus.NotFound)
                // {
                //     return new ServiceResponseModel<GetOrderDto>()
                //     {
                //         Message = "Source Does Not Exist",
                //         Status = ResponseStatus.NotFound
                //     };
                // }

                var existingSession =  _repositoryManager.Session.ListAllSession(trackChanges)
                .Where(c => c.DateTimeClosed == null 
                && c.Status == SessionStatus.Open.ToString())
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefault(c => c.UserId == order.CreatedById);

                if (existingSession is null)
                {
                   return new ServiceResponseModel<GetOrderDto>()
                   {
                       Message = "Session Not Found, Please login to restart session",
                       Status = ResponseStatus.NotFound
                   };
                }

                var existingOrder = await _repositoryManager.Order.GetOrder(order.Id, trackChanges);

                if (existingOrder.Status == ResponseStatus.Success)
                {
                    existingOrder.Data.IsPaid = order.IsPaid;
                    existingOrder.Data.OrderStatus = order.OrderStatus;
                    existingOrder.Data.TotalAmount = order.TotalAmount;
                    existingOrder.Data.PaymentById = order.PaymentById;
                    existingOrder.Data.PaidAt = order.PaidAt;
                    existingOrder.Data.LastModifiedDate = DateTime.UtcNow;
                    existingOrder.Data.SourceId = "e2688131-ede3-43db-bf9f-aba78d1d5b7a";

                    var itemsToDelete = await _repositoryManager.ItemOrder.RemoveItemOrders(existingOrder.Data.Items);

                    var itemsToAdd = new List<ItemOrder>();

                    foreach (var item in order.Items)
                    {

                        itemsToAdd.Add(new ItemOrder()
                        {
                            //Id = item.Id,
                            OrderId = existingOrder.Data.Id,
                            Name = item.Name,
                            ItemId = item.ItemId,
                            ItemPackageId = item.ItemPackageId,
                            ItemParentId = item.ItemParentId,
                            ItemRecipeId = item.ItemRecipeId,
                            ItemPreparationAreaId = item.ItemPreparationAreaId,
                            Amount = item.Amount,
                            ItemStatus = ItemStatus.Ready,
                            SalesChannel = order.SalesChannel,
                            Quantity = item.Quantity,
                            OriginalQuantity = item.OriginalQuantity,
                            DeletedById = item.DeletedById,
                        });
                    }

                    existingOrder.Data.Items = itemsToAdd;
                    var orderChannelsToAdd = new List<OrderPaymentChannel>();

                    decimal channelAmt = 0;

                    foreach (var channel in order.PaymentChannels)
                    {
                        orderChannelsToAdd.Add(new OrderPaymentChannel()
                        {
                            OrderId = existingOrder.Data.Id,
                            RestaurantId = existingOrder.Data.RestaurantId,
                            Channel = channel.Channel,
                            AmountPaid = channel.AmountPaid,
                            TransactionId = existingOrder.Data.TransactionId,
                            TransactionType = TransactionType.Credit.ToString()
                        });

                        channelAmt += channel.AmountPaid;

                    }

                    existingOrder.Data.PaymentChannels = orderChannelsToAdd;

                    var customChannelsToAdd = new List<CustomOrderChannel>();

                    foreach (var custom in order.CustomChannels)
                    {
                        customChannelsToAdd.Add(new CustomOrderChannel()
                        {
                            OrderId = existingOrder.Data.Id,
                            Name = custom.Name,
                            Percentage = custom.Percentage,
                            Description = custom.Description,
                            CustomChannelId = custom.CustomChannelId,
                            Amount = custom.Amount
                        });

                        //channelAmt += channel.AmountPaid;

                    }

                    existingOrder.Data.CustomChannels = customChannelsToAdd;

                    existingOrder.Data.Change = channelAmt - order.TotalAmount;

                    var transactionToUp = await _repositoryManager.OrderTransaction.GetOrderTransaction(existingOrder.Data.TransactionId, trackChanges);

                    transactionToUp.Data.TransactionStatus = TransactionStatus.Completed;
                    transactionToUp.Data.DateCompleted = DateTime.UtcNow;
                    transactionToUp.Data.Amount = order.TotalAmount;

                    var trans = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(transactionToUp.Data, trackChanges);

                    var update = await _repositoryManager.Order.UpdateOrder(existingOrder.Data, trackChanges);
                    if (update.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = $"Failed To Upload Order {existingOrder.Data.Slug}",
                            Status = ResponseStatus.NotFound
                        };

                    }

                    if (existingOrder.Data.TableId != null)
                    {
                        var table = await _repositoryManager.Table.GetTable(existingOrder.Data.TableId, true);
                        table.Data.TableStatus = TableStatus.InActive;

                        var updateTable = await _repositoryManager.Table.UpdateTable(table.Data, true);
                    }

                }
                else
                {

                    var orderToAdd = new Order()
                    {
                        //Id = order.Id,
                        RestaurantId = order.RestaurantId,
                        GuestCount = order.GuestCount,
                        OrderStatus = OrderStatus.Offline,
                        OrderType = order.OrderType,
                        CreatedById = order.CreatedById,
                        SalesChannel = order.SalesChannel,
                        RevenueCenterId = order.RevenueCenterId,
                        DiscountCode = null,
                        CodeId = null,
                        Adjustments = order.Adjustments,
                        Slug = order.Slug,
                        IsOffline = true,
                        SessionId = existingSession.Id,
                        PaidAt = order.PaidAt != null ? order.PaidAt : null,
                        PaymentById = order.PaymentById,
                        VoidedById = order.VoidedById,
                        IsPaid = order.IsPaid,
                        Tip = order.Tip,
                        CustomerName = order.CustomerName,
                        ServiceType = order.ServiceType,
                        //TotalAmount = order.TotalAmount,
                        SourceId = null,
                        DateCreated = order.DateCreated,
                        TaxExclusive = restaurant.Data.TaxExclusive,
                    };

                    if (order.OrderType == OrderType.FineDining.ToString() && order.TableId is null)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = "TableId Cannot Be Null For FineDining",
                            Status = ResponseStatus.NotFound
                        };

                    }

                    if (order.OrderType == OrderType.FineDining.ToString() && order.TableId is not null)
                    {
                        var table = await _repositoryManager.Table.GetTable(order.TableId, trackChanges);
                        if (table.Status != ResponseStatus.Success)
                        {
                            return new ServiceResponseModel<GetOrderDto>()
                            {
                                Message = "Table Does Not Exist",
                                Status = ResponseStatus.NotFound
                            };
                        }



                        orderToAdd.TableId = order.TableId;


                    }
                    else
                    {
                        orderToAdd.TableId = null;
                    }

                    var itemordersToAdd = new List<ItemOrder>();

                    foreach (var item in order.Items)
                    {
                        itemordersToAdd.Add(new ItemOrder()
                        {
                            //Id = item.Id,
                            OrderId = orderToAdd.Id,
                            Name = item.Name,
                            ItemId = item.ItemId,
                            ItemPackageId = item.ItemPackageId,
                            ItemParentId = item.ItemParentId,
                            ItemRecipeId = item.ItemRecipeId,
                            ItemPreparationAreaId = item.ItemPreparationAreaId,
                            Amount = item.Amount,
                            ItemStatus = ItemStatus.InProgress,
                            SalesChannel = orderToAdd.SalesChannel,
                            Quantity = item.Quantity,
                            OriginalQuantity = item.OriginalQuantity,
                            DeletedById = item.DeletedById,
                        });

                        var itemsTotal = item.Amount;

                        totalAmount += itemsTotal;
                    }

                    orderToAdd.Items = itemordersToAdd;



                    var orderTaxToAdd = new List<OrderTax>();
                    decimal totalTax = 0;
                    //decimal totalAmount = checkForOrder.Data.TotalAmount;

                    foreach (var tax in order.Taxes)
                    {
                        var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, true);

                        orderTaxToAdd.Add(new OrderTax()
                        {
                            OrderId = orderToAdd.Id,
                            TaxId = tax.TaxId,
                            Amount = tax.Amount

                        });

                        totalTax += existingTax.Data.Amount / 100;
                        //totalAmount += (totalAmount * existingTax.Data.Amount/100);
                    }
                    if (restaurant.Data.TaxExclusive == true)
                    {

                        var taxedAmount = (totalAmount * totalTax);
                        totalAmount += taxedAmount;
                    }

                    //totalAmount += totalTax;

                    orderToAdd.Taxes = orderTaxToAdd;

                    var orderChargesToAdd = new List<ChargeOrder>();

                    foreach (var charge in order.Charges)
                    {
                        var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, true);

                        if (existingCharge.Status == ResponseStatus.NotFound)
                        {
                            return new ServiceResponseModel<GetOrderDto>()
                            {
                                Message = "OrderCharge Does Not Exist",
                                Status = ResponseStatus.NotFound
                            };
                        }

                        orderChargesToAdd.Add(new ChargeOrder()
                        {
                            OrderId = orderToAdd.Id,
                            OrderChargeId = existingCharge.Data.Id,
                            ChargeTypeId = existingCharge.Data.ChargeTypeId,
                            Amount = existingCharge.Data.Amount,
                            RestaurantId = orderToAdd.RestaurantId
                        });

                        totalAmount += existingCharge.Data.Amount;
                    }

                    orderToAdd.Charges = orderChargesToAdd;

                    orderToAdd.TotalAmount = totalAmount;


                    var transactionToAdd = new OrderTransaction()
                    {
                        //Id = order.TransactionId,
                        Description = "Offline Order Payment",
                        RestaurantId = order.RestaurantId,
                        RevenueCenterId = order.RevenueCenterId,
                        DateCompleted = DateTime.UtcNow,
                        ReferenceNumber = order.Id,
                        Amount = orderToAdd.TotalAmount,
                        TransactionType = TransactionType.Credit.ToString(),
                        SourceId = null,
                        TransactionChannels = orderToAdd.PaymentChannels,
                        IsCompleted = true,
                    };

                    var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
                    if (createTransaction.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = "Failed To Create Transaction",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    orderToAdd.TransactionId = transactionToAdd.Id;

                    var orderChannelsToAdd = new List<OrderPaymentChannel>();

                    decimal channelAmt = 0;

                    foreach (var channel in order.PaymentChannels)
                    {
                        orderChannelsToAdd.Add(new OrderPaymentChannel()
                        {
                            OrderId = orderToAdd.Id,
                            RestaurantId = orderToAdd.RestaurantId,
                            Channel = channel.Channel,
                            AmountPaid = channel.AmountPaid,
                            TransactionId = transactionToAdd.Id,
                            TransactionType = TransactionType.Credit.ToString()
                        });

                        channelAmt += channel.AmountPaid;

                    }

                    orderToAdd.PaymentChannels = orderChannelsToAdd;
                    orderToAdd.Change = channelAmt - order.TotalAmount;

                    //ordersToAdd.Add(orderToAdd);

            #region Loyalty

            if (order.PhoneNumber != "" && order.LoyaltyPoints > 0 )
            {
                var checkValid = await _repositoryManager.LoyaltyConfig.GetValidLoyaltyConfigByRes(order.RestaurantId, true);
                if (checkValid != null)
                {

                    var loyalty = await _repositoryManager.LoyaltyRev.ListLoyalty(true)
                    .Include(c => c.LoyaltyConfig)
                    .FirstOrDefaultAsync(c => c.RevenueCenterId == order.RevenueCenterId);

                    if (loyalty == null)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = "Revenue Center Does Not Have Loyalty",
                            Status = ResponseStatus.NotFound
                        };
                    }


                    var customer = await _repositoryManager.Customer.GetCustomerByPhone(order.RestaurantId, order.PhoneNumber, true);
                    if (customer.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = "Customer Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var custLoyalty = await _repositoryManager.Loyalty.GetLoyaltyByCustomer(customer.Data.Id, order.RestaurantId, true);

                    if (custLoyalty.Status == ResponseStatus.NotFound)
                    {
                        var loyaltyToCreate = new Loyalty()
                        {
                            RestaurantId = order.RestaurantId,
                            CustomerId = customer.Data.Id,
                            Points = loyalty.PointsToAllocate,
                            HasLimit = false,
                            MinSpend = 0
                        };

                        await _repositoryManager.Loyalty.AddLoyalty(loyaltyToCreate, true);


                        //customer.Data.LoyaltyId = loyaltyToCreate.Data.Id;

                        //await _repositoryManager.Customer.UpdateCustomer(customer.Data, true);
                    }
                    else
                    {
                        if (loyalty.MinSpend < totalAmount)
                        {
                            custLoyalty.Data.Points += (totalAmount / loyalty.MinSpend) * loyalty.PointsToAllocate;

                            await _repositoryManager.Loyalty.UpdateLoyalty(custLoyalty.Data, true);
                        }

                        if (order.LoyaltyPoints > custLoyalty.Data.Points)
                        {
                            return new ServiceResponseModel<GetOrderDto>()
                            {
                                Message = $"Customer Does Not Have Enough Points {custLoyalty.Data.Points}",
                                Status = ResponseStatus.Failed
                            };
                        }

                        decimal loyaltyValue = loyalty.LoyaltyValue * order.LoyaltyPoints;

                        totalAmount -= loyaltyValue;

                        orderToAdd.PointsUsed = order.LoyaltyPoints;

                        orderToAdd.PointsValue = loyaltyValue;

                    }
                }


            }



            #endregion

                    var createOrder = await _repositoryManager.Order.AddOrder(orderToAdd, trackChanges);
                    if (createOrder.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = "Failed to add Order",
                            Status = ResponseStatus.Failed
                        };
                    }


                    #region Item and Stock Control
                    var movementLog = new List<StockMovementLog>();
                    var restaurantSetting = restaurant.Data.RestaurantSetting;
                    var stockControl = revenueCenter.Data.StockControl;

                    if (stockControl == true)
                    {
                        foreach (var itemSale in orderToAdd.Items)
                        {
                            if (itemSale.ItemId is not null)
                            {
                                var stock = await _stockMovementLog.StockControl(orderToAdd.RevenueCenterId, itemSale, restaurantSetting, itemSale.Quantity, trackChanges);
                                if (stock.Status != ResponseStatus.Success)
                                {
                                    return new ServiceResponseModel<GetOrderDto>()
                                    {
                                        Message = stock.Message,
                                        Status = ResponseStatus.Failed
                                    };
                                }
                                else if (stock.Status == ResponseStatus.Success)
                                {
                                    movementLog.AddRange(stock.Data);

                                }
                                else
                                {
                                    return new ServiceResponseModel<GetOrderDto>()
                                    {
                                        Message = "Stock Item Not Available",
                                        Status = ResponseStatus.Failed
                                    };
                                }


                            }

                        }

                        await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, trackChanges);
                    }




                    #endregion



        }
                
        }

            // var createResult = await _repositoryManager.Order
            //         .AddMultipleOrders(ordersToAdd, trackChanges);

            // if (createResult.Status == ResponseStatus.Success)
            // {
            //     return new ServiceResponseModel<GetOrderDto>()
            //     {
            //         Data = mapper.Map<GetOrderDto>(createResult.Data),
            //         Message = createResult.Message,
            //         Status = createResult.Status
            //     };
            // }
            
                return new ServiceResponseModel<GetOrderDto>()
                {  
                    Message = "Orders Uploaded Successfully",
                    Status = ResponseStatus.Success
                };
            
            
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrders()
        {
            var orders = await _repositoryManager.Order
                .GetAllOrders(false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<GetOrderAmountDto> GetOrderAmountFilter(DateFilter model, string staffId)
        {
            // var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            // if (revenueCenter.Status == ResponseStatus.NotFound)
            // {
            //     return null;
            // }

            var staff = await _repositoryManager.Staff.GetStaff(staffId, false);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            bool isAdmin = false;

            if (staff.Data.RoleName != Roles.Waiter && staff.Data.RoleName != Roles.Waitress)
            {
                isAdmin = true;
            }

            var orders = _repositoryManager.Order.GetDailyBarFilter(model, staffId, false, isAdmin, staff.Data.RestaurantId);

            return new GetOrderAmountDto()
            {
                AmountSold = orders.Sum(c => c.TotalAmount)

            };

        }

        public async Task<GetOrderAmountDto> GetOrderAmount(string staffId)
        {
            // var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            // if (revenueCenter.Status == ResponseStatus.NotFound)
            // {
            //     return null;
            // }

            var staff = await _repositoryManager.Staff.GetStaff(staffId, false);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            bool isAdmin = false;

            if (staff.Data.RoleName != Roles.Waiter && staff.Data.RoleName != Roles.Waitress)
            {
                isAdmin = true;
            }

            var orders = _repositoryManager.Order.GetDailyBar(staffId, false, isAdmin, staff.Data.RestaurantId);

            return new GetOrderAmountDto()
            {
                AmountSold = orders.Sum(c => c.TotalAmount)

            };

        }

        public async Task<GetOrderAmountDto> GetOrderAmountQuickService(string staffId)
        {
            // var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            // if (revenueCenter.Status == ResponseStatus.NotFound)
            // {
            //     return null;
            // }

            var staff = await _repositoryManager.Staff.GetStaff(staffId, false);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            var orders = _repositoryManager.Order.GetDailyBar(staffId, false, false, null);

            return new GetOrderAmountDto()
            {
                AmountSold = orders.Sum(c => c.TotalAmount)

            };

        }

        public async Task<GetOrderAmountDto> GetSales(string restaurantId)
        {
            var revenueCenter = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            var orders =  _repositoryManager.Order.ByRestaurant(restaurantId, false);

            return new GetOrderAmountDto()
            {
                AmountSold = orders.Sum(c => c.TotalAmount)

            };

        }

        public async Task<GetOrderAmountDto> GetDailySales(string restaurantId)
        {
            var revenueCenter = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            var orders =  _repositoryManager.Order.DailyByRestaurant(restaurantId, false);

            return new GetOrderAmountDto()
            {
                AmountSold = orders.Sum(c => c.TotalAmount)

            };

        }

        public async Task<GetOrderAmountDto> GetRevenueByRes(DateFilter model, string restaurantId)
        {
            var revenueCenter = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            var orders = _repositoryManager.Order.Revenue(model, restaurantId, false);

            return new GetOrderAmountDto()
            {
                AmountSold = orders.Sum(c => c.TotalAmount)

            };

        }

        public async Task<RevenueReportDto> RevenueReport(DateFilter model, string restaurantId, string revenueCenterId)
        {
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (res.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            var orders = _repositoryManager.Order.RevenueReport(model, restaurantId,revenueCenterId, false);
            var items = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false
               && c.Order.IsPaid == true)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .ToList();

            var unpaid = await _repositoryManager.Order.GetAllUnpaidOrdersByRestaurant(restaurantId, false);
            
            var charges = _repositoryManager.ChargeOrder.ListAllCharges(false)
            .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo)
             .Where(c => c.Order.IsRefundOrder == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false
               && c.Order.IsPaid == true)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .ToList();

            decimal discAmt = 0;
            decimal vat = 0;

            foreach (var item in orders)
            {
                vat += item.Items.Sum(c => c.Amount) * (decimal)0.075;
                if(item.Code != null)
                {
                   
                    discAmt += item.DiscountAmount;

                }
                
            }

            return new RevenueReportDto()
            {
                OpenAmount = unpaid.Data.Sum(c => c.TotalAmount),
                GrandTotal = (items.Sum(c => c.Amount) * (decimal)0.075) + items.Sum(c => c.Amount) + orders.Sum(c => c.Tip) + charges.Sum(c => c.Amount) + unpaid.Data.Sum(c => c.TotalAmount),
                TotalTip = orders.Sum(c => c.Tip),
                TotalCharges = charges.Sum(c => c.Amount),
                ItemRevenue =  items.Sum(c => c.Amount),
                TotalRevenue = (items.Sum(c => c.Amount) * (decimal)0.075) + items.Sum(c => c.Amount) + orders.Sum(c => c.Tip) + charges.Sum(c => c.Amount),
                TotalDiscount = discAmt,
                TotalVAT = items.Sum(c => c.Amount) * (decimal)0.075,

            };

        }

        public async Task<GetOrderAmountDto> ZenbedRev(DateFilter model, string restaurantId)
        {
            var revenueCenter = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            var orders = _repositoryManager.Order.Revenue(model, restaurantId, false);

            return new GetOrderAmountDto()
            {
                AmountSold = orders.Select(c => c.PaymentChannels.Where(c => c.Channel == Channel.RoomCheck.ToString())).Sum(c => c.Sum(c => c.AmountPaid)) ,

            };

        }

        public async Task<GetOrderAmountDto> SynergyFDRev(DateFilter model, string restaurantId, string revCenterId)
        {
            var revenueCenter = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return null;
            }


            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null)
            .Where(c => c.Item.ItemClass.ItemCategory == "Food" || c.Item.ItemClass.ItemCategory == "Drink")
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => c.IsActive == true)
               .Where(c => (string.IsNullOrEmpty(revCenterId) || c.Order.RevenueCenterId == revCenterId))
               .Where(c => c.Amount > 0)
               .ToList();


            return new GetOrderAmountDto()
            {
                AmountSold = _itemClassGroup.Sum(c => c.Amount)//orders.Select(c => c.Items.Where(c => c.ItemClass.ItemCategory == "Food" || c.ItemClass.ItemCategory == "Drink")).Sum(c => c.Sum(c => c.Amount)) ,

            };

        }

        public async Task<GetOrderChannelAmountDto> GetOrderAmountByChannel(string staffId, string revenueCenterId)
        {

            var restaurant = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            var staff = await _repositoryManager.Staff.GetStaff(staffId, false);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return null;
            }

            var orders = _repositoryManager.Order.GetDailyAmount(staffId, revenueCenterId, false);
                //.Select(c => c.PaymentChannels.Where (c => c.Channel == Channel.Cash.ToString()));

            return new GetOrderChannelAmountDto()
            {
                    CashAmount = orders.Select(c => c.PaymentChannels.Where(c => c.Channel == Channel.Cash.ToString())).Sum(c => c.Sum(c => c.AmountPaid)) ,
                    CardAmount = orders.Select(c => c.PaymentChannels.Where(c => c.Channel == Channel.Card.ToString())).Sum(c => c.Sum(c => c.AmountPaid)),
                    TransferAmount = orders.Select(c => c.PaymentChannels.Where(c => c.Channel == Channel.Transfer.ToString())).Sum(c => c.Sum(c => c.AmountPaid)),

            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedOrderDto>>> GetUnpaidOrders(string revenueCenterId)
        {
            var orders = await _repositoryManager.Order
                .GetAllUnpaidOrders(revenueCenterId, false);

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetSimplifiedOrderDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            return new ServiceResponseModel<List<GetSimplifiedOrderDto>>()
            {
                Data = mapper.Map<List<GetSimplifiedOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetUnpaidOrdersByRev(string revenueCenterId)
        {
            var orders = await _repositoryManager.Order
                .GetAllUnpaidOrders(revenueCenterId, false);

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetOrderDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetUnpaidOrderByRestaurant(string restaurantId)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetOrderDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var orders = await _repositoryManager.Order
                .GetAllUnpaidOrdersByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSimplifiedOrderDto>>> GetUnpaidOrdersByStaff(string revenueCenterId, string staffId)
        {
            var orders = await _repositoryManager.Order
                .GetAllUnpaidOrdersByStaff(revenueCenterId, staffId, false);

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetSimplifiedOrderDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

                var staff = await _repositoryManager.Staff.GetStaff(staffId, false);
                if (staff.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel <List<GetSimplifiedOrderDto>>()
                    {
                        Message = "Staff Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

            return new ServiceResponseModel<List<GetSimplifiedOrderDto>>()
            {
                Data = mapper.Map<List<GetSimplifiedOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetWebOrderDto>>> GetPaidWebOrders(string restaurantId, string revenueCenterId)
        {
            var orders = await _repositoryManager.Order
                .GetAllPaidWebOrders(restaurantId, revenueCenterId, false);

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetWebOrderDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            return new ServiceResponseModel<List<GetWebOrderDto>>()
            {
                Data = mapper.Map<List<GetWebOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetWebOrderDto>>> GetOnlineOrders(DateFilter model, string restaurantId, string revenueCenterId)
        {
            var orders = await _repositoryManager.Order
                .GetAllOnlineOrders(model, restaurantId, revenueCenterId, false);


            return new ServiceResponseModel<List<GetWebOrderDto>>()
            {
                Data = mapper.Map<List<GetWebOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetOrdersByStaff(DateTimeFilter model, string staffId)
        {
            var staff = await _repositoryManager.Staff.GetStaff(staffId, false);
                if (staff.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel <List<GetOrderDto>>()
                    {
                        Message = "Staff Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }
            
            
            var orders = await _repositoryManager.Order
                .GetAllOrdersByStaff(model, staffId, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> POSGetOrdersByStaff(DateFilter model, string staffId)
        {
            var staff = await _repositoryManager.Staff.GetStaff(staffId, false);
                if (staff.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel <List<GetOrderDto>>()
                    {
                        Message = "Staff Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }
            
            
            var orders = await _repositoryManager.Order
                .POSGetAllOrdersByStaff(model, staffId, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetKdsOrderDto>>> KdsOrders(string restaurantId, string revCenterId)
        {
            var orders = await _repositoryManager.Order
                .KdsOrders(restaurantId, revCenterId, false);

            return new ServiceResponseModel<List<GetKdsOrderDto>>()
            {
                Data = mapper.Map<List<GetKdsOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetKdsOrderDto>>> DailyOrders(string restaurantId, string revCenterId)
        {
            var orders = await _repositoryManager.Order
                .DailyOrders(restaurantId, revCenterId, false);

            return new ServiceResponseModel<List<GetKdsOrderDto>>()
            {
                Data = mapper.Map<List<GetKdsOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

       

        public async Task<ServiceResponseModel<List<GetKdsOrderDto>>> SearchBySlug(string restaurantId, string revenueCenterId, string slug, bool trackChanges)
        {

            var rev = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (rev.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<GetKdsOrderDto>>()
                {
                    Message = "Revenue Center Not Found",
                    Status = ResponseStatus.NotFound

                };
            }

            var getOrders =  _repositoryManager.Order.KdsSearch(restaurantId, revenueCenterId, trackChanges);
           

            var orders = OrderSearch.SearchBySlug(getOrders, slug);
           

            return new ServiceResponseModel<List<GetKdsOrderDto>>()
            {
                Data = mapper.Map<List<GetKdsOrderDto>>(orders.ToList()),
                Message = "Success",
                Status = ResponseStatus.Success
            };
        }
        public async Task<ServiceResponseModel<List<GetWebOrderDto>>> GetOrdersByCustomer(DateFilter model, string customerId, int page, int perPage)
        {
            var customer = await _repositoryManager.Customer.GetCustomer(customerId, false);
            if (customer.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<GetWebOrderDto>>()
                {
                    Message = "Customer Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var orders = await _repositoryManager.Order
                .GetAllOrdersByCustomer(model, customer.Data.PhoneNumber, false);

            if (orders.Data.Count <= 0)
            {
                return new ServiceResponseModel<List<GetWebOrderDto>>()
                {
                    //Data = mapper.Map<List<GetWebOrderDto>>(paginatedResult),
                    Message = "Empty",
                    //Total = total,
                    Status = orders.Status
                };
            }

            var total = orders.Data.Count;

            var paginatedResult = orders.Data.Paginate(page, perPage);

            return new ServiceResponseModel<List<GetWebOrderDto>>()
            {
                Data = mapper.Map<List<GetWebOrderDto>>(paginatedResult),
                Message = $"{total}",
                Total = total,
                Status = orders.Status
            };
        }

        //customer web orders
        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetOrdersByNumber(DateFilter model, string restaurantId, string phoneNumber)
        {            
            var orders = await _repositoryManager.Order
                .GetAllOrdersByPhone(model, restaurantId, phoneNumber, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }
        
        //synergy assigned member 
        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetOrdersByMember(DateFilter model, string restaurantId, string memberId)
        {
            var orders = await _repositoryManager.Order
                .GetAllOrdersByMember(model, restaurantId, memberId, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        //Fetch All Member Orders
        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetSynergyMemberOrders(DateFilter model, string restaurantId)
        {
            var orders = await _repositoryManager.Order
                .GetSynergyMemberOrders(model, "016421a6-d17a-44ce-8b53-93d8433b86f3", false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        // public async Task<ServiceResponseModel<List<GetSimplifiedOrderDto>>> GetAllPaidOrders(string revenueCenterId)
        // {
        //     var orders = await _repositoryManager.Order
        //         .GetAllPaidOrders(revenueCenterId,false);

        //         var orderChannel = orders.Data.Where(c => c.PaymentChannels)

        //     return new ServiceResponseModel<List<GetSimplifiedOrderDto>>()
        //     {
        //         Data = mapper.Map<List<GetSimplifiedOrderDto>>(orders.Data),
        //         Message = orders.Message,
        //         Status = orders.Status
        //     };
        // }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetAllReadyOrders(string restaurantId, string revenueCenterId)
        {
            var orders = await _repositoryManager.Order
                .GetAllReadyOrders(restaurantId, revenueCenterId, false);

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetOrderDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetNonReadyOrders(string restaurantId, string revenueCenterId)
        {
            var orders = await _repositoryManager.Order
                .GetNonReadyOrders(restaurantId, revenueCenterId, false);

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetOrderDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> FireStoreOrders(FireStoreOrders orders)
        {
            var fetchOrders = new List<GetOrderDto>();
            foreach (var orderId in orders.OrderIds)
            {
                var orderExist = await _repositoryManager.Order.GetOrder(orderId, false);
                if (orderExist.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<List<GetOrderDto>>()
                    {
                        Message = $"Order with Id {orderId} Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                fetchOrders.Add(mapper.Map<GetOrderDto>(orderExist.Data));
            }

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = fetchOrders,
                Message = "Success",
                Status = ResponseStatus.Success
            };
            
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrdersByTableId(string revenueCenterId, string tableId, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetOrderDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var table = await _repositoryManager.Table.GetTable(tableId, trackChanges);
            if (table.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetOrderDto>>()
                {
                    Message = "Table Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var orders = await _repositoryManager.Order
                .ListAllOrdersByTableId(tableId, revenueCenterId, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrdersBySession(string sessionId, string restaurantId)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);

            var orders = _repositoryManager.Order.OrderSessions(restaurantId, false)
               .Where(c => c.SessionId == sessionId && c.HasRefunds == false );

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders),
                // Message = orders.Message,
                // Status = orders.Status
            };

        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrdersByRes(string restaurantId, bool trackChanges)
        {
            // var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            // if (revenueCenter.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel <List<GetOrderDto>>()
            //     {
            //         Message = "RevenueCenter Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
        // }

            
            var orders = await _repositoryManager.Order
                .GetAllByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrdersByRevCenter(string revenueCenterId, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetOrderDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            
            var orders = await _repositoryManager.Order
                .ListAllOrdersByRevCenter(revenueCenterId, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders.Data),
                Message = orders.Message,
                Status = orders.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> GetOrder(string orderId, bool trackChanges)
        {
            var result = await _repositoryManager.Order.GetOrder(orderId, trackChanges);

            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetKdsOrderDto>> GetKdsOrderBySlug(string slug, bool trackChanges)
        {
            var result = await _repositoryManager.Order.GetOrderBySlug(slug, trackChanges);

            return new ServiceResponseModel<GetKdsOrderDto>()
            {
                Data = mapper.Map<GetKdsOrderDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> GetOrderBySlug(string slug, bool trackChanges)
        {
            var result = await _repositoryManager.Order.GetOrderBySlug(slug, trackChanges);

            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> VoidOrder(VoidOrder model)
        {
            var checkForOrder = await _repositoryManager.Order.Void(model.OrderId, true);

            if (checkForOrder.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var receiver = await _repositoryManager.Staff.GetStaff(model.VoidedById, true);

            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(receiver.Data.RoleId, checkForOrder.Data.RestaurantId, true);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("VOID_ORDER") ))
            // {
            //     return new ServiceResponseModel<GetOrderDto>()
            //     {
            //         Message = "You are not authorized to void orders",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            checkForOrder.Data.VoidReason = model.VoidReason;
            checkForOrder.Data.OrderStatus = OrderStatus.Void;
            checkForOrder.Data.IsVoid = true;
            checkForOrder.Data.VoidedById = model.VoidedById;
            checkForOrder.Data.LastModifiedDate = DateTime.UtcNow;
            //checkForOrder.Data.IsActive = false;
            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {

                if (checkForOrder.Data.OrderType == OrderType.FineDining.ToString() )
                {

                    var tableUpdate = await _repositoryManager.Table.GetTable(checkForOrder.Data.TableId, true);
                    tableUpdate.Data.TableStatus = TableStatus.InActive;

                    var updateTable = await _repositoryManager.Table.UpdateTable(tableUpdate.Data, true);

                }

                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order Voided Successfully",
                    Status = ResponseStatus.Success
                };

            }
            else
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Failed To Void Order",
                    Status = ResponseStatus.Failed
                };
            }
            
        }

        public async Task<ServiceResponseModel<GetOrderDto>> VoidMultiOrder(string restaurantId, VoidOrder model)
        {
            var orders = await  _repositoryManager.Order.GetAllByRestaurant(restaurantId, true);

            var toUpdate = new List<Order> ();
            
            foreach (var order in orders.Data)
            {
                var checkForOrder = await _repositoryManager.Order.Void(order.Id, true);

                if (checkForOrder.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Order not found",
                        Status = ResponseStatus.NotFound
                    };
                }

                //var receiver = await _repositoryManager.Staff.GetStaff(model.VoidedById, true);

                checkForOrder.Data.VoidReason = model.VoidReason;
                checkForOrder.Data.OrderStatus = OrderStatus.Void;
                checkForOrder.Data.IsVoid = true;
                checkForOrder.Data.VoidedById = model.VoidedById;
                checkForOrder.Data.LastModifiedDate = DateTime.UtcNow;

                toUpdate.Add(checkForOrder.Data);

                //checkForOrder.Data.IsActive = false;

                // var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);
                // if (updateResult.Status == ResponseStatus.Success)
                // {

                //     if (checkForOrder.Data.OrderType == OrderType.FineDining.ToString() )
                //     {

                //         var tableUpdate = await _repositoryManager.Table.GetTable(checkForOrder.Data.TableId, true);
                //         tableUpdate.Data.TableStatus = TableStatus.InActive;

                //         var updateTable = await _repositoryManager.Table.UpdateTable(tableUpdate.Data, true);

                //     }

                //     return new ServiceResponseModel<GetOrderDto>()
                //     {
                //         Message = "Order Voided Successfully",
                //         Status = ResponseStatus.Success
                //     };

                // }
                // else
                // {
                //     return new ServiceResponseModel<GetOrderDto>()
                //     {
                //         Message = "Failed To Void Order",
                //         Status = ResponseStatus.Failed
                //     };
                // }


            };

            var updateResult = await _repositoryManager.Order.UpdateOrders(toUpdate);

            return new ServiceResponseModel<GetOrderDto>()
            {
                //Data = mapper.Map<GetOrderDto>(result.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };


                        
        }

        public async Task<ServiceResponseModel<GetOrderDto>> ReadyOrder(string orderId, string staffId, string status)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if(status == "InProgress" && checkForOrder.Data.OrderStatus != OrderStatus.Processing)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order Status Must Be Processing",
                    Status = ResponseStatus.Failed
                };
            }
            else if (status == "Ready" && checkForOrder.Data.OrderStatus != OrderStatus.InProgress)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order Status Must Be In Progress",
                    Status = ResponseStatus.Failed
                };
            }
            else if (status == "Processing" && checkForOrder.Data.OrderStatus != OrderStatus.Completed)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order Has Not Been Paid For",
                    Status = ResponseStatus.Failed
                };
            }

            if(status == "InProgress")
            {
                checkForOrder.Data.OrderStatus = OrderStatus.InProgress;
            }
            else if (status == "Ready")
            {
                checkForOrder.Data.OrderStatus = OrderStatus.Ready;
            }
            else if (status == "Processing")
            {
                checkForOrder.Data.OrderStatus = OrderStatus.Processing;
            }
            

            // var orderItem = await _repositoryManager.ItemOrder.GetAllItemOrdersByOrder(orderId, true);

            // if (orderItem.Data.Count > 0)
            // {
            //     foreach (var itemOrder in orderItem.Data)

            //     if(itemOrder.ItemStatus != ItemStatus.Fulfilled)
            //     {
            //         return new ServiceResponseModel<GetOrderDto>()
            //         {
            //             Message = "All Items must be Readied Before Proceeding",
            //             Status = ResponseStatus.Failed
            //         };
            //     }

            // }

            var orderLog = new OrderLog()
            {
                RestaurantId = checkForOrder.Data.RestaurantId,
                RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                OrderId = checkForOrder.Data.Id,
                OrderDate = DateTime.UtcNow,
                Activity = "Order Readied",
                StaffId = staffId
            };

            await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);

                //checkForOrder.Data.OrderStatus = OrderStatus.Ready;
            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            if (checkForOrder.Data.Restaurant.WhatsappEnabled == true && !string.IsNullOrEmpty(checkForOrder.Data.PhoneNumber) && checkForOrder.Data.OrderStatus == OrderStatus.Ready)
            {
                await _whatsappService.SendText(checkForOrder.Data.Restaurant.BusinessId, new SendWhatsappText()
                {
                    PhoneNumber = checkForOrder.Data.PhoneNumber,
                    TextContent = $"Dear {checkForOrder.Data.CustomerName}, Your Order {checkForOrder.Data.Slug} is now Ready for {checkForOrder.Data.ServiceType}",
                   
                });
            }

            if (checkForOrder.Data.Restaurant.WhatsappEnabled == true && !string.IsNullOrEmpty(checkForOrder.Data.PhoneNumber) && checkForOrder.Data.OrderStatus == OrderStatus.InProgress)
            {
                await _whatsappService.SendText(checkForOrder.Data.Restaurant.BusinessId, new SendWhatsappText()
                {
                    PhoneNumber = checkForOrder.Data.PhoneNumber,
                    TextContent = $"Dear {checkForOrder.Data.CustomerName}, Your Order {checkForOrder.Data.Slug} is now {checkForOrder.Data.OrderStatus.ToString()} and will be ready in {checkForOrder.Data.Restaurant.AvgPrepTime} minutes",
                   
                });
            }

            if (checkForOrder.Data.Restaurant.WhatsappEnabled == true && !string.IsNullOrEmpty( checkForOrder.Data.PhoneNumber) && checkForOrder.Data.OrderStatus == OrderStatus.Processing)
            {
                await _whatsappService.SendText(checkForOrder.Data.Restaurant.BusinessId, new SendWhatsappText()
                {
                    PhoneNumber = checkForOrder.Data.PhoneNumber,
                    TextContent = $"Dear {checkForOrder.Data.CustomerName}, Your Order {checkForOrder.Data.Slug} is now {checkForOrder.Data.OrderStatus.ToString()}",
                   
                });
            }

            // #region create chowdeck delivery
            // const string FI_ACCOUNTID = "b540d3bc-9bb4-43ab-9c7b-5869c51a9d76";
            // const string CURRENCY_ID = "45852f0c-84fa-410c-b66c-1ffec56e5cd8";

            //         // var bankCode = await _embedlyService.GetBankAndCode();

            //         // var code = bankCode.Data.FirstOrDefault(c => c.bankName.ToLower() == "sterling bank");

            //         var fiAccount = await _repositoryManager.Restaurant.GetRestaurant(FI_ACCOUNTID, true);
            //         if (fiAccount.Status != ResponseStatus.Success)
            //         {
            //             return new ServiceResponseModel<GetOrderDto>()
            //             {

            //                 Message = "FI Account Not Found",
            //                 Status = ResponseStatus.NotFound
            //             };
            //         }
                    
            //         var embedPay = await _embedlyService.InterBankTransfer( new InterBankTransferRequestDto()
            //         {
            //             amount = checkForOrder.Data.ThirdPartyDeliveryFee,
            //             destinationAccountName = "FoodEase",
            //             destinationAccountNumber = "0000000000",
            //             destinationBankCode = "033",
            //             remarks = $"FoodEase Order {checkForOrder.Data.Slug} Payment",
            //             sourceAccountName = fiAccount.Data.,
            //             sourceAccountNumber = fiAccount.Data.AccountNumber,
            //             currencyId = CURRENCY_ID
            //         });


            //         var chowFee = orderToAdd.ThirdPartyDeliveryFee;
            //         if(orderToAdd.ThirdPartyDelivery.ToLower() == "chowdeck" && chowFee > 0)
            //         {
            //             var chowdeckDelivery = await _chowdeckService.CreateDelivery( new CreateDeliveryDto()
            //             {
            //                 fee_id =  orderToAdd.FeeId,
            //                 item_type = "food",
            //                 user_action = "create",
            //                 reference = createResult.Data.Id.ToString(),
            //                 estimated_order_amount = (int)orderToAdd.TotalAmount,
            //                 customer_delivery_note = orderToAdd.Instructions
            //             });

            //             if(chowdeckDelivery.Status != ResponseStatus.Success)
            //             {
            //                 return new ServiceResponseModel<PayStackOrderResponse>()
            //                 {
            //                     Message = "ChowDeck Delivery Creation Failed",
            //                     Status = ResponseStatus.Failed
            //                 };
            //             }
            //         }

            //         #endregion

            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> SendToKDS(SendToKDS model)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(model.OrderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForOrder.Data.OrderStatus = OrderStatus.Completed;
            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> POSSendToKDS(string orderId, string staffId)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForOrder.Data.OrderStatus != OrderStatus.Processing)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order Status Must Be Processing",
                    Status = ResponseStatus.Failed
                };
            }

            var orderLog = new OrderLog()
            {
                RestaurantId = checkForOrder.Data.RestaurantId,
                RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                OrderId = checkForOrder.Data.Id,
                OrderDate = DateTime.UtcNow,
                Activity = "Order In Progress",
                StaffId = staffId


            };

            await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);


            checkForOrder.Data.OrderStatus = OrderStatus.Completed;
            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetKdsOrderDto>> AssignToDriver(string orderId, string staffId)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetKdsOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForOrder.Data.OrderStatus != OrderStatus.Ready)
            {
                return new ServiceResponseModel<GetKdsOrderDto>()
                {
                    Message = "Order Status Must Be Ready",
                    Status = ResponseStatus.Failed
                };
            }

            var staff = await _repositoryManager.Staff.GetStaff(staffId, true);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetKdsOrderDto>()
                {
                    Message = "Driver not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var orderLog = new OrderLog()
            {
                RestaurantId = checkForOrder.Data.RestaurantId,
                RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                OrderId = checkForOrder.Data.Id,
                OrderDate = DateTime.UtcNow,
                Activity = $"Order Assigned to Driver {staff.Data.FirstName + " " + staff.Data.LastName} with PhoneNumber {staff.Data.PhoneNumber}",
                StaffId = staffId

            };

            await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);


            checkForOrder.Data.DriverId = staffId;
            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            await _whatsappService.SendText(checkForOrder.Data.Restaurant.BusinessId, new SendWhatsappText()
                {
                    PhoneNumber = checkForOrder.Data.PhoneNumber,
                    TextContent = $"Dear {checkForOrder.Data.CustomerName}, Your Order Assigned to Driver {staff.Data.FirstName + " " + staff.Data.LastName} with PhoneNumber {staff.Data.PhoneNumber}",
                   
                });

            return new ServiceResponseModel<GetKdsOrderDto>()
            {
                Data = mapper.Map<GetKdsOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetKdsOrderDto>> AssignToExternalDriver(string orderId, AddExtDriverDto staff)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetKdsOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForOrder.Data.OrderStatus != OrderStatus.Ready)
            {
                return new ServiceResponseModel<GetKdsOrderDto>()
                {
                    Message = "Order Status Must Be Ready",
                    Status = ResponseStatus.Failed
                };
            }

            var orderLog = new OrderLog()
            {
                RestaurantId = checkForOrder.Data.RestaurantId,
                RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                OrderId = checkForOrder.Data.Id,
                OrderDate = DateTime.UtcNow,
                Activity = $"Order Assigned to Driver {staff.DriverName} with PhoneNumber {staff.PhoneNumber}",
                StaffId = null

            };

            await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);


            checkForOrder.Data.DriverPhoneNumber = staff.PhoneNumber;
            checkForOrder.Data.DriverName = staff.DriverName;
            checkForOrder.Data.DriverId = null;

            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            await _whatsappService.SendText(checkForOrder.Data.Restaurant.BusinessId, new SendWhatsappText()
                {
                    PhoneNumber = checkForOrder.Data.PhoneNumber,
                    TextContent = $"Dear {checkForOrder.Data.CustomerName}, Your Order Assigned to Driver {staff.DriverName} with PhoneNumber {staff.PhoneNumber}",

                });

            return new ServiceResponseModel<GetKdsOrderDto>()
            {
                Data = mapper.Map<GetKdsOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> ProcessOrder(string orderId, string staffId)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForOrder.Data.OrderStatus != OrderStatus.Completed)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order Has Not Been Paid For",
                    Status = ResponseStatus.Failed
                };
            }

            var orderLog = new OrderLog()
            {
                RestaurantId = checkForOrder.Data.RestaurantId,
                RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                OrderId = checkForOrder.Data.Id,
                OrderDate = DateTime.UtcNow,
                Activity = "Order Processing",
                StaffId = staffId


            };

            await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);


            checkForOrder.Data.OrderStatus = OrderStatus.Processing;
            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetItemOrderDto>> AddItemToOrder(AddOrderItemDto orderDto, bool trackChanges)
        {
            if (await _repositoryManager.Order.GetOrder(orderDto.OrderId, false) is null)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingItem = await _repositoryManager.Item.GetItem(orderDto.ItemId, false);
            if (existingItem.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Item not found",
                    Status = ResponseStatus.NotFound
                };
            }
            var itemOrderToAdd = new ItemOrder()
            {
                OrderId = orderDto.OrderId,
                Name = orderDto.Name,
                ItemId = existingItem.Data.Id,
                ItemPackageId = null,
                ItemParentId = null,
                ItemPreparationAreaId = orderDto.ItemPreparationAreaId,
                Amount = orderDto.Amount,
                ItemStatus = ItemStatus.InProgress,
                Quantity = orderDto.Quantity
            };

            var createResult = await _repositoryManager.ItemOrder
            .AddItemOrder(itemOrderToAdd, trackChanges);

            if (createResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to add Item to Order",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<GetItemOrderDto>>> AddItemsToOrder(string orderId, List<AddOrderItemDto> orderDto, bool trackChanges)
        {
            var order = await _repositoryManager.Order.GetOrder(orderId, true);
            if( order.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetItemOrderDto>>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            decimal totalAmount = 0;
            var itemOrderToAdd = new List<ItemOrder> ();

            foreach (var item in orderDto)
            {
                if (item.ItemId is not null)
                {
                    var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, false);
                    if( existingItem.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<List<GetItemOrderDto>>()
                        {
                            Message = "Item not found",
                            Status = ResponseStatus.NotFound
                        };
                    }
                }
                if (item.ItemPackageId is not null)
                {
                    var existingItemPa = await _repositoryManager.ItemPackage.GetItemPackage(item.ItemPackageId, false);
                    if( existingItemPa.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<List<GetItemOrderDto>>()
                        {
                            Message = "Item Package not found",
                            Status = ResponseStatus.NotFound
                        };
                    }
                }
                if (item.ItemParentId is not null)
                {
                    var existingItemPar = await _repositoryManager.ItemParent.GetItemParent(item.ItemParentId, false);
                    if( existingItemPar.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<List<GetItemOrderDto>>()
                        {
                            Message = "Item Parent not found",
                            Status = ResponseStatus.NotFound
                        };
                    }
                }
                if (item.ItemRecipeId is not null)
                {
                    var existingItemRec = await _repositoryManager.ItemRecipe.GetItemRecipe(item.ItemRecipeId, false);
                    if( existingItemRec.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<List<GetItemOrderDto>>()
                        {
                            Message = "Item Recipe not found",
                            Status = ResponseStatus.NotFound
                        };
                    }
                }
                    itemOrderToAdd.Add(new ItemOrder()
                    {
                        OrderId = orderId,
                        Name = item.Name,
                        ItemId = item.ItemId,
                        ItemPackageId = item.ItemPackageId,
                        ItemParentId = item.ItemParentId, 
                        ItemRecipeId = item.ItemRecipeId,  
                        ItemPreparationAreaId = item.ItemPreparationAreaId,
                        Amount = item.Amount,
                        ItemStatus = ItemStatus.InProgress,
                        Quantity = item.Quantity,
                        SalesChannel = item.SalesChannel
                    });

                    var itemsTotal = item.Amount ;

                    totalAmount +=  itemsTotal;
            }

            order.Data.TotalAmount += totalAmount;

            //var update = await _repositoryManager.Order.UpdateOrder(order.Data, true); 

            var createResult = await _repositoryManager.ItemOrder
                    .AddMultiToOrder(orderId, itemOrderToAdd, trackChanges);

            if (createResult.Status == ResponseStatus.Success)
            {
                var update = await _repositoryManager.Order.UpdateOrder(order.Data, true); 
                return new ServiceResponseModel<List<GetItemOrderDto>>()
                {
                    Data = mapper.Map<List<GetItemOrderDto>>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<List<GetItemOrderDto>>()
                {
                    Message = "Failed to add Item to Order",
                    Status = ResponseStatus.Failed
                };
            }
            
        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> AddItemPackageToOrder(AddOrderItemDto orderDto, bool trackChanges)
        {
            if( await _repositoryManager.Order.GetOrder(orderDto.OrderId, false) is null)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingItem = await _repositoryManager.ItemPackage.GetItemPackage(orderDto.ItemId, false);
            if( existingItem.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Item Package not found",
                    Status = ResponseStatus.NotFound
                };
            }
                var itemOrderToAdd = new ItemOrder()
                {
                    OrderId = orderDto.OrderId,
                    Name = orderDto.Name,
                    ItemId = null,
                    ItemPackageId = existingItem.Data.Id,
                    ItemParentId = null,   
                    ItemPreparationAreaId = null,
                    Amount = orderDto.Amount,
                    ItemStatus = ItemStatus.InProgress,
                    Quantity = orderDto.Quantity
                };

                var createResult = await _repositoryManager.ItemOrder
                .AddItemOrder(itemOrderToAdd, trackChanges);

            if (createResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to add Item Package to Order",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> AddItemParentToOrder(AddOrderItemDto orderDto, bool trackChanges)
        {
            if( await _repositoryManager.Order.GetOrder(orderDto.OrderId, false) is null)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingItem = await _repositoryManager.ItemParent.GetItemParent(orderDto.ItemId, false);
            if( existingItem.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Item Parent not found",
                    Status = ResponseStatus.NotFound
                };
            }
                var itemOrderToAdd = new ItemOrder()
                {
                    OrderId = orderDto.OrderId,
                    Name = orderDto.Name,
                    ItemId = null,
                    ItemPackageId = null,
                    ItemParentId = existingItem.Data.Id,   
                    ItemPreparationAreaId = null,
                    Amount = orderDto.Amount,
                    ItemStatus = ItemStatus.InProgress,
                    Quantity = orderDto.Quantity
                };

                var createResult = await _repositoryManager.ItemOrder
                .AddItemOrder(itemOrderToAdd, trackChanges);

            if (createResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to add Item Parent to Order",
                    Status = ResponseStatus.Failed
                };
            }
        }
        public async Task<ServiceResponseModel<GetItemOrderDto>> AdjustQuantity(string itemOrderId, int adjustQuantity, decimal itemAmount)
        {
            var checkForOrder = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = " Item Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForOrder.Data.Quantity -= adjustQuantity;
            checkForOrder.Data.Amount -= itemAmount;
            
            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForOrder.Data, true);

            var order = await _repositoryManager.Order.GetOrder(checkForOrder.Data.OrderId, true);
            order.Data.TotalAmount -= itemAmount;
            

            if (updateResult.Status == ResponseStatus.Success)
            {
                var update = await _repositoryManager.Order.UpdateOrder(order.Data, true);
                if (update.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetItemOrderDto>()
                    {
                        Message = "Failed to Adjust Order",
                        Status = ResponseStatus.Failed
                    };
                }

                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to Adjust Order",
                    Status = ResponseStatus.Failed
                };
            }

        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemFromOrder(string itemOrderId, string itemId, string itemParentId, string itemPackageId, string itemRecipeId)
        {
            var checkForOrder = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = " Item Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (itemId is not null)
            {
                var item = await _repositoryManager.Item.GetItem(itemId, true);

                if (item.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemOrderDto>()
                    {
                        Message = " Item does not exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                checkForOrder.Data.ItemId = null;
            }
            
                if (itemParentId is not null)
                {
                    var itemParent = await _repositoryManager.ItemParent.GetItemParent(itemParentId, true);

                    if (itemParent.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemOrderDto>()
                        {
                            Message = " Item Parent does not exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    checkForOrder.Data.ItemParentId = null;
                }

                    if (itemPackageId is not null)
                    {

                        var itemPackage = await _repositoryManager.ItemPackage.GetItemPackage(itemPackageId, true);

                        if (itemPackage.Status == ResponseStatus.NotFound)
                        {
                            return new ServiceResponseModel<GetItemOrderDto>()
                            {
                                Message = " Item Package does not exist",
                                Status = ResponseStatus.NotFound
                            };
                        }
                        checkForOrder.Data.ItemPackageId = null;
                    }


                        if (itemRecipeId is not null)
                        {

                            var itemRecipe = await _repositoryManager.ItemRecipe.GetItemRecipe(itemRecipeId, true);

                            if (itemRecipe.Status == ResponseStatus.NotFound)
                            {
                                return new ServiceResponseModel<GetItemOrderDto>()
                                {
                                    Message = " Item Recipe does not exist",
                                    Status = ResponseStatus.NotFound
                                };
                            }
                            checkForOrder.Data.ItemRecipeId = null;
                        }
            checkForOrder.Data.IsActive = false;

            var order = await _repositoryManager.Order.GetOrder(checkForOrder.Data.OrderId, true);
            var orderAmount = order.Data.TotalAmount - checkForOrder.Data.Amount;
            order.Data.TotalAmount = orderAmount;

            var update = await _repositoryManager.Order.UpdateOrder(order.Data, true);
            if (update.Status != ResponseStatus.Success)
            {
                 return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to Remove Item From Order",
                    Status = ResponseStatus.Failed
                };
            }

            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForOrder.Data, true);

            if (updateResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to Remove Item From Order",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemsFromOrder(string itemOrderId,  RemoveItemFromOrderDto model)
        {
            var checkForItemOrder = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, true);

            if (checkForItemOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = " Item Order not found",
                    Status = ResponseStatus.NotFound
                };
            } 
            
            if(checkForItemOrder.Data.ItemStatus == ItemStatus.Removed)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = " Item has already been removed",
                    Status = ResponseStatus.NotFound
                };
            }

            if(checkForItemOrder.Data.IsActive == false)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = " Item has already been removed",
                    Status = ResponseStatus.NotFound
                };
            }

           

            // if (model.ItemId is not null)
            // {
            //     checkForItemOrder.Data.ItemId = null;
            // }
          
            // if (model.ItemParentId is not null)
            // {
            //     checkForItemOrder.Data.ItemParentId = null;
            // }

   
            // if (model.ItemPackageId is not null)
            // {
            //     checkForItemOrder.Data.ItemPackageId = null;
            // }


            // if (model.ItemRecipeId is not null)
            // {

            //     checkForItemOrder.Data.ItemRecipeId = null;
            // }

            checkForItemOrder.Data.IsActive = false;
            checkForItemOrder.Data.RejectReason = model.DeleteReason;
            checkForItemOrder.Data.ItemStatus = ItemStatus.Removed;
            checkForItemOrder.Data.DeletedById = model.DeletedById;
            checkForItemOrder.Data.LastModifiedDate = DateTime.UtcNow;

            var order = await _repositoryManager.Order.GetOrder(checkForItemOrder.Data.OrderId, true);
            if (order.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "An Error Occured",
                    Status = ResponseStatus.Failed
                };
            }
            var orderAmount = order.Data.TotalAmount - checkForItemOrder.Data.Amount;
            order.Data.TotalAmount = orderAmount;

            var update = await _repositoryManager.Order.UpdateOrder(order.Data, true);
            if (update.Status != ResponseStatus.Success)
            {
                 return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to Remove Item From Order",
                    Status = ResponseStatus.Failed
                };
            }


            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForItemOrder.Data, true);

            if (updateResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to Remove Item From Order",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemPackageFromOrder(string itemOrderId)
        {
            var checkForOrder = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = " Item Order not found",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForOrder.Data.ItemPackageId = null;
            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForOrder.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to Remove Package From Order",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemParentFromOrder(string itemOrderId)
        {
            var checkForOrder = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = " Item Order not found",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForOrder.Data.ItemParentId = null;
            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForOrder.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to Remove Parent From Order",
                    Status = ResponseStatus.Failed
                };
            }

            
        }

        public async Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemRecipeFromOrder(string itemOrderId)
        {
            var checkForOrder = await _repositoryManager.ItemOrder.GetItemOrder(itemOrderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = " Item Order not found",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForOrder.Data.ItemRecipeId = null;
            var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrder(checkForOrder.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Data = mapper.Map<GetItemOrderDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
                };
            }
            else
            {
                return new ServiceResponseModel<GetItemOrderDto>()
                {
                    Message = "Failed to Remove Recipe From Order",
                    Status = ResponseStatus.Failed
                };
            }

            
        }

        public async Task<ServiceResponseModel<GetOrderDto>> UpdateOrder(string orderId, UpdateOrderDto model)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForOrder.Data.GuestCount = model.GuestCount;
            checkForOrder.Data.CustomerName = model.Name;
            checkForOrder.Data.PhoneNumber = model.PhoneNumber;
            checkForOrder.Data.Address = model.Address;
            checkForOrder.Data.Instructions = model.Instructions;
            checkForOrder.Data.FriendName = model.FriendName;
            checkForOrder.Data.FriendNumber = model.FriendNumber;
            checkForOrder.Data.FriendAddress = model.FriendAddress;
            checkForOrder.Data.OrderTime = model.OrderTime;

            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);


            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> AssignMember(string orderId, string phoneNumber)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForOrder.Data.MemberPhoneNo = phoneNumber;

            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);


            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> RefundOrder(string slug, RefundDto model)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrderBySlug(slug, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForOrder.Data.HasBeenRefunded == true )
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order has already been refunded",
                    Status = ResponseStatus.NotFound
                };

            }

            var res = await _repositoryManager.Restaurant.GetRestaurant(checkForOrder.Data.RestaurantId, false);
            
            var staff = await _repositoryManager.Staff.GetStaff(model.RefundedByUserId, true);
                if (staff.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "User Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

            //foreach (var item in checkForOrder.Data.Items)
            //    {
            //        item.IsRefunded = true; 

            //        var update = _repositoryManager.ItemOrder.UpdateItemOrder(item, true);
            //    }



            checkForOrder.Data.HasRefunds = true;
            //checkForOrder.Data.IsRefundOrder = true;
            checkForOrder.Data.HasBeenRefunded = true;

            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {
                
                var transactionToAdd = new OrderTransaction()
                {
                    Description = "Refund Order",
                    RestaurantId = checkForOrder.Data.RestaurantId,
                    RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                    DateCompleted = DateTime.UtcNow,
                    ReferenceNumber = Guid.NewGuid().ToString(),
                    Amount = -1 * checkForOrder.Data.TotalAmount,
                    TransactionType = TransactionType.Debit.ToString(),
                    SourceId = checkForOrder.Data.SourceId,
                    TransactionChannels = checkForOrder.Data.PaymentChannels, 
                };

                var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, true);

                foreach(var itemSale in checkForOrder.Data.Items)
                {
                    if (itemSale.ItemId is not null)
                    {
                        var stock = await _stockMovementLog.RefundOrder(checkForOrder.Data.RevenueCenterId, itemSale, res.Data.RestaurantSetting, itemSale.Quantity, false);
                    }

                }

               
                //if (createTransaction.Status != ResponseStatus.Success)
                //{
                //    return new ServiceResponseModel<GetOrderDto>()
                //    {
                //        Message = "Failed To Refund Order",
                //        Status = ResponseStatus.NotFound
                //    };
                //}



                var refundLog = new RefundLog()
                {
                    RestaurantId = checkForOrder.Data.RestaurantId,
                    Reason = model.Reason, 
                    RefundedByUserId = model.RefundedByUserId,
                    SupplimentaryOrderId = null, 
                    NewOrderId = null,
                    Amount = checkForOrder.Data.TotalAmount,
                    OrderId = checkForOrder.Data.Id, 
                    OrderDate = checkForOrder.Data.DateCreated,
                };
                

                var createRefund = await _repositoryManager.RefundLog.AddRefundLog(refundLog, true);
                //if (createRefund.Status != ResponseStatus.Success)
                //{
                //    return new ServiceResponseModel<GetOrderDto>()
                //    {
                //        Message = "An Error Occured",
                //        Status = ResponseStatus.NotFound
                //    };
                //}


            }


            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> MultiRefundOrder(string restaurantId, RefundDto model)
        {

            var orders =  _repositoryManager.Order.DailyByRestaurant(restaurantId, true)
            .Where( c => c.RestaurantId == restaurantId)
            .ToList();
            
            var count = orders.Count();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, true);
            var movementLog = new List<StockMovementLog>();
            var toUp = new List<Order>();

            foreach(var order in orders)
            {

                if (order.HasBeenRefunded == true )
                {
                    continue;

                }
                else
                {
                    
                    // var staff = await _repositoryManager.Staff.GetStaff(model.RefundedByUserId, false);
                    // if (staff.Status != ResponseStatus.Success)
                    // {
                    //     return new ServiceResponseModel<GetOrderDto>()
                    //     {
                    //         Message = "User Does Not Exist",
                    //         Status = ResponseStatus.NotFound
                    //     };
                    // } 
                    
                    order.HasRefunds = true;
                    //checkForOrder.Data.IsRefundOrder = true;
                    order.HasBeenRefunded = true;

                    var updat = await _repositoryManager.Order.UpdateOrder(order, true);
                    if (updat.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = $"Failed to Update {order.Id}",
                            Status = ResponseStatus.Failed
                        };
                    }

                    // foreach(var sale in order.Items)
                    // {
                    //     if (sale.ItemId != null)
                    //     {
                    //         var stock = await _stockMovementLog.RefundOrder(order.RevenueCenterId, sale, res.Data.RestaurantSetting, sale.Quantity,false);
                    //         if (stock.Status != ResponseStatus.Success)
                    //         {
                    //             return new ServiceResponseModel<GetOrderDto>()
                    //                 {
                    //                     Message = stock.Message,
                    //                     Status = ResponseStatus.Failed
                    //                 };   
                    //         }

                    //         else if(stock.Status == ResponseStatus.Success)
                    //         {
                    //             movementLog.AddRange(stock.Data);

                    //         }
                    //     }
                    // }


                    
                    
                        // var transactionToAdd = new OrderTransaction()
                        // {
                        //     Description = "Refund Order",
                        //     RestaurantId = order.RestaurantId,
                        //     RevenueCenterId = order.RevenueCenterId,
                        //     DateCompleted = DateTime.UtcNow,
                        //     ReferenceNumber = Guid.NewGuid().ToString(),
                        //     Amount = -1 * order.TotalAmount,
                        //     TransactionType = TransactionType.Debit.ToString(),
                        //     SourceId = order.SourceId,
                        //     TransactionChannels = order.PaymentChannels, 
                        // };

                        // var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, true);

                    
                        //if (createTransaction.Status != ResponseStatus.Success)
                        //{
                        //    return new ServiceResponseModel<GetOrderDto>()
                        //    {
                        //        Message = "Failed To Refund Order",
                        //        Status = ResponseStatus.NotFound
                        //    };
                        //}



                        // var refundLog = new RefundLog()
                        // {
                        //     RestaurantId = order.RestaurantId,
                        //     Reason = model.Reason, 
                        //     RefundedByUserId = model.RefundedByUserId,
                        //     SupplimentaryOrderId = null, 
                        //     NewOrderId = null,
                        //     Amount = order.TotalAmount,
                        //     OrderId = order.Id, 
                        //     OrderDate = order.DateCreated,
                        // };
                        

                        // var createRefund = await _repositoryManager.RefundLog.AddRefundLog(refundLog, true);
                        //if (createRefund.Status != ResponseStatus.Success)
                        //{
                        //    return new ServiceResponseModel<GetOrderDto>()
                        //    {
                        //        Message = "An Error Occured",
                        //        Status = ResponseStatus.NotFound
                        //    };
                        //}

                    toUp.Add(order);
                    
                }


            }
    

           var updateResult = await _repositoryManager.Order.UpdateOrders(toUp);


            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetRefundDto>>> GetRefundOrders(DateFilter model,string restaurantId, string revenueCenterId)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetRefundDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var orders = _repositoryManager.Order
                .RefundOrders(model, restaurantId, revenueCenterId, false);

            var result = orders.Select(c => new GetRefundDto
            {
                OrderId = c.Id,
                Amount = c.TotalAmount,
                RestaurantId = c.RestaurantId,
                RefundedByUserId = c.CreatedById,
                RefundedByUser = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                DateCreated = c.DateCreated,
                
                //RefundedByUserId = c.
                

            });

            return new ServiceResponseModel<List<GetRefundDto>>()
            {
                Data = result.OrderByDescending(c => c.DateCreated).ToList()
                
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderDto>>> GetAllRefund(DateFilter model,string restaurantId, string revenueCenterId)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetOrderDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var orders = _repositoryManager.Order
                .RefundOrders(model, restaurantId, revenueCenterId, false);

            return new ServiceResponseModel<List<GetOrderDto>>()
            {
                Data = mapper.Map<List<GetOrderDto>>(orders),
                // Message = orders.Message,
                // Status = orders.Status
            };
        }


        public async Task<ServiceResponseModel<GetOrderDto>> OrderPayment(string orderId, OrderPaymentDto model)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //decimal totalAmount = 0;
            decimal totalAmount = checkForOrder.Data.TotalAmount;

            //if(checkForOrder.Data.OrderType != OrderType.FineDining.ToString() )
            //{
            //   return new ServiceResponseModel<GetOrderDto>()
            //        {
            //            Message = "Payments can only be made For FineDining orders",
            //            Status = ResponseStatus.NotFound
            //        };

            //}


            checkForOrder.Data.CustomerName = model.CustomerName;
            // checkForOrder.Data.MemberId = model.MemberId;
            // checkForOrder.Data.MemberPhoneNo = model.PhoneNumber;
            checkForOrder.Data.IsPaid = true;
            checkForOrder.Data.Tip = model.Tip;
            checkForOrder.Data.OrderStatus = OrderStatus.Completed;
            checkForOrder.Data.PaidAt = DateTime.UtcNow;
            checkForOrder.Data.LastModifiedDate = DateTime.UtcNow;

            //totalAmount += model.Tip;

            var orderTaxToAdd = new List<OrderTax>();
            decimal totalTax = 0;
            //decimal totalAmount = checkForOrder.Data.TotalAmount;

            foreach (var tax in model.Taxes)
            {
                var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, true);

                orderTaxToAdd.Add(new OrderTax()
                {
                    OrderId = checkForOrder.Data.Id,   
                    TaxId = existingTax.Data.Id,
                    Amount = tax.Amount,
                    Rate = tax.Rate

                });
                
                totalTax += existingTax.Data.Amount/100;
                //totalAmount += (totalAmount * existingTax.Data.Amount/100);
            }

            checkForOrder.Data.Taxes = orderTaxToAdd;
            if (checkForOrder.Data.TaxExclusive == true)
            {
                var taxedAmount = (totalAmount * totalTax);
                totalAmount += taxedAmount;
            }

            totalAmount += model.Tip;


            var orderChargesToAdd = new List<ChargeOrder>();

            foreach (var charge in model.Charges)
            {
                var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, true);

                if (existingCharge.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "OrderCharge Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                decimal chargeAmt = existingCharge.Data.Amount;

                if (existingCharge.Data.EffectiveDay == DateTime.UtcNow.DayOfWeek)
                {
                    chargeAmt = existingCharge.Data.DayAmount;

                }

                orderChargesToAdd.Add(new ChargeOrder()
                {
                    OrderId = checkForOrder.Data.Id,
                    OrderChargeId = existingCharge.Data.Id,
                    ChargeTypeId = existingCharge.Data.ChargeTypeId,
                    Amount = chargeAmt,
                    RestaurantId = checkForOrder.Data.RestaurantId
                });

                totalAmount += chargeAmt;
            }

            checkForOrder.Data.Charges = orderChargesToAdd;
            //checkForOrder.Data.TotalAmount = totalAmount;
            
            #region Loyalty

            if (model.PhoneNumber != "" && model.LoyaltyPoints > 0 )
            {
                var checkValid = await _repositoryManager.LoyaltyConfig.GetValidLoyaltyConfigByRes(checkForOrder.Data.RestaurantId, true);
                if (checkValid != null)
                {

                    var loyalty = await _repositoryManager.LoyaltyRev.ListLoyalty(true)
                    .Include(c => c.LoyaltyConfig)
                    .FirstOrDefaultAsync(c => c.RevenueCenterId == checkForOrder.Data.RevenueCenterId);

                    if (loyalty == null)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = "Revenue Center Does Not Have Loyalty",
                            Status = ResponseStatus.NotFound
                        };
                    }


                    var customer = await _repositoryManager.Customer.GetCustomerByPhone(checkForOrder.Data.RestaurantId, model.PhoneNumber, true);
                    if (customer.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetOrderDto>()
                        {
                            Message = "Customer Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    var custLoyalty = await _repositoryManager.Loyalty.GetLoyaltyByCustomer(customer.Data.Id, checkForOrder.Data.RestaurantId, true);

                    if (custLoyalty.Status == ResponseStatus.NotFound)
                    {
                        var loyaltyToCreate = new Loyalty()
                        {
                            RestaurantId = checkForOrder.Data.RestaurantId,
                            CustomerId = customer.Data.Id,
                            Points = loyalty.PointsToAllocate,
                            HasLimit = false,
                            MinSpend = 0
                        };

                        await _repositoryManager.Loyalty.AddLoyalty(loyaltyToCreate, true);


                        //customer.Data.LoyaltyId = loyaltyToCreate.Data.Id;

                        //await _repositoryManager.Customer.UpdateCustomer(customer.Data, true);
                    }
                    else
                    {
                        if (loyalty.MinSpend < totalAmount)
                        {
                            custLoyalty.Data.Points += (totalAmount / loyalty.MinSpend) * loyalty.PointsToAllocate;

                            await _repositoryManager.Loyalty.UpdateLoyalty(custLoyalty.Data, true);
                        }

                        if (model.LoyaltyPoints > custLoyalty.Data.Points)
                        {
                            return new ServiceResponseModel<GetOrderDto>()
                            {
                                Message = $"Customer Does Not Have Enough Points {custLoyalty.Data.Points}",
                                Status = ResponseStatus.Failed
                            };
                        }

                        decimal loyaltyValue = loyalty.LoyaltyValue * model.LoyaltyPoints;

                        totalAmount -= loyaltyValue;

                        checkForOrder.Data.PointsUsed = model.LoyaltyPoints;

                        checkForOrder.Data.PointsValue = loyaltyValue;

                    }
                }


            }



            #endregion


            #region Discount
            if (model.DiscountCode is not null)
            {
                decimal discAmt = 0;
                var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(model.DiscountCode, checkForOrder.Data.RestaurantId, true);
                if (existingCode.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Applied Discount Code Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (!existingCode.Data.ItemDiscount)
                {
                    if (existingCode.Data.DiscountUseType == DiscountUseType.Amount.ToString())
                    {
                        discAmt = existingCode.Data.Amount;
                        totalAmount -= discAmt;

                    }
                    else if (existingCode.Data.DiscountUseType == DiscountUseType.Percent.ToString())
                    {
                        discAmt = existingCode.Data.Value / 100;
                        var discount = checkForOrder.Data.TotalAmount * discAmt;
                        totalAmount -= discount;
                    }

                }
                // else
                // {
                //     var orderItemsDict = existingCode.Data.Items.ToDictionary(
                //     item => item.ItemId,
                //     item => item );
                //     if(existingCode.Data.DiscountUseType == DiscountUseType.Amount.ToString())
                //     {
                //         discAmt = existingCode.Data.Amount;
                //         //totalAmount -= discAmt;

                //         foreach(var item in checkForOrder.Data.Items)
                //         {
                //             if(orderItemsDict.TryGetValue(item.ItemId, out var matchingOrderItem))
                //             {
                //                 //discAmt = existingCode.Data.Amount;
                //                 item.Amount -= discAmt;
                //             }
                //         }

                //     }
                //     else if (existingCode.Data.DiscountUseType == DiscountUseType.Percent.ToString())
                //     {
                //         discAmt = existingCode.Data.Value / 100;
                //         //var discount = checkForOrder.Data.TotalAmount * discAmt;
                //         //totalAmount -= discount;
                //         foreach(var item in checkForOrder.Data.Items)
                //         {
                //             if(orderItemsDict.TryGetValue(item.ItemId, out var matchingOrderItem))
                //             {
                //                 //discAmt = existingCode.Data.Amount;
                //                 var discount = item.Amount * discAmt;
                //                 item.Amount -= discount;
                //             }
                //         }
                //     }

                //}



                checkForOrder.Data.DiscountAmount = model.DiscountAmount;
                checkForOrder.Data.DiscountCode = model.DiscountCode;
                checkForOrder.Data.CodeId = existingCode.Data.Id;
                checkForOrder.Data.VoidedById = model.AuthById;
                checkForOrder.Data.IsDiscounted = true;
                //totalAmount += checkForOrder.Data.TotalAmount - model.DiscountAmount;  
                //totalAmount -= model.DiscountAmount;
            }
            // else
            // {
            //     totalAmount += checkForOrder.Data.TotalAmount;
            // }

            #endregion

            var customChannelToAdd = new List<CustomOrderChannel>();

            foreach( var custom in model.CustomChannels)
            {
                var channel = await _repositoryManager.CustomChannel.GetCustomChannel(custom.CustomChannelId, true);
                if (channel.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto> ()
                    {
                        Message = "Custom Channel Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                customChannelToAdd.Add(new CustomOrderChannel()
                {
                    OrderId = checkForOrder.Data.Id,
                    Name = channel.Data.Name,
                    Percentage = custom.Percentage,
                    Description = channel.Data.Description,
                    CustomChannelId = channel.Data.Id,
                    Amount = custom.Amount

                });
            }

            checkForOrder.Data.CustomChannels = customChannelToAdd;

            checkForOrder.Data.TotalAmount = totalAmount;

            var orderChannelsToAdd = new List<OrderPaymentChannel>();

            decimal channelAmt = 0; 

            foreach (var channel in model.PaymentChannels)
            {
                orderChannelsToAdd.Add(new OrderPaymentChannel()
                {
                    OrderId = checkForOrder.Data.Id,
                    RestaurantId = checkForOrder.Data.RestaurantId,
                    Channel = channel.Channel,
                    AmountPaid = channel.AmountPaid,
                    TransactionId = checkForOrder.Data.TransactionId,
                    TransactionType = TransactionType.Credit.ToString()
                });

                channelAmt += channel.AmountPaid;

            }

            checkForOrder.Data.PaymentChannels = orderChannelsToAdd;
            checkForOrder.Data.Change = channelAmt - totalAmount;

            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);
            var updateItem = await _repositoryManager.ItemOrder.UpdateItemOrders(checkForOrder.Data.Items, true);

            if (updateResult.Status == ResponseStatus.Success)
            {
                var transaction = await _repositoryManager.OrderTransaction.GetOrderTransaction(checkForOrder.Data.TransactionId, true);

                transaction.Data.Amount = totalAmount;
                transaction.Data.DateCompleted = DateTime.UtcNow;
                transaction.Data.IsCompleted = true;
                var updateTransaction = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(transaction.Data, true);

                //Stock Reconciliation
                var movementLog = await _repositoryManager.StockMovementLog.ListAllStockMovementLog(true)
                .Include(c => c.StoreLocation)
                .Include(c => c.Item)
                .Where(c => c.OrderId == checkForOrder.Data.Id)
                .ToListAsync();

                foreach (var log in movementLog)
                {
                    log.IsSettled = true;
                    var update = await _repositoryManager.StockMovementLog.UpdateStockMovementLog(log, true);
                }

                if (checkForOrder.Data.OrderType == OrderType.FineDining.ToString())
                {
                    var table = await _repositoryManager.Table.GetTable(checkForOrder.Data.TableId, true);
                    table.Data.TableStatus = TableStatus.InActive;

                    var updateTable = await _repositoryManager.Table.UpdateTable(table.Data, true);
                }

                #region log 

                var orderLog = new OrderLog()
                {
                    RestaurantId = checkForOrder.Data.RestaurantId,
                    RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                    OrderId = checkForOrder.Data.Id,
                    OrderDate = DateTime.UtcNow,
                    Activity = "Order Paid",
                    StaffId = checkForOrder.Data.CreatedById


                };

                await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);
                #endregion
            
            }


            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> WebOrderPayment(string orderId)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //decimal totalAmount = 0;
            decimal totalAmount = checkForOrder.Data.TotalAmount;


           
            checkForOrder.Data.IsPaid = true;
            checkForOrder.Data.LastModifiedDate = DateTime.UtcNow;
           
            checkForOrder.Data.OrderStatus = OrderStatus.Completed;

            //totalAmount += model.Tip;
            
                #region log 

                var orderLog = new OrderLog()
                {
                    RestaurantId = checkForOrder.Data.RestaurantId,
                    RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                    OrderId = checkForOrder.Data.Id,
                    OrderDate = DateTime.UtcNow,
                    Activity = "Order Paid",
                    StaffId = checkForOrder.Data.CreatedById


                };

                await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);
                #endregion

          


            // if (checkForOrder.Data.DiscountCode != null)
            // {
            //     decimal discAmt = 0;
            //     var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(checkForOrder.Data.DiscountCode, checkForOrder.Data.RestaurantId, true);
            //     if (existingCode.Status == ResponseStatus.NotFound)
            //     {
            //         return new ServiceResponseModel<GetOrderDto>()
            //         {
            //             Message = "Applied Discount Code Not Found",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }

            //     if (existingCode.Data.DiscountUseType == DiscountUseType.Amount.ToString())
            //     {
            //         discAmt = existingCode.Data.Amount;


            //     }

            //     else if (existingCode.Data.DiscountUseType == DiscountUseType.Percent.ToString())
            //     {
            //         discAmt = existingCode.Data.Value / 100;
            //         var discount = checkForOrder.Data.TotalAmount * discAmt;
            //     }

            //     existingCode.Data.LimitCount += 1;

            //     await _repositoryManager.DiscountCode.UpdateDiscountCode(existingCode.Data, true);


            //     checkForOrder.Data.DiscountAmount = discAmt;
            //     checkForOrder.Data.IsDiscounted = true;

            // }


            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
        
        public async Task<ServiceResponseModel<GetOrderDto>> WhatsappOrderPayment(string orderId)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //decimal totalAmount = 0;
            decimal totalAmount = checkForOrder.Data.TotalAmount;


           
            checkForOrder.Data.IsPaid = true;
            checkForOrder.Data.LastModifiedDate = DateTime.UtcNow;
           
            checkForOrder.Data.OrderStatus = OrderStatus.Completed;

            #region log 

                var orderLog = new OrderLog()
                {
                    RestaurantId = checkForOrder.Data.RestaurantId,
                    RevenueCenterId = checkForOrder.Data.RevenueCenterId,
                    OrderId = checkForOrder.Data.Id,
                    OrderDate = DateTime.UtcNow,
                    Activity = "Order Paid",
                    StaffId = checkForOrder.Data.CreatedById


                };

                await _repositoryManager.OrderLog.AddOrderLog(orderLog, true);
                #endregion

            //totalAmount += model.Tip;




            // if (checkForOrder.Data.DiscountCode != null)
            // {
            //     decimal discAmt = 0;
            //     var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(checkForOrder.Data.DiscountCode, checkForOrder.Data.RestaurantId, true);
            //     if (existingCode.Status == ResponseStatus.NotFound)
            //     {
            //         return new ServiceResponseModel<GetOrderDto>()
            //         {
            //             Message = "Applied Discount Code Not Found",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }

            //     if (existingCode.Data.DiscountUseType == DiscountUseType.Amount.ToString())
            //     {
            //         discAmt = existingCode.Data.Amount;


            //     }

            //     else if (existingCode.Data.DiscountUseType == DiscountUseType.Percent.ToString())
            //     {
            //         discAmt = existingCode.Data.Value / 100;
            //         var discount = checkForOrder.Data.TotalAmount * discAmt;
            //     }

            //     existingCode.Data.LimitCount += 1;

            //     await _repositoryManager.DiscountCode.UpdateDiscountCode(existingCode.Data, true);


            //     checkForOrder.Data.DiscountAmount = discAmt;
            //     checkForOrder.Data.IsDiscounted = true;

            // }


            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<FoodeaseOrderBookingResponseDto>> AssignToBooking(string orderId, string memberId, string phoneNumber, CancellationToken token)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<FoodeaseOrderBookingResponseDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForOrder.Data.MemberPhoneNo = phoneNumber;
            checkForOrder.Data.MemberId = memberId;

            var result = await _mosaicService.AssignOrderToBooking(new FoodeaseOrderBookingRequestDto()
            {
                MemberId = memberId,
                GuestCount = checkForOrder.Data.GuestCount,
                StaffName = checkForOrder.Data.CreatedBy.FirstName + ' ' + checkForOrder.Data.CreatedBy.LastName,
                Amount = checkForOrder.Data.TotalAmount,
                SalesChannel = checkForOrder.Data.SalesChannel,
                Source = checkForOrder.Data.Source.Name,
                PaymentChannels = checkForOrder.Data.PaymentChannels.Select(c => new SynergyPaymentChannelRequestDto()
                {
                    AmountPaid = c.AmountPaid,
                    Channel = c.Channel,

                }).ToList(),
                OrderItems = checkForOrder.Data.Items.Select(c => new SynergyOrderItemsRequestDto()
                {
                    Name = c.Name,
                    Amount = c.Amount,
                    Price = c.Price,
                    Quantity = c.Quantity,
                    OriginalQuantity = c.OriginalQuantity,
                    SellingPrice = c.SellingPrice

                }).ToList()

            }, token);

            if (result.Status == ResponseStatus.Success)
            {
                var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);
            }



            return new ServiceResponseModel<FoodeaseOrderBookingResponseDto>()
            {
                Data = result.Data,
                Message = result.Message,
                Status = result.Status
            };




        }

        public async Task<ServiceResponseModel<GetOrderDto>> AssignToCustomer(string orderId,string phoneNumber)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

             var phoneCheck = await _repositoryManager.Customer.GetCustomerByPhone(checkForOrder.Data.RestaurantId, phoneNumber, true);         

                if (phoneCheck.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = $"Customer with phone number {phoneNumber} does not exist",
                        Status = ResponseStatus.NotFound
                    };
                }

            checkForOrder.Data.PhoneNumber = phoneCheck.Data.PhoneNumber;
            checkForOrder.Data.CustomerName = phoneCheck.Data.FirstName + ' ' + phoneCheck.Data.LastName;

               
            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);

            
            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };

            
        }

        // public async Task<ServiceResponseModel<GetOrderDto>> MultipleOrderPayment(List<string> OrderIds, List<OrderPaymentDto> model)
        // {
            
        //     foreach (var order in model)
        //     {
        //         foreach (var Id in OrderIds)
        //         {
        //             var checkForOrder = await _repositoryManager.Order.GetOrder(Id, true);

        //             if (checkForOrder.Status == ResponseStatus.NotFound)
        //             {
        //                 return new ServiceResponseModel<GetOrderDto>()
        //                 {
        //                     Message = "Order does not exist",
        //                     Status = ResponseStatus.NotFound
        //                 };
        //             }

                

        //             decimal totalAmount = 0;

        //             if (order.DiscountCode is not null)
        //             {
        //                 var existingCode = await _repositoryManager.DiscountCode.CheckValidityByCode(order.DiscountCode, checkForOrder.Data.RestaurantId, true);
        //                 if (existingCode.Status == ResponseStatus.NotFound)
        //                 {
        //                     return new ServiceResponseModel<GetOrderDto>()
        //                     {
        //                         Message = "Applied Discount Code Not Found",
        //                         Status = ResponseStatus.NotFound
        //                     };
        //                 }

        //                 checkForOrder.Data.DiscountAmount = order.DiscountAmount;
        //                 checkForOrder.Data.DiscountCode = order.DiscountCode;
        //                 checkForOrder.Data.IsDiscounted = true;
        //                 totalAmount += checkForOrder.Data.TotalAmount - order.DiscountAmount;  
        //             }
        //             else
        //             {
        //                 totalAmount += checkForOrder.Data.TotalAmount;

        //             }


        //             checkForOrder.Data.CustomerName = order.CustomerName;
        //             checkForOrder.Data.IsPaid = true;
        //             checkForOrder.Data.OrderStatus = OrderStatus.Completed;

        //             var orderTaxToAdd = new List<OrderTax>();
        //             decimal totalTax = 0;
        //             //decimal totalAmount = checkForOrder.Data.TotalAmount;

        //             foreach (var tax in order.Taxes)
        //             {
        //                 var existingTax = await _repositoryManager.Tax.GetTax(tax.TaxId, true);

        //                 orderTaxToAdd.Add(new OrderTax()
        //                 {
        //                     OrderId = checkForOrder.Data.Id,   
        //                     TaxId = existingTax.Data.Id,
                        
        //                 });
                        
        //                 totalTax += existingTax.Data.Amount/100;
        //                 //totalAmount += (totalAmount * existingTax.Data.Amount/100);
        //             }

        //             checkForOrder.Data.Taxes = orderTaxToAdd;
        //             var taxedAmount = (totalAmount * totalTax);
        //             totalAmount +=  taxedAmount;
                    
        

        //             var orderChargesToAdd = new List<ChargeOrder>();

        //             foreach (var charge in order.Charges)
        //             {
        //                 var existingCharge = await _repositoryManager.OrderCharge.GetOrderCharge(charge.OrderChargeId, true);

        //                 if (existingCharge.Status == ResponseStatus.NotFound)
        //                 {
        //                     return new ServiceResponseModel<GetOrderDto>()
        //                     {
        //                         Message = "OrderCharge Does Not Exist",
        //                         Status = ResponseStatus.NotFound
        //                     };
        //                 }

        //                 orderChargesToAdd.Add(new ChargeOrder()
        //                 {
        //                     OrderId = checkForOrder.Data.Id,
        //                     OrderChargeId = existingCharge.Data.Id,
        //                     ChargeTypeId = existingCharge.Data.ChargeTypeId,
        //                     Amount = existingCharge.Data.Amount
        //                 });

        //                 totalAmount += existingCharge.Data.Amount;
        //             }

        //             checkForOrder.Data.Charges = orderChargesToAdd;
        //             checkForOrder.Data.TotalAmount = totalAmount;

        //             var orderChannelsToAdd = new List<OrderPaymentChannel>();

        //             foreach (var channel in order.PaymentChannels)
        //             {
        //                 orderChannelsToAdd.Add(new OrderPaymentChannel()
        //                 {
        //                     OrderId = checkForOrder.Data.Id,
        //                     RestaurantId = checkForOrder.Data.RestaurantId,
        //                     Channel = channel.Channel,
        //                     AmountPaid = channel.AmountPaid,
        //                     TransactionId = checkForOrder.Data.TransactionId,
        //                     TransactionType = TransactionType.Credit.ToString()
        //                 });

        //             }

        //             checkForOrder.Data.PaymentChannels = orderChannelsToAdd;

        //             var transaction = await _repositoryManager.OrderTransaction.GetOrderTransaction(checkForOrder.Data.TransactionId, true);
        
        //             transaction.Data.Amount = totalAmount ;
        //             transaction.Data.DateCompleted = DateTime.UtcNow;
        //             transaction.Data.IsCompleted = true;
        //             var updateTransaction = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(transaction.Data, true);

                    

                
                
        //         }
        //     }

        //     var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);
            

        //     return new ServiceResponseModel<GetOrderDto>()
        //     {
        //         Data = mapper.Map<GetOrderDto>(updateResult.Data),
        //         Message = updateResult.Message,
        //         Status = updateResult.Status
        //     };
        // }

        


        private async Task<string> GenerateSlug()
        {
            string pattern = @"^[A-Z1-9]{8}";

        Generate:
            var xeger = new Xeger(pattern);
            var code = xeger.Generate();
            if (await _repositoryManager.Order.CodeExists(code) is not null)
            {
                goto Generate;
            }

            return code;
        }
        
        private async Task<string> GenerateWhatsappSlug(string restaurantId, string revenuecenterId)
        {
            string pattern = @"^[A-Z1-9]{5}";

            var today = DateTime.UtcNow.Date;
            var span = today.AddHours(-1);
            var timeSpan = today.AddDays(1);

            var count = await _repositoryManager.Order.ListAllSales(true)
            .Where(c => span <= c.DateCreated && timeSpan >= c.DateCreated)
            .Where(c => c.RevenueCenterId == revenuecenterId && c.RestaurantId == restaurantId)
            .CountAsync(); 

            var sequentialNumber = (count + 1).ToString("D3");

         Generate:
            var xeger = new Xeger(pattern);
            var code = xeger.Generate();
            if (await _repositoryManager.Order.CodeExists(code) is not null)
            {
                goto Generate;
            }

            return $"{code}-{sequentialNumber}";

            
        }

        public async Task<ServiceResponseModel<GetOrderDto>> TransferOrderToTable(string orderId, TransferOrderDto model, bool trackChanges)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Order does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var table = await _repositoryManager.Table.GetTable(model.TableId, trackChanges);
            if (table.Data.TableStatus == TableStatus.Active)
            {
                return new ServiceResponseModel<GetOrderDto>()
                {
                    Message = "Cannot Transfer Order To An Active Table",
                    Status = ResponseStatus.Failed
                };
            }

            checkForOrder.Data.TableId = String.IsNullOrWhiteSpace(model.TableId) ? checkForOrder.Data.TableId : model.TableId;
            //await _repositoryManager.Order.AddOrder(checkForOrder.Data, trackChanges);


            var updateResult = await _repositoryManager.Order.UpdateOrder(checkForOrder.Data, true);


            return new ServiceResponseModel<GetOrderDto>()
            {
                Data = mapper.Map<GetOrderDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderDto>> SplitOrder(string orderId, SplitOrderDto model, bool trackChanges)
        {
            decimal totalAmount = 0;
            decimal rmvAmt = 0;

            var staff = await _repositoryManager.Staff.GetStaff(model.SplitById, trackChanges);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
               {
                   Message = "Staff Does Not Exist",
                   Status = ResponseStatus.NotFound
               };

            }

            // var claims = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.Data.RoleId, staff.Data.RestaurantId, trackChanges);
            // if (!claims.Data.Any(c => c.Claim.Name.Contains("SPLIT_ORDER")))
            // {
            //     return new ServiceResponseModel<GetOrderDto>()
            //     {
            //         Message = "You are not authorized to split orders",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            // if(staff.Data.RoleName != Roles.Admin && staff.Data.RoleName != Roles.Supervisor && staff.Data.RoleName != Roles.Manager)
            // {
            //     return new ServiceResponseModel<GetOrderDto>()
            //    {
            //        Message = "You are not authorized to split an order",
            //        Status = ResponseStatus.NotFound
            //    };
            // }

           var orderDto = await _repositoryManager.Order.GetOrder(orderId, true);

           if (orderDto.Status == ResponseStatus.NotFound)
           {
               return new ServiceResponseModel<GetOrderDto>()
               {
                   Message = "Order does not exist",
                   Status = ResponseStatus.NotFound
               };
           }
           

        //    if (orderDto.Data.IsSplitOrder == true)
        //    {
        //         return new ServiceResponseModel<GetOrderDto>()
        //         {
        //             Message = "This Order Has Already Been Split",
        //             Status = ResponseStatus.Failed
        //         };      
        //    }
        //    else
        //    {
        //         orderDto.Data.IsSplitOrder = true; 
        //    }
           

            var orderToAdd = new Order()
            {
                RestaurantId = orderDto.Data.RestaurantId,
                GuestCount = orderDto.Data.GuestCount,
                OrderStatus = OrderStatus.Processing,
                OrderType = orderDto.Data.OrderType,
                CreatedById = model.SplitById,
                SalesChannel = orderDto.Data.SalesChannel,
                RevenueCenterId = orderDto.Data.RevenueCenterId,
                DiscountCode = null,
                CodeId = null,
                Adjustments = orderDto.Data.Adjustments,
                Slug = await GenerateSlug(),
                SessionId = orderDto.Data.SessionId,
                SourceId = orderDto.Data.SourceId,
                IsSplitOrder = true,
                
                
            }; 

            if(orderDto.Data.OrderType == OrderType.FineDining.ToString() && model.TableId is null )
            {
               return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "TableId Cannot Be Null For FineDining",
                        Status = ResponseStatus.NotFound
                    };

            }

            if(orderDto.Data.OrderType == OrderType.FineDining.ToString() && model.TableId is not null )
            {
                var table = await _repositoryManager.Table.GetTable(model.TableId, trackChanges);
                if (table.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Table Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if(table.Data.TableStatus == TableStatus.Active)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Cannot Split Order To An Active Table",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TableId = model.TableId;

            }
            else
            {
                orderToAdd.TableId = null;
            } 
            
            if (orderDto.Data.OrderType == OrderType.FineDining.ToString() && model.TableId is not null)
            {
                var tableUpdate = await _repositoryManager.Table.GetTable(model.TableId, trackChanges);
                tableUpdate.Data.TableStatus = TableStatus.Active;

                await _repositoryManager.Table.UpdateTable(tableUpdate.Data, true);

            }
            

            var itemordersToAdd = new List<ItemOrder>();

            foreach (var item in model.ItemOrderIds)
            {

                var orderItem = await _repositoryManager.ItemOrder.GetItemOrder(item, trackChanges);
                if (orderItem.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto> ()
                    {
                        Message = "Order Item Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                if(orderItem.Data.IsSplitItem == true)
                {
                    return new ServiceResponseModel<GetOrderDto> ()
                    {
                        Message = "Failed, Items Can Only Be Split Once",
                        Status = ResponseStatus.Failed
                    };
                }

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = orderItem.Data.Name,
                    ItemId = orderItem.Data.ItemId,
                    ItemClassId = orderItem.Data.ItemClassId,
                    ItemPackageId = orderItem.Data.ItemPackageId,
                    ItemParentId = orderItem.Data.ItemParentId,
                    ItemRecipeId = orderItem.Data.ItemRecipeId,
                    OriginalQuantity = orderItem.Data.OriginalQuantity,
                    ItemPreparationAreaId = orderItem.Data.ItemPreparationAreaId,
                    Amount = orderItem.Data.Amount,
                    Price = orderItem.Data.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = orderToAdd.SalesChannel,
                    Quantity = orderItem.Data.Quantity,
                    IsSplitItem = true
                });

                //var itemsTotal = item.Amount ;

                totalAmount += orderItem.Data.Amount;
                rmvAmt += orderItem.Data.Amount;
                
                var itemToDelete = await _repositoryManager.ItemOrder.RemoveItemOrder(orderItem.Data); 
                if (itemToDelete.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto> ()
                    {
                        Message = "An error occured, please try again",
                        Status = ResponseStatus.Failed
                    };
                }
            }

            orderToAdd.Items = itemordersToAdd; 
            orderToAdd.TotalAmount = totalAmount;

            orderDto.Data.TotalAmount -= rmvAmt;

            var orderToUpdate = await _repositoryManager.Order.UpdateOrder(orderDto.Data, trackChanges);

           

            var transactionToAdd = new OrderTransaction()
                {
                    Description = "Order Payment",
                    RestaurantId = orderDto.Data.RestaurantId,
                    RevenueCenterId = orderDto.Data.RevenueCenterId,
                    //DateCompleted = DateTime.UtcNow,
                    ReferenceNumber = Guid.NewGuid().ToString(),
                    Amount = orderToAdd.TotalAmount,
                    TransactionType = TransactionType.Credit.ToString(),
                    SourceId = orderDto.Data.SourceId,
                    TransactionChannels = orderToAdd.PaymentChannels, 
                };

                var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
                if (createTransaction.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Failed To Create Transaction",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TransactionId = transactionToAdd.Id;
          

            var createResult = await _repositoryManager.Order
            .AddOrder(orderToAdd, trackChanges);


            return new ServiceResponseModel<GetOrderDto>()
                {
                    Data = mapper.Map<GetOrderDto>(orderDto.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };

        }

        public async Task<ServiceResponseModel<GetOrderDto>> MergeOrder(string orderId, MergeOrderDto model, bool trackChanges)
        {
            decimal totalAmount = 0;
            //decimal rmvAmt = 0;

            var staff = await _repositoryManager.Staff.GetStaff(model.MergedById, trackChanges);
            if (staff.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderDto>()
               {
                   Message = "Staff Does Not Exist",
                   Status = ResponseStatus.NotFound
               };

            }

           var orderDto = await _repositoryManager.Order.GetOrder(model.OrderId, true);

           if (orderDto.Status == ResponseStatus.NotFound)
           {
               return new ServiceResponseModel<GetOrderDto>()
               {
                   Message = $"Order{model.OrderId} does not exist",
                   Status = ResponseStatus.NotFound
               };
           }

           var secondOrder = await _repositoryManager.Order.GetOrder(model.SecondOrderId, true);
           if (secondOrder.Status == ResponseStatus.NotFound)
           {
               return new ServiceResponseModel<GetOrderDto>()
               {
                   Message = $"Order{model.SecondOrderId} does not exist",
                   Status = ResponseStatus.NotFound
               };
           }
        

            var orderToAdd = new Order()
            {
                RestaurantId = orderDto.Data.RestaurantId,
                GuestCount = orderDto.Data.GuestCount,
                OrderStatus = OrderStatus.Processing,
                OrderType = orderDto.Data.OrderType,
                CreatedById = model.MergedById,
                SalesChannel = orderDto.Data.SalesChannel,
                RevenueCenterId = orderDto.Data.RevenueCenterId,
                DiscountCode = null,
                CodeId = null,
                Adjustments = orderDto.Data.Adjustments,
                Slug = await GenerateSlug(),
                SessionId = orderDto.Data.SessionId,
                SourceId = orderDto.Data.SourceId,
                ServiceType = orderDto.Data.ServiceType
                
            }; 


            var itemordersToAdd = new List<ItemOrder>();

            foreach (var item in orderDto.Data.Items)
            {

                var orderItem = await _repositoryManager.ItemOrder.GetItemOrder(item.Id, trackChanges);
                if (orderItem.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto> ()
                    {
                        Message = "Order Item Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = orderItem.Data.Name,
                    ItemId = orderItem.Data.ItemId,
                    ItemClassId = orderItem.Data.ItemClassId,
                    ItemPackageId = orderItem.Data.ItemPackageId,
                    ItemParentId = orderItem.Data.ItemParentId,
                    ItemRecipeId = orderItem.Data.ItemRecipeId,
                    OriginalQuantity = orderItem.Data.OriginalQuantity,
                    ItemPreparationAreaId = orderItem.Data.ItemPreparationAreaId,
                    Amount = orderItem.Data.Amount,
                    Price = orderItem.Data.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = orderToAdd.SalesChannel,
                    Quantity = orderItem.Data.Quantity,
                });


                totalAmount += orderItem.Data.Amount;
                //rmvAmt += orderItem.Data.Amount;
                
                //var itemToDelete = await _repositoryManager.ItemOrder.RemoveItemOrder(orderItem.Data); 
                //if (itemToDelete.Status != ResponseStatus.Success)
                //{
                //    return new ServiceResponseModel<GetOrderDto> ()
                //    {
                //        Message = "An error occured, please try again",
                //        Status = ResponseStatus.Failed
                //    };
                //}
            }


            foreach (var item in secondOrder.Data.Items)
            {

                var orderItem = await _repositoryManager.ItemOrder.GetItemOrder(item.Id, trackChanges);
                if (orderItem.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto> ()
                    {
                        Message = "Order Item Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemordersToAdd.Add(new ItemOrder()
                {
                    OrderId = orderToAdd.Id,
                    Name = orderItem.Data.Name,
                    ItemId = orderItem.Data.ItemId,
                    ItemClassId = orderItem.Data.ItemClassId,
                    ItemPackageId = orderItem.Data.ItemPackageId,
                    ItemParentId = orderItem.Data.ItemParentId,
                    ItemRecipeId = orderItem.Data.ItemRecipeId,
                    OriginalQuantity = orderItem.Data.OriginalQuantity,
                    ItemPreparationAreaId = orderItem.Data.ItemPreparationAreaId,
                    Amount = orderItem.Data.Amount,
                    Price = orderItem.Data.Price,
                    ItemStatus = ItemStatus.InProgress,
                    SalesChannel = orderToAdd.SalesChannel,
                    Quantity = orderItem.Data.Quantity,
                });

               
                totalAmount += orderItem.Data.Amount;
                //rmvAmt += orderItem.Data.Amount;
                
                //var itemToDelete = await _repositoryManager.ItemOrder.RemoveItemOrder(orderItem.Data); 
                //if (itemToDelete.Status != ResponseStatus.Success)
                //{
                //    return new ServiceResponseModel<GetOrderDto> ()
                //    {
                //        Message = "An error occured, please try again",
                //        Status = ResponseStatus.Failed
                //    };
                //}
            }



            orderToAdd.Items = itemordersToAdd; 
            orderToAdd.TotalAmount = totalAmount;

            var itemToDelete = await _repositoryManager.ItemOrder.RemoveItemOrders(orderDto.Data.Items);
            var itemToDelete1 = await _repositoryManager.ItemOrder.RemoveItemOrders(secondOrder.Data.Items);

            if (orderDto.Data.OrderType == OrderType.FineDining.ToString() && model.TableId is not null)
            {
                var table = await _repositoryManager.Table.GetTable(model.TableId, trackChanges);
                if (table.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Table Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TableId = model.TableId;

            }
            else
            {
                orderToAdd.TableId = null;
            }

            if (orderDto.Data.OrderType == OrderType.FineDining.ToString() && model.TableId is not null)
            {

                var deActivate = await _repositoryManager.Table.GetTable(orderDto.Data.TableId, trackChanges);
                deActivate.Data.TableStatus = TableStatus.InActive;

                await _repositoryManager.Table.UpdateTable(deActivate.Data, true);

                var deActivate1 = await _repositoryManager.Table.GetTable(secondOrder.Data.TableId, trackChanges);
                deActivate1.Data.TableStatus = TableStatus.InActive;

                await _repositoryManager.Table.UpdateTable(deActivate1.Data, true);

                var tableUpdate = await _repositoryManager.Table.GetTable(model.TableId, trackChanges);
                tableUpdate.Data.TableStatus = TableStatus.Active;

                await _repositoryManager.Table.UpdateTable(tableUpdate.Data, true);



            }


            //orderDto.Data.TotalAmount -= rmvAmt;

            var toDelete = await _repositoryManager.Order.RemoveOrder(orderDto.Data);
            var toRemove = await _repositoryManager.Order.RemoveOrder(secondOrder.Data);

           

            var transactionToAdd = new OrderTransaction()
                {
                    Description = "Order Payment",
                    RestaurantId = orderDto.Data.RestaurantId,
                    RevenueCenterId = orderDto.Data.RevenueCenterId,
                    //DateCompleted = DateTime.UtcNow,
                    ReferenceNumber = Guid.NewGuid().ToString(),
                    Amount = orderToAdd.TotalAmount,
                    TransactionType = TransactionType.Credit.ToString(),
                    SourceId = orderDto.Data.SourceId,
                    TransactionChannels = orderToAdd.PaymentChannels, 
                };

                var createTransaction = await _repositoryManager.OrderTransaction.AddOrderTransaction(transactionToAdd, trackChanges);
                if (createTransaction.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<GetOrderDto>()
                    {
                        Message = "Failed To Create Transaction",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderToAdd.TransactionId = transactionToAdd.Id;
          

            var createResult = await _repositoryManager.Order
            .AddOrder(orderToAdd, trackChanges);


            return new ServiceResponseModel<GetOrderDto>()
                {
                    Data = mapper.Map<GetOrderDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };

        }

        public async Task<ServiceResponseModel<bool>> RemoveOrder(string orderId)
        {
            var checkForOrder = await _repositoryManager.Order.GetOrder(orderId, true);

            if (checkForOrder.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }

            // var restaurantSetting = checkForOrder.Data.Restaurant.RestaurantSetting;
            // var movementLog = new List<StockMovementLog>();

            // if(checkForOrder.Data.Restaurant.RestaurantSetting.StockControl == true)
            // {
            //     foreach(var itemSale in checkForOrder.Data.Items)
            //     {
            //         if (itemSale.ItemId is not null)
            //         {
            //             var stock = await _stockMovementLog.RefundOrder(checkForOrder.Data.RevenueCenterId, itemSale, restaurantSetting, itemSale.Quantity, true);
            //             if (stock.Status != ResponseStatus.Success)
            //             {
            //                 return new ServiceResponseModel<bool>()
            //                     {
            //                         Message = stock.Message,
            //                         Status = ResponseStatus.Failed
            //                     };   
            //             }
            //             else if(stock.Status == ResponseStatus.Success)
            //             {
            //                 movementLog.AddRange(stock.Data);

            //             }
            //             else
            //             {
            //                 return new ServiceResponseModel<bool>()
            //                 {
            //                     Message = "Stock Item Not Available",
            //                     Status = ResponseStatus.Failed
            //                 };   
            //             }

            //         }
                    
            //     }

            //     await _repositoryManager.StockMovementLog.AddMovementLogs(movementLog, true);
            // }

            var items = await _repositoryManager.ItemOrder.RemoveItemOrders(checkForOrder.Data.Items);
            //var transact = await _repositoryManager.OrderTransaction.RemoveOrderTransaction(checkForOrder.Data.Transaction);
            var paychan = await _repositoryManager.OrderPaymentChannel.RemoveOrderPaymentChannels(checkForOrder.Data.PaymentChannels);
            //var custchan = await _repositoryManager.CustomOrderChannel.RemoveCustomChannels(checkForOrder.Data.CustomChannels);
            

            if (checkForOrder.Data.TableId != null)
            {

                var table = await _repositoryManager.Table.GetTable(checkForOrder.Data.TableId, true);
                table.Data.TableStatus = TableStatus.InActive;
                
                var updateTable = await _repositoryManager.Table.UpdateTable(table.Data, true);

            }

            var stockmv = await _repositoryManager.StockMovementLog.ListAllStockMovementLog(true)
            .Where(c => c.OrderId == orderId)
            .ToListAsync();
            var del = new List<StockMovementLog>();

            foreach(var stock in stockmv)
            {
               del.Add(stock);
            }

            var delete = await _repositoryManager.StockMovementLog.DeleteStock(del);

            var logs = await _repositoryManager.OrderLog.ListAllOrderLog(true)
            .Where(c => c.OrderId == orderId)
            .ToListAsync();
            var dlog = new List<OrderLog>();

            foreach(var log in logs)
            {
               dlog.Add(log);
            }
            var deletelog = await _repositoryManager.OrderLog.DeleteLogs(dlog);

            var deleteResult = await _repositoryManager.Order.RemoveOrder(checkForOrder.Data);

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        // public async Task<ServiceResponseModel<bool>> RemoveMultiOrder(string restaurantId)
        // {
        //     var orders = await  _repositoryManager.Order.GetAllByRestaurant(restaurantId, true);

        //     var toRemove = new List<Order> ();

        //     foreach (var order in orders.Data)
        //     {
        //         var checkForOrder = await _repositoryManager.Order.GetOrder(order.Id, true);

        //         if (checkForOrder.Status == ResponseStatus.Success)
        //         {

        //             var items = await _repositoryManager.ItemOrder.RemoveItemOrders(checkForOrder.Data.Items);
        //             //var transact = await _repositoryManager.OrderTransaction.RemoveOrderTransaction(checkForOrder.Data.Transaction);
        //             var paychan = await _repositoryManager.OrderPaymentChannel.RemoveOrderPaymentChannels(checkForOrder.Data.PaymentChannels);
        //             //var custchan = await _repositoryManager.CustomOrderChannel.RemoveCustomChannels(checkForOrder.Data.CustomChannels);

        //             toRemove.Add(checkForOrder.Data);

        //             var delete = await _repositoryManager.Order.RemoveOrder(checkForOrder.Data);

        //         }
      

        //     }

        //     var deleteResult = await _repositoryManager.Order.RemoveOrders(toRemove);

        //     return new ServiceResponseModel<bool>()
        //     {
        //         Data = deleteResult.Data,
        //         Message = deleteResult.Message,
        //         Status = deleteResult.Status
        //     };
        // }

        public async Task<ServiceResponseModel<bool>> RemoveMultiOrder(string revenueCenterId, string staffId)
        {
            var rev = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, true);
            var staff = await _repositoryManager.Staff.GetStaff(staffId, true);
            //var orders = await  _repositoryManager.Order.GetAllByRestaurant(restaurantId, true);
            var orders = await _repositoryManager.Order.GetAllUnpaidOrdersByStaff(revenueCenterId, staffId, true);

            var toRemove = new List<Order> ();

            foreach (var order in orders.Data)
            {
                var checkForOrder = await _repositoryManager.Order.GetOrder(order.Id, true);

                if (checkForOrder.Status == ResponseStatus.Success)
                {

                    var items = await _repositoryManager.ItemOrder.RemoveItemOrders(checkForOrder.Data.Items);
                    //var transact = await _repositoryManager.OrderTransaction.RemoveOrderTransaction(checkForOrder.Data.Transaction);
                    var paychan = await _repositoryManager.OrderPaymentChannel.RemoveOrderPaymentChannels(checkForOrder.Data.PaymentChannels);
                    //var custchan = await _repositoryManager.CustomOrderChannel.RemoveCustomChannels(checkForOrder.Data.CustomChannels);

                    toRemove.Add(checkForOrder.Data);

                    var delete = await _repositoryManager.Order.RemoveOrder(checkForOrder.Data);

                }

                var stockmv = await _repositoryManager.StockMovementLog.ListAllStockMovementLog(true)
                .Where(c => c.OrderId == order.Id)
                .ToListAsync();
                var del = new List<StockMovementLog>();

                foreach(var stock in stockmv)
                {
                del.Add(stock);
                }

                var rmv = await _repositoryManager.StockMovementLog.DeleteStock(del);
      

            }

            var deleteResult = await _repositoryManager.Order.RemoveOrders(toRemove);

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        public async Task<bool> CompleteTrans(string transId, string reference, bool trackChanges)
        {
            var trans = await _repositoryManager.OrderTransaction.GetOrderTransaction(transId, true);

            if (trans.Status == ResponseStatus.NotFound)
            {
                return false;
            }

            trans.Data.ReferenceNumber =reference;
            trans.Data.DateCompleted = DateTime.UtcNow;
            trans.Data.IsCompleted = true;

            var updateResult = await _repositoryManager.OrderTransaction.UpdateOrderTransaction(trans.Data, true);

            if (updateResult.Status != ResponseStatus.Success)
            {
                return false;
            }

            return true;
            
        }

        public async Task<ServiceResponseModel<GetOrderDto>> Reconcile(DateTime dateTime)
        {
            var orders = await _repositoryManager.Order.ByRestaurant("9d62ef2b-aa90-4c6f-8398-d3b6f8138115", true)
            .Where(c => c.DateCreated == dateTime)
            .ToListAsync();

            var upd = new List<ItemOrder>();

            
            foreach (var order in orders)
            {
                foreach (var item in order.Items)
                {
                    item.DateCreated = dateTime;

                    upd.Add(item);
                    //var upd = await _repositoryManager.ItemOrder.UpdateItemOrder(item, true);
                }
                
            }

           

           var updateResult = await _repositoryManager.ItemOrder.UpdateItemOrders(upd, true);


           return new ServiceResponseModel<GetOrderDto>()
           {
               Data = mapper.Map<GetOrderDto>(updateResult.Data),
               Message = updateResult.Message,
               Status = updateResult.Status
           };
        }
    }
}
