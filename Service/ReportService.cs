using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Entities.ViewModel;
using jsreport.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Memory;
using Service.Contracts;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ReportService : IReportService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IRazorViewService _razorView;
        private readonly IMemoryCache _cache;
        private readonly IMapper mapper;

        public ReportService(IRepositoryManager repositoryManager, IRazorViewService razorView, IMemoryCache cache, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _razorView = razorView;
            _cache = cache;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<ReportResult<List<IndividualSalesReportDto>, ItemReportFilterDto>>> GenerateSalesByIndividualReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<List<IndividualSalesReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<List<IndividualSalesReportDto>, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var _reports = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c=> c.IsPaid == true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo);


            if (_reports is null)
            {
                return new ServiceResponseModel<ReportResult<List<IndividualSalesReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            var staffGrouped = _reports.GroupBy(c => c.CreatedById);

            var resultSet = _reports.Select(c => new IndividualSalesReportDto()
            {
                TotalAmount = c.TotalAmount,
                restaurantId = c.RestaurantId,
                revenueCenterId = c.RevenueCenterId,
                revenueCenter = c.RevenueCenter.Name,
                GuestCount = c.GuestCount,
                EmployeeName = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                CreatedById = c.CreatedById,
                TableId = c.TableId != null ? c.TableId: null,
                Table = c.TableId != null ? c.Table.TableNumber.ToString(): null,
                SalesChannel = c.SalesChannel,
                DateCreated = c.DateCreated,
                Checks = _reports.Count(),
                Voids = _reports.Where(c => c.IsVoid == true).Count(),
                Discounts = _reports.Where(c => c.IsDiscounted == true).Count(),

            });


            return new ServiceResponseModel<ReportResult<List<IndividualSalesReportDto>, ItemReportFilterDto>>()
            {
                Data = new ReportResult<List<IndividualSalesReportDto>, ItemReportFilterDto>()
                {
                    Result = resultSet.OrderByDescending(c => c.CreatedById).ToList(),
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }



        public async Task<ServiceResponseModel<ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>>> AllChecksReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, DateTime timeTo, DateTime timeFrom, bool trackChanges)
        {

            // var existingOrder = await _repositoryManager.Order.GetOrder(orderId, trackChanges);
            // if (existingOrder.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>>()
            //     {
            //         Message = "Order Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var existingTable = await _repositoryManager.Table.GetTable(tableId, trackChanges);
            // if (existingTable.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>>()
            //     {
            //         Message = "Table Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var _reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenter.Id))
            .Where(c => c.DateCreated.Date >= dateFrom.Date && c.DateCreated.Date <= dateTo.Date)
            .Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.IsPaid == true);
            // .Where(c => c.HasBeenRefunded == false)
            // .Where(c => c.HasRefunds == false)
            // .Where(c => c.IsRefundOrder == false);
            //.Where(c => c.Id == orderId);

            if (_reports is null)
            {
                return new ServiceResponseModel<ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            var staffGrouped = _reports.GroupBy(c => c.DateCreated);

            var resultSet = _reports.Select(c => new AllChecksReportDto()
            {
                HasBeenRefunded = c.HasBeenRefunded,
                HasRefunds = c.HasRefunds,
                OrderType = c.OrderType,
                CheckNumber = c.Slug,
                DateCreated = c.DateCreated,
                TimeCreated = c.DateCreated,
                StaffName = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                Employee = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                CreatedById = c.CreatedById,
                ItemCount = c.Items.Count(),   //_reports.Select(c => c.Items).Count(),
                Voids = c.IsVoid, //_reports.Where(c => c.IsVoid == true).Count(),
                Discounts = c.DiscountAmount,
                ServiceCharge = c.Charges.Sum(c => c.Amount),
                CheckTotal = c.TotalAmount,
                OrdersTotal = _reports.Sum(c => c.TotalAmount),
                FoodItems = c.Items.Select(c => new GetReportItemOrderDto()
                {
                    Id = c.Id,
                    ItemId = c.ItemId,
                    ItemPackageId = c.ItemPackageId,
                    ItemParentId = c.ItemParentId,
                    ItemRecipeId = c.ItemRecipeId,
                    ItemPreparationAreaId = c.ItemPreparationAreaId,
                    ItemStatus = c.ItemStatus.ToString(),
                    OrderId = c.OrderId,
                    Quantity = c.Quantity,
                    Amount = c.Amount,
                    Name = c.Name
                }).ToList(),
            });


            return new ServiceResponseModel<ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>>()
            {
                Data = new ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>()
                {
                    Result = resultSet.OrderByDescending(c => c.DateCreated).ToList(),
                    ParamFilter = new AllChecksFilterDto()
                    {
                        //TableId = tableId != null ? existingTable.Data.Name : "All", 
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        //OrderId = orderId != null ? existingOrder.Data.Id : "All", 
                        DateFrom = dateFrom,
                        DateTo = dateTo,
                        TimeFrom = timeFrom,
                        TimeTo = timeTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }


        public async Task<ServiceResponseModel<ReportResult<List<VoidReasonReportDto>, ItemReportFilterDto>>> VoidReasonReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<List<VoidReasonReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<List<VoidReasonReportDto>, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var _reports = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                //.Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
                .Where(c => c.IsVoid == true);


            if (_reports is null)
            {
                return new ServiceResponseModel<ReportResult<List<VoidReasonReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            var staffGrouped = _reports.GroupBy(c => c.DateCreated);

            var resultSet = _reports.Select(c => new VoidReasonReportDto()
            {
                Check = c.Id,
                Open = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                CreatedById = c.CreatedById,
                Table = c.TableId != null ? c.Table.TableNumber.ToString() : null, //c.Table.TableNumber != null ? c.Table.TableNumber.ToString() : null,
                Quantity = c.Items.Select(c => c.Quantity).Count(),
                Amount = c.TotalAmount,
                //Code = ,
                Reason = c.VoidReason,
                Authorizer = c.VoidedById,
                AuthorizerName = c.VoidedBy.FirstName + " " + c.VoidedBy.LastName,
                VoidDate = c.LastModifiedDate,
                Items = c.Items.Select(c => new GetReportItemOrderDto()
                {
                    Id = c.Id,
                    ItemId = c.ItemId,
                    ItemPackageId = c.ItemPackageId,
                    ItemParentId = c.ItemParentId,
                    ItemRecipeId = c.ItemRecipeId,
                    ItemPreparationAreaId = c.ItemPreparationAreaId,
                    ItemStatus = c.ItemStatus.ToString(),
                    OrderId = c.OrderId,
                    Quantity = c.Quantity,
                    Amount = c.Amount,
                    Name = c.Name
                }).ToList(),


            });
            return new ServiceResponseModel<ReportResult<List<VoidReasonReportDto>, ItemReportFilterDto>>()
            {
                Data = new ReportResult<List<VoidReasonReportDto>, ItemReportFilterDto>()
                {
                    Result = resultSet.OrderByDescending(c => c.VoidDate).ToList(),
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }


        public async Task<ServiceResponseModel<ReportResult<List<DeleteReasonReportDto>, ItemReportFilterDto>>> DeletedItemsReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<List<DeleteReasonReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<List<DeleteReasonReportDto>, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var _reports = _repositoryManager.ItemOrder.DeletedItems(trackChanges)
                .Include(c => c.Order.CreatedBy)
                .Include(c => c.DeletedBy)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
                .Where(c => c.Order.RestaurantId == restaurantId)
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
                .Where(c => c.ItemStatus == ItemStatus.Removed);

            if (_reports is null)
            {
                return new ServiceResponseModel<ReportResult<List<DeleteReasonReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            var staffGrouped = _reports.GroupBy(c => c.DateCreated);

            var resultSet = _reports.Select(c => new DeleteReasonReportDto()
            {
                Check = c.OrderId,
                Open = c.Order.CreatedBy.FirstName + " " + c.Order.CreatedBy.LastName,
                CreatedById = c.Order.CreatedById,
                Table = c.Order.TableId != null ? c.Order.Table.TableNumber.ToString() : null, //c.Order.Table.TableNumber, 
                Quantity = c.Quantity,
                Amount = c.Amount,
                Reason = c.RejectReason,
                Authorizer = c.DeletedById,
                AuthorizerName = c.DeletedBy.FirstName + " " + c.DeletedBy.LastName,
                DateCreated = c.DateCreated,
                DeleteDate = c.LastModifiedDate,
                ItemDetails =  new GetReportItemOrderDto()
                {
                    Id = c.Id,
                    ItemId = c.ItemId,
                    ItemPackageId = c.ItemPackageId,
                    ItemParentId = c.ItemParentId,
                    ItemRecipeId = c.ItemRecipeId,
                    ItemPreparationAreaId = c.ItemPreparationAreaId,
                    ItemStatus = c.ItemStatus.ToString(),
                    OrderId = c.OrderId,
                    Quantity = c.Quantity,
                    Amount = c.Amount,
                    Name = c.Name
                }
            });

            return new ServiceResponseModel<ReportResult<List<DeleteReasonReportDto>, ItemReportFilterDto>>()
            {
                Data = new ReportResult<List<DeleteReasonReportDto>, ItemReportFilterDto>()
                {
                    Result = resultSet.OrderByDescending(c => c.CreatedById).ToList(),
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<ReportResult<List<ComplimentaryReportDto>, ItemReportFilterDto>>> ComplimentaryReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<List<ComplimentaryReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<List<ComplimentaryReportDto>, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var _reports = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.IsDiscounted == true)
                .Where(c => c.Code.DiscountType == DiscountType.CustomerComplimentary.ToString())
                .Where(c => c.DateCreated.Date >= dateFrom.Date && c.DateCreated.Date <= dateTo.Date);

            if (_reports is null)
            {
                return new ServiceResponseModel<ReportResult<List<ComplimentaryReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            var staffGrouped = _reports.GroupBy(c => c.DateCreated);

            var resultSet = _reports.Select(c => new ComplimentaryReportDto()
            {
                Date = c.DateCreated,
                StaffName = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                //FoodItem = c.CreatedById,
                Table = c.Table.TableNumber,
                OrderNo = c.Id,
                Quantity = c.Items.Sum(c => c.Quantity),
                Amount = c.Items.Sum(c => c.Amount),
                NumberOfGuests = c.GuestCount,
                FoodItems = c.Items.Select(c => new GetReportItemOrderDto()
                {
                    Id = c.Id,
                    ItemId = c.ItemId,
                    ItemPackageId = c.ItemPackageId,
                    ItemParentId = c.ItemParentId,
                    ItemRecipeId = c.ItemRecipeId,
                    ItemPreparationAreaId = c.ItemPreparationAreaId,
                    ItemStatus = c.ItemStatus.ToString(),
                    OrderId = c.OrderId,
                    Quantity = c.Quantity,
                    Amount = c.Amount,
                    Name = c.Name
                }).ToList(),


            });

            return new ServiceResponseModel<ReportResult<List<ComplimentaryReportDto>, ItemReportFilterDto>>()
            {
                Data = new ReportResult<List<ComplimentaryReportDto>, ItemReportFilterDto>()
                {
                    Result = resultSet.OrderByDescending(c => c.Date).ToList(),
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };

        }

        public async Task<ServiceResponseModel<ReportResult<List<StaffComplimentaryReportDto>, ItemReportFilterDto>>> StaffComplimentaryReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<List<StaffComplimentaryReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<List<StaffComplimentaryReportDto>, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var _reports = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
            .Where(c => c.DateCreated.Date >= dateFrom.Date && c.DateCreated.Date <= dateTo.Date)
                .Where(c => c.IsDiscounted == true)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.Code.DiscountType == DiscountType.StaffComplimentary.ToString());



            if (_reports is null)
            {
                return new ServiceResponseModel<ReportResult<List<StaffComplimentaryReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            var staffGrouped = _reports.GroupBy(c => c.DateCreated);

            var resultSet = _reports.Select(c => new StaffComplimentaryReportDto()
            {
                Date = c.DateCreated,
                StaffName = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                Authorizer = c.CreatedById,
                Quantity = c.Items.Sum(c => c.Quantity),
                Amount = c.Items.Sum(c => c.Amount),
                FoodItems = c.Items.Select(c => new GetReportItemOrderDto()
                {
                    Id = c.Id,
                    ItemId = c.ItemId,
                    ItemPackageId = c.ItemPackageId,
                    ItemParentId = c.ItemParentId,
                    ItemRecipeId = c.ItemRecipeId,
                    ItemPreparationAreaId = c.ItemPreparationAreaId,
                    ItemStatus = c.ItemStatus.ToString(),
                    OrderId = c.OrderId,
                    Quantity = c.Quantity,
                    Amount = c.Amount,
                    Name = c.Name
                }).ToList(),


            });

            return new ServiceResponseModel<ReportResult<List<StaffComplimentaryReportDto>, ItemReportFilterDto>>()
            {
                Data = new ReportResult<List<StaffComplimentaryReportDto>, ItemReportFilterDto>()
                {
                    Result = resultSet.OrderByDescending(c => c.StaffName).ToList(),
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }

        // public async Task<ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>> ItemxChansalesReport(string restaurantId, string revenueCenterId, string staffId, DateTime dateTo, bool trackChanges)
        // {
        //     var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
        //     if (existingRestaurant.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>()
        //         {
        //             Message = "Restaurant Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     var revenueCenter = new RevenueCenter();
        //     if (!string.IsNullOrEmpty(revenueCenterId))
        //     {
        //         var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
        //         if (existingRevenueCenter.Status == ResponseStatus.NotFound)
        //         {
        //             return new ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>()
        //             {
        //                 Message = "RevenueCenter Does Not Exist",
        //                 Status = ResponseStatus.NotFound
        //             };
        //         }

        //         revenueCenter = existingRevenueCenter.Data;
        //     }

        //     var existingSession =  _repositoryManager.Session.ListAllSession(trackChanges)
        //     .Where(c => c.DateTimeClosed == null 
        //     && c.Status == SessionStatus.Open.ToString())
        //     .OrderByDescending(c => c.DateCreated)
        //     .FirstOrDefault(c => c.UserId == staffId);



        //     var items = _repositoryManager.ItemOrder.GetItems(true);
        //     var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
        //     .Where(c => c.DateCreated >= existingSession.DateCreated && c.DateCreated <= dateTo)
        //     .Where(c => c.Item != null)
        //        .Where(c => c.IsRefunded == false
        //        && c.Order.RestaurantId == restaurantId
        //        && c.Order.HasBeenRefunded == false)
        //        .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
        //        .Where(c => c.IsActive == true)
        //        .Where(c => c.Amount > 0)
        //        .ToList();

        //     var orders = _repositoryManager.CustomOrderChannel.ListAllChannels(trackChanges)
        //     .Where(c => c.Order.IsPaid == true
        //     && c.Order.RestaurantId == restaurantId)
        //     .Where(c => c.Order.HasRefunds == false)
        //     .Where(c => c.Order.HasBeenRefunded == false)
        //     .Where(c => c.Order.IsRefundOrder == false)
        //     .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
        //     .Where(c => c.Order.DateCreated >= existingSession.DateCreated && c.Order.DateCreated <= dateTo)
        //     .ToList();
            

        //     decimal discAmt = 0;

        //     foreach (var item in _itemClassGroup)
        //     {
        //         if(item.Order.Code != null)
        //         {
        //             if (item.Order.Code.DiscountType == DiscountType.StaffDiscount.ToString())
        //             {
        //                 discAmt += item.Order.DiscountAmount;

        //             }
        //         }
                
        //     }


        //     var channelGroup = orders.GroupBy(c => new 
        //     {
        //         Channel = c.CustomChannel,

        //     });

        //     var itemClassGroup = _itemClassGroup.GroupBy(c => new
        //     {
        //         Item = c.Item,
        //     });

        //     var staffs = orders.GroupBy(c => new 
        //     {
        //         Staff = c.Order.CreatedBy,
        //     });

        //     var group = _itemClassGroup.GroupBy(c => new
        //     {
        //         ItemClass = c.Item.ItemClass.Name,
        //     });


        //     var itemClassReportList = new List<ItemXRevReportDto>();
        //     var chanReportList = new List<SalesXRevReportDto>();
        //     //var chanSaleReportList = new List<ChanXRevReportDto>();


        //     foreach (var itemClass in itemClassGroup)
        //         {
        //             var itemClassReportDto = new ItemXRevReportDto();
        //             itemClassReportDto.Item = itemClass.Key.Item.Name;
                
        //             var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesByItemReportDto()
        //             {
        //                 Item = d.Key.Name,
        //                 ItemClass = d.Key.ItemClass.Name,
        //                 QuantitySold = d.Sum(c => c.Quantity),
        //                 GrossSales = (double)d.Sum(c => c.Amount),
        //                 SellingPrice = d.Key.SellingPrice,
        //                 //individual item costprice
        //                 CostPrice = (double)d.Key.CostPrice,
        //                 NetSales = (double)d.Key.CostPrice,
        //                 // AveragePrice = d.Sum(e => e.Amount) / itemClassGroup.Count(),
        //                 CostOfGoods = d.Sum(c => c.Quantity),
        //                 //DateCreated = d.Key.DateCreated

        //             }).ToList(); 
                    
        //             itemClassReportDto.Items = classGroup;
        //             itemClassReportDto.ItemsTotal = new SalesByItemReportDto()
        //             {
        //                 GrossSales = classGroup.Sum(c => c.GrossSales),
        //                 QuantitySold = classGroup.Sum(c => c.QuantitySold),
        //                 NetSales = classGroup.Sum(c => c.GrossSales),
        //                 CostOfGoods = classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice),
        //                 GrossProfit = classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice)),
        //                 Margin = (classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice))) / classGroup.Sum(c => c.GrossSales) * 100,
        //             };


        //             itemClassReportList.Add(itemClassReportDto);
        //         }

        //     // foreach (var channel in channelGroup)
        //     // {
        //     //     var reportDto = new SalesXRevReportDto();
        //     //     reportDto.Channel = channel.Key.Channel.Name;

        //     //     var chanGroup = channel.GroupBy(c => c.CustomChannel).Select(d => new SalesByChanReportDto()
        //     //     {
        //     //         Channel = d.Key.Name,
        //     //         Amount = d.Sum(c => c.Amount),
        //     //         VAT = (double)d.Sum(c => c.Amount) / 7.5,

        //     //     }).ToList();

        //     //     //reportDto.Sales = chanGroup;

        //     //     reportDto.SalesTotal = new SalesByChanReportDto()
        //     //     {
        //     //         Amount = chanGroup.Sum(c => c.Amount),
        //     //         VAT = chanGroup.Sum(c => c.VAT),
        //     //         StaffDiscount = (double)discAmt,

        //     //     };

        //     //     chanReportList.Add(reportDto);

        //     // }

        //     // foreach (var channel in staffs)
        //     // {
        //     //     var reportDto = new ChanXRevReportDto();
        //     //     //reportDto.Channel = channel.Key.Channel.Name;
        //     //     reportDto.Staff = channel.Key.Staff.FirstName + " " + channel.Key.Staff.LastName;

        //     //     var staffGroup = channel.GroupBy(c => c.Order.CreatedBy).Select(d => new SalesByStaffReportDto()
        //     //     {
        //     //         Staff = d.Key.FirstName + " " + d.Key.LastName,
        //     //         Amount = d.Sum(c => c.Amount),

        //     //     }).ToList();

        //     //     //reportDto.CashierInfo = staffGroup;

        //     //     reportDto.CashierTotal = new SalesByStaffReportDto()
        //     //     {
        //     //         Amount = staffGroup.Sum(c => c.Amount),

        //     //     };

        //     //     chanSaleReportList.Add(reportDto);

        //     // }


        //     var toReturnItemReportDto =  new ToReturnItemxRevReportDto()
        //         {
        
        //             //ItemReport = itemClassReportList,
        //             //ChannelReport = chanReportList,
        //             //CashierReport = chanSaleReportList,
        //             // ItemsTotal = new SalesByItemReportDto()
        //             // {
        //             //     Item = itemClassGroup.ToString(),
        //             //     ItemClass = group.ToString(),
        //             //     QuantitySold = itemClassReportList.Sum(c => c.ItemsTotal.QuantitySold),
        //             //     GrossSales = itemClassReportList.Sum(c => c.ItemsTotal.GrossSales),
        //             //     NetSales = itemClassReportList.Sum(c => c.ItemsTotal.GrossSales),
        //             //     CostOfGoods = itemClassReportList.Sum(c => c.ItemsTotal.CostOfGoods),  
        //             //     GrossProfit = itemClassReportList.Sum(c => c.ItemsTotal.GrossProfit),
        //             // },

        //             // SalesTotal = new SalesByChanReportDto()
        //             // {
        //             //     Amount = chanReportList.Sum(c => c.SalesTotal.Amount),
        //             //     StaffDiscount = chanReportList.Sum(c => c.SalesTotal.VAT),
        //             // },

        //             // CashierTotal = new SalesByStaffReportDto()
        //             // {
        //             //     Amount = chanSaleReportList.Sum(c => c.CashierTotal.Amount),
        //             //     Staff = staffs.ToString()
        //             // },

        //     };
                
        //         return new ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>()
        //         {
        //             Data = new ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>()
        //             {
        //                 Result = toReturnItemReportDto,
        //                 ParamFilter = new ItemReportFilterDto()
        //                 {
        //                     RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
        //                     RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
        //                     DateFrom = existingSession.DateCreated,
        //                     DateTo = dateTo,
        //                     TimeFrom = existingSession.DateCreated,
        //                     TimeTo = dateTo
        //                 }
        //             },
        //             Status = ResponseStatus.Success
        //         };


            
        // }

        public async Task<ServiceResponseModel<ReportResult<ToReturnRevCenterReportDto, ItemChannelFilterDto>>> RevCenterRevReport(string restaurantId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnRevCenterReportDto, ItemChannelFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            
           var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                .Where(c => c.IsDiscounted == true)
                .Where(c => c.IsPaid == true)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
                .ToList();
            

            var channelGroup = orders.GroupBy(c => new 
            {
                RevCenter = c.RevenueCenter.Name,

            });

            var salesReportList = new List<RevCenterRevReportDto>();

            foreach (var channel in channelGroup)
            {
                var reportDto = new RevCenterRevReportDto();
        
                reportDto.RevCenter = channel.Key.RevCenter;

                var staffGroup = channel.GroupBy(c => c.RevenueCenter.Name).Select(d => new RevCenterRevDto()
                {
                    RevCenter = d.Key,
                    Amount = d.Sum(c => c.TotalAmount),

                }).ToList();

                reportDto.RevSales = staffGroup;

                reportDto.RevSalesTotal = new RevCenterRevDto()
                {
                    Amount = staffGroup.Sum(c => c.Amount),

                };

                salesReportList.Add(reportDto);

            }


            var toReturnItemReportDto =  new ToReturnRevCenterReportDto()
                {
        
                    Report = salesReportList,
                    Total = new RevCenterRevDto()
                    {
                        Amount = salesReportList.Sum(c => c.RevSalesTotal.Amount),
                        //StaffDiscount = SalesReportList.Sum(c => c.CashierTotal.VAT),
                    },


            };
                
                return new ServiceResponseModel<ReportResult<ToReturnRevCenterReportDto, ItemChannelFilterDto>>()
                {
                    Data = new ReportResult<ToReturnRevCenterReportDto, ItemChannelFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemChannelFilterDto()
                        {
                            RevenueCenterId =  "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                        
                        }
                    },
                    Status = ResponseStatus.Success
                };


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnPayChannelReportDto, ItemReportFilterDto>>> PayChanSalesReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnPayChannelReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnPayChannelReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }



            var payments = _repositoryManager.OrderPaymentChannel.ListAllChannels(trackChanges)
            .Where(c => c.Order.IsPaid == true
            && c.Order.RestaurantId == restaurantId)
            .Where(c => c.Order.HasRefunds == false)
            .Where(c => c.Order.HasBeenRefunded == false)
            .Where(c => c.Order.IsRefundOrder == false)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
            .Where(c => c.Order.DateCreated >= dateFrom && c.Order.DateCreated <= dateTo)
            .ToList();

            var payGroup = payments.GroupBy(c => new 
            {
                Channel = c.Channel,

            });

            var payReportList = new List<PayXRevReportDto>();
           
            foreach (var channel in payGroup)
            {
                var reportDto = new PayXRevReportDto();
                reportDto.PayChanName = channel.Key.Channel;

                var chanGroup = channel.GroupBy(c => c.Channel).Select(d => new SalesByPayReportDto()
                {
                    Channel = d.Key,
                    Amount = d.Sum(c => c.AmountPaid),

                }).ToList();

                reportDto.PayChanSales = chanGroup;

                reportDto.PayChanSalesTotal = new SalesByPayReportDto()
                {
                    Amount = chanGroup.Sum(c => c.Amount),

                };

                payReportList.Add(reportDto);

            }


            var toReturnItemReportDto =  new ToReturnPayChannelReportDto()
            {
                Report = payReportList,
                Total = new SalesByPayReportDto ()
                {
                    Amount = payReportList.Sum(c => c.PayChanSalesTotal.Amount)
                }

            };
                
                return new ServiceResponseModel<ReportResult<ToReturnPayChannelReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnPayChannelReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = dateFrom,
                            TimeTo = dateTo
                        }
                    },
                    Status = ResponseStatus.Success
                };


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemxChannelReportDto, ItemReportFilterDto>>> ItemxChansalesReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemxChannelReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemxChannelReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }



            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .ToList();

            var payments = _repositoryManager.OrderPaymentChannel.ListAllChannels(trackChanges)
            .Where(c => c.Order.IsPaid == true
            && c.Order.RestaurantId == restaurantId)
            .Where(c => c.Order.HasRefunds == false)
            .Where(c => c.Order.HasBeenRefunded == false)
            .Where(c => c.Order.IsRefundOrder == false)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .ToList();

            var orders = _repositoryManager.CustomOrderChannel.ListAllChannels(trackChanges)
            .Where(c => c.Order.IsPaid == true
            && c.Order.RestaurantId == restaurantId)
            .Where(c => c.Order.HasRefunds == false)
            .Where(c => c.Order.HasBeenRefunded == false)
            .Where(c => c.Order.IsRefundOrder == false)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .ToList();

            


            decimal discAmt = 0;

            foreach (var item in _itemClassGroup)
            {
                if(item.Order.Code != null)
                {
                   
                    discAmt += item.Order.DiscountAmount;

                }
                
            }


            var channelGroup = orders.GroupBy(c => new 
            {
                Channel = c.Name,

            });

            var payGroup = payments.GroupBy(c => new 
            {
                Channel = c.Channel,

            });

            var chanReportList = new List<SalesXRevReportDto>();
           
            foreach (var channel in channelGroup)
            {
                var reportDto = new SalesXRevReportDto();
                reportDto.Channel = channel.Key.Channel;

                var chanGroup = channel.GroupBy(c => c.Name).Select(d => new SalesByChanReportDto()
                {
                    Channel = d.Key,
                    Amount = d.Sum(c => c.Amount),
                    VAT = d.Sum(c => c.Order.TotalAmount) / (decimal)0.075,

                }).ToList();

                reportDto.Sales = chanGroup;

                reportDto.SalesTotal = new SalesByChanReportDto()
                {
                    Amount = chanGroup.Sum(c => c.Amount),
                    VAT = chanGroup.Sum(c => c.VAT),
                    StaffDiscount = (double)discAmt,

                };

                chanReportList.Add(reportDto);

            }

            var toReturnItemReportDto =  new ToReturnItemxChannelReportDto()
            {
                Report = chanReportList,
                Total = new SalesByChanReportDto ()
                {
                    Amount = chanReportList.Sum(c => c.SalesTotal.Amount),
                    VAT = chanReportList.Sum(c => c.SalesTotal.VAT),
                    StaffDiscount = (double) discAmt,
                },
            };
                
                return new ServiceResponseModel<ReportResult<ToReturnItemxChannelReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnItemxChannelReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = dateFrom,
                            TimeTo = dateTo
                        }
                    },
                    Status = ResponseStatus.Success
                };


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>> StaffSalesReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .ToList();

            var orders = _repositoryManager.CustomOrderChannel.ListAllChannels(trackChanges)
            .Where(c => c.Order.IsPaid == true
            && c.Order.RestaurantId == restaurantId)
            .Where(c => c.Order.HasRefunds == false)
            .Where(c => c.Order.HasBeenRefunded == false)
            .Where(c => c.Order.IsRefundOrder == false)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
            .Where(c => c.Order.DateCreated >= dateFrom && c.Order.DateCreated <= dateTo)
            .ToList();
            

            decimal discAmt = 0;

            foreach (var item in _itemClassGroup)
            {
                if(item.Order.Code != null)
                {
                    if (item.Order.Code.DiscountType == DiscountType.StaffDiscount.ToString())
                    {
                        discAmt += item.Order.DiscountAmount;

                    }
                }
                
            }


            var channelGroup = orders.GroupBy(c => new 
            {
                Channel = c.CustomChannel,

            });

            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            });

            var staffs = _itemClassGroup.GroupBy(c => new 
            {
                Staff = c.Order.CreatedBy,
            });

            var group = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass.Name,
            });


            var SalesReportList = new List<ChanXRevReportDto>();

            foreach (var channel in staffs)
            {
                var reportDto = new ChanXRevReportDto();
                //reportDto.Channel = channel.Key.Channel.Name;
                reportDto.Staff = channel.Key.Staff.FirstName + " " + channel.Key.Staff.LastName;

                var staffGroup = channel.GroupBy(c => c.Order.CreatedBy.LastName).Select(d => new SalesByStaffReportDto()
                {
                    Staff = d.Key,
                    Amount = d.Sum(c => c.Amount),

                }).ToList();

                reportDto.CashierInfo = staffGroup;

                reportDto.CashierTotal = new SalesByStaffReportDto()
                {
                    Amount = staffGroup.Sum(c => c.Amount),

                };

                SalesReportList.Add(reportDto);

            }


            var toReturnItemReportDto =  new ToReturnItemxRevReportDto()
                {
        
                    ChannelReport = SalesReportList,
                    ChannelTotal = new SalesByStaffReportDto()
                    {
                        Amount = SalesReportList.Sum(c => c.CashierTotal.Amount),
                        //StaffDiscount = SalesReportList.Sum(c => c.CashierTotal.VAT),
                    },


            };
                
                return new ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = dateFrom,
                            TimeTo = dateTo
                        }
                    },
                    Status = ResponseStatus.Success
                };


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> DailySalesByItemReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               //.Where(c => (string.IsNullOrEmpty(itemId) || c.ItemId == itemId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .OrderBy(c => c.DateCreated)
               .ToList();

            //decimal taxes = 0;
            double taxSum = 0;

            // var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            // .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            // .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            // .Where(c => c.IsPaid == true);

             if(existingRestaurant.Data.TaxExclusive == false)
                {
                    
                    var toAdd = await _repositoryManager.Tax.GetAllTax(existingRestaurant.Data.Id, trackChanges);

                    foreach(var tax in toAdd.Data.Where(c => c.IsActive == true))
                    {
                        taxSum += (double)tax.Amount; 
                    }


                    // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                    //taxes += taxSum / (taxSum + 100) * reports.Sum(c => c.TotalAmount);

                    
                }
               

              


            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
                Date = c.Order.DateCreated,
                Location = c.Order.RevenueCenter
            });

            var group = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass.Name,
            });

            // item grouping 
            var itemGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            }).Select(c => new ItemGroupingDto()
            {
                Quantity = c.Sum(c => c.Quantity),
                ItemClass = c.Key.Item.ItemClass.Name,
                Price = (double)c.First().Price,
                Amount = c.Sum(c => c.Amount),
                SellingPrice = (double)c.Key.Item.SellingPrice
            }).AsEnumerable();

           


            var itemClassReportList = new List<SalesItemReportDto>();
                foreach (var itemClass in itemClassGroup)
                {
                    var itemClassReportDto = new SalesItemReportDto();
                    itemClassReportDto.Item = itemClass.Key.Item.Name;
                    itemClassReportDto.DateCreated = itemClass.Key.Date;
                    itemClassReportDto.Location = itemClass.Key.Location.Name;


                
                    var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesByItemReportDto()
                    {
                        Item = d.Key.Name,
                        ItemClass = d.Key.ItemClass.Name,
                        QuantitySold = d.Sum(c => c.Quantity),
                        GrossSales = (double)d.Sum(c => c.Amount),
                        SellingPrice = d.Key.SellingPrice,
                        //individual item costprice
                        CostPrice = (double)d.Key.RevenueCenters
                            .Where(e => e.RevenueCenterId == (string.IsNullOrEmpty(revenueCenterId) ? e.RevenueCenterId : revenueCenterId))
                            .FirstOrDefault().CostPrice,
                        NetSales = (double)d.Key.CostPrice,
                        CostOfGoods = d.Sum(c => c.Quantity),

                    }).ToList();
                    
                    itemClassReportDto.Items = classGroup;
                    itemClassReportDto.ReportTotal = new SalesByItemReportDto()
                    {
                        GrossSales = classGroup.Sum(c => c.GrossSales),
                        QuantitySold = classGroup.Sum(c => c.QuantitySold),
                        NetSales = classGroup.Sum(c => c.GrossSales) - (taxSum / (taxSum + 100) * classGroup.Sum(c => c.GrossSales)) ,
                        CostOfGoods = classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice),
                        GrossProfit = classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice)),
                        Margin = (classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice))) / classGroup.Sum(c => c.GrossSales) * 100,
                    };

                    itemClassReportList.Add(itemClassReportDto);

                }

                var toReturnItemReportDto =  new ToReturnItemReportDto()
                {
        
                    Item = itemClassReportList,
                    Total = new SalesByItemReportDto()
                    {
                        Item = itemClassGroup.ToString(),
                        ItemClass = group.ToString(),
                        QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),
                        GrossSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        NetSales = itemClassReportList.Sum(c => c.ReportTotal.NetSales),
                        CostOfGoods = itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods),  
                        GrossProfit = itemClassReportList.Sum(c => c.ReportTotal.GrossProfit),
                        
                    }
                };
                
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnItemReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = timeFrom,
                            TimeTo = timeTo
                        }
                    },
                    Status = ResponseStatus.Success
                };

                
            //}


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> DailyItemsByPriceList(string restaurantId, string revenueCenterId, string priceListId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false
               && c.Order.PriceList != null)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
                .Where(c => (string.IsNullOrEmpty(priceListId) || c.Order.PriceListId == priceListId))
               //.Where(c => (string.IsNullOrEmpty(itemId) || c.ItemId == itemId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .OrderBy(c => c.DateCreated)
               .ToList();

            decimal taxes = 0;
            double taxSum = 0;

            var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.IsPaid == true);

             if(existingRestaurant.Data.TaxExclusive == false)
                {
                    
                    var toAdd = await _repositoryManager.Tax.GetAllTax(existingRestaurant.Data.Id, trackChanges);

                    foreach(var tax in toAdd.Data.Where(c => c.IsActive == true))
                    {
                        taxSum += (double)tax.Amount; 
                    }


                    // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                    //taxes += taxSum / (taxSum + 100) * reports.Sum(c => c.TotalAmount);

                    
                }
               

              


            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
                Date = c.Order.DateCreated,
                Location = c.Order.RevenueCenter,
                PriceList = c.Order.PriceList
                
            });

            var group = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass.Name,
            });

            // item grouping 
            var itemGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            }).Select(c => new ItemGroupingDto()
            {
                Quantity = c.Sum(c => c.Quantity),
                ItemClass = c.Key.Item.ItemClass.Name,
                Price = (double)c.First().Price,
                Amount = c.Sum(c => c.Amount),
                SellingPrice = (double)c.Key.Item.SellingPrice
            }).AsEnumerable();

           


            var itemClassReportList = new List<SalesItemReportDto>();
                foreach (var itemClass in itemClassGroup)
                {
                    var itemClassReportDto = new SalesItemReportDto();
                    itemClassReportDto.Item = itemClass.Key.Item.Name;
                    itemClassReportDto.DateCreated = itemClass.Key.Date;
                    itemClassReportDto.Location = itemClass.Key.Location.Name;
                    itemClassReportDto.PriceList = itemClass.Key.PriceList.Name;


                
                    var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesByItemReportDto()
                    {
                        Item = d.Key.Name,
                        ItemClass = d.Key.ItemClass.Name,
                        QuantitySold = d.Sum(c => c.Quantity),
                        GrossSales = (double)d.Sum(c => c.Amount),
                        SellingPrice = d.Key.SellingPrice,
                        //individual item costprice
                        CostPrice = (double)d.Key.CostPrice,
                        NetSales = (double)d.Key.CostPrice,
                        CostOfGoods = d.Sum(c => c.Quantity),

                    }).ToList();
                    
                    itemClassReportDto.Items = classGroup;
                    itemClassReportDto.ReportTotal = new SalesByItemReportDto()
                    {
                        GrossSales = classGroup.Sum(c => c.GrossSales),
                        QuantitySold = classGroup.Sum(c => c.QuantitySold),
                        NetSales =  classGroup.Sum(c => c.GrossSales) - (taxSum / (taxSum + 100) * classGroup.Sum(c => c.GrossSales)),
                        CostOfGoods = classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice),
                        GrossProfit = classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice)),
                        Margin = (classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice))) / classGroup.Sum(c => c.GrossSales) * 100,
                    };

                    itemClassReportList.Add(itemClassReportDto);

                }

                var toReturnItemReportDto =  new ToReturnItemReportDto()
                {
        
                    Item = itemClassReportList,
                    Total = new SalesByItemReportDto()
                    {
                        Item = itemClassGroup.ToString(),
                        ItemClass = group.ToString(),
                        QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),
                        GrossSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        NetSales = itemClassReportList.Sum(c => c.ReportTotal.NetSales),
                        CostOfGoods = itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods),  
                        GrossProfit = itemClassReportList.Sum(c => c.ReportTotal.GrossProfit),
                        
                    }
                };
                
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnItemReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = dateFrom,
                            TimeTo = dateTo
                        }
                    },
                    Status = ResponseStatus.Success
                };

                
            //}


            
        }


        public async Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> FoodDrinkReport(string restaurantId, string revenueCenterId, string category, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // if (revenueCenterId is null)
            // {
            //     return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
            //     {
            //         Message = "A Revenue Center Must Be Selected",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null)
            .Where(c => c.Item.ItemClass.ItemCategory == category)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => c.IsActive == true)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => c.Amount > 0)
               .ToList();

               //var sPrice = _itemClassGroup.Select(c => c.Item);
             //var fin = (double)sPrice.First().SellingPrice != 0 ? (double)sPrice.First().SellingPrice : 1;
            //    var cost = (double)sPrice.First().CostPrice != 0 ? (double)sPrice.First().CostPrice : 1 ;


            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
                
            });

            var group = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass.Name,
            });

            // item grouping 
            var itemGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            }).Select(c => new ItemGroupingDto()
            {
                Quantity = c.Sum(c => c.Quantity),
                ItemClass = c.Key.Item.ItemClass.Name,
                Price = (double)c.First().Price,
                Amount = c.Sum(c => c.Amount),
                SellingPrice = (double)c.Key.Item.SellingPrice
            }).AsEnumerable();

            //var revGroup = _itemClassGroup.GroupBy(c => new
            //{
            //    Item = c.Item.RevenueCenters,
            //}).Select(c => new ItemGroupingDto()
            //{
            //    SellingPrice = (double)c.Key.Item.First().Price

            //}).AsEnumerable();

            //var sP = revGroup.First().SellingPrice;
            //var cP = itemGroup.First().Price;


            var itemClassReportList = new List<SalesItemReportDto>();
                foreach (var itemClass in itemClassGroup)
                {
                    var itemClassReportDto = new SalesItemReportDto();
                    itemClassReportDto.Item = itemClass.Key.Item.Name;


                
                    var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesByItemReportDto()
                    {
                        Item = d.Key.Name,
                        ItemClass = d.Key.ItemClass.Name,
                        QuantitySold = d.Sum(c => c.Quantity),
                        GrossSales = (double)d.Sum(c => c.Amount),
                        SellingPrice = d.Key.SellingPrice,
                        //individual item costprice
                        CostPrice = (double)d.Key.CostPrice,
                        NetSales = (double)d.Key.CostPrice,
                        // AveragePrice = d.Sum(e => e.Amount) / itemClassGroup.Count(),
                        CostOfGoods = d.Sum(c => c.Quantity)

                    }).ToList();
                    
                    itemClassReportDto.Items = classGroup;
                    itemClassReportDto.ReportTotal = new SalesByItemReportDto()
                    {
                        GrossSales = classGroup.Sum(c => c.GrossSales),
                        QuantitySold = classGroup.Sum(c => c.QuantitySold),
                        NetSales = classGroup.Sum(c => c.GrossSales),
                        CostOfGoods = classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice),
                        GrossProfit = classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice)),
                        Margin = (classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice))) / classGroup.Sum(c => c.GrossSales) * 100,
                    };

                    itemClassReportList.Add(itemClassReportDto);

                }

                var toReturnItemReportDto =  new ToReturnItemReportDto()
                {
        
                    Item = itemClassReportList,
                    Total = new SalesByItemReportDto()
                    {
                        Item = itemClassGroup.ToString(),
                        ItemClass = group.ToString(),
                        QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),
                        GrossSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        NetSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        CostOfGoods = itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods),  
                        GrossProfit = itemClassReportList.Sum(c => c.ReportTotal.GrossProfit),
                        //Margin = (itemClassReportList.Sum(c => c.ReportTotal.GrossSales) * (itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods) * cP)) / itemClassReportList.Sum(c => c.ReportTotal.GrossSales),

                    }
                };
                
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnItemReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo
                        }
                    },
                    Status = ResponseStatus.Success
                };

                
            //}


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> SalesByItemReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //if (revenueCenterId is null)
            //{
            //    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
            //    {
            //        Message = "A Revenue Center Must Be Selected",
            //        Status = ResponseStatus.NotFound
            //    };
            //}

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               //.Where(c => (string.IsNullOrEmpty(itemId) || c.ItemId == itemId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .ToList();

               //var sPrice = _itemClassGroup.Select(c => c.Item);
             //var fin = (double)sPrice.First().SellingPrice != 0 ? (double)sPrice.First().SellingPrice : 1;
            //    var cost = (double)sPrice.First().CostPrice != 0 ? (double)sPrice.First().CostPrice : 1 ;


            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            });

            var group = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass.Name,
            });

            // item grouping 
            var itemGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            }).Select(c => new ItemGroupingDto()
            {
                Quantity = c.Sum(c => c.Quantity),
                ItemClass = c.Key.Item.ItemClass.Name,
                Price = (double)c.First().Price,
                Amount = c.Sum(c => c.Amount),
                SellingPrice = (double)c.Key.Item.SellingPrice
            }).AsEnumerable();

            //var revGroup = _itemClassGroup.GroupBy(c => new
            //{
            //    Item = c.Item.RevenueCenters,
            //}).Select(c => new ItemGroupingDto()
            //{
            //    SellingPrice = (double)c.Key.Item.First().Price

            //}).AsEnumerable();

            //var sP = revGroup.First().SellingPrice;
            //var cP = itemGroup.First().Price;


            var itemClassReportList = new List<SalesItemReportDto>();
                foreach (var itemClass in itemClassGroup)
                {
                    var itemClassReportDto = new SalesItemReportDto();
                    itemClassReportDto.Item = itemClass.Key.Item.Name;
                
                    var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesByItemReportDto()
                    {
                        Item = d.Key.Name,
                        ItemClass = d.Key.ItemClass.Name,
                        QuantitySold = d.Sum(c => c.Quantity),
                        GrossSales = (double)d.Sum(c => c.Amount),
                        SellingPrice = d.Key.SellingPrice,
                        //individual item costprice
                        CostPrice = (double)d.Key.CostPrice,
                        NetSales = (double)d.Key.CostPrice,
                        // AveragePrice = d.Sum(e => e.Amount) / itemClassGroup.Count(),
                        CostOfGoods = d.Sum(c => c.Quantity),
                        //DateCreated = d.Key.DateCreated

                    }).ToList();
                    
                    itemClassReportDto.Items = classGroup;
                    itemClassReportDto.ReportTotal = new SalesByItemReportDto()
                    {
                        GrossSales = classGroup.Sum(c => c.GrossSales),
                        QuantitySold = classGroup.Sum(c => c.QuantitySold),
                        NetSales = classGroup.Sum(c => c.GrossSales),
                        CostOfGoods = classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice),
                        GrossProfit = classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice)),
                        Margin = (classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice))) / classGroup.Sum(c => c.GrossSales) * 100,
                    };

                    itemClassReportList.Add(itemClassReportDto);

                }

                var toReturnItemReportDto =  new ToReturnItemReportDto()
                {
        
                    Item = itemClassReportList,
                    Total = new SalesByItemReportDto()
                    {
                        Item = itemClassGroup.ToString(),
                        ItemClass = group.ToString(),
                        QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),
                        GrossSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        NetSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        CostOfGoods = itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods),  
                        GrossProfit = itemClassReportList.Sum(c => c.ReportTotal.GrossProfit),
                        //Margin = (itemClassReportList.Sum(c => c.ReportTotal.GrossSales) * (itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods) * cP)) / itemClassReportList.Sum(c => c.ReportTotal.GrossSales),

                    }
                };
                
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnItemReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = timeFrom,
                            TimeTo = timeTo
                        }
                    },
                    Status = ResponseStatus.Success
                };

                
            //}


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>> RecipeSaleReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => c.IsActive == true)
               //.Where(c => c.Amount > 0)
               .ToList();

            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass,
                Location = c.Order.RevenueCenter,
                UOM = c.Item.UnitOfMeasurement
            });

            var itemClassReportList = new List<RecipeSaleReportDto>();
            foreach (var itemClass in itemClassGroup)
            {
                var itemClassReportDto = new RecipeSaleReportDto();
                itemClassReportDto.ItemClass = itemClass.Key.ItemClass.Name;
                itemClassReportDto.Location = itemClass.Key.Location.Name;
                itemClassReportDto.UOM = itemClass.Key.UOM.Name;

             
                var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new RecipeSalesReportDto()
                {
                    Item = d.Key.Name,
                    QuantitySold = d.Sum(c => c.Quantity),

                }).ToList();
                
                itemClassReportDto.Items = classGroup;
                itemClassReportDto.ReportTotal = new RecipeSalesReportDto()
                {
                    QuantitySold = classGroup.Sum(c => c.QuantitySold),
                };
               

                

                itemClassReportList.Add(itemClassReportDto);

            }

            var toReturnItemSalesReportDto =  new ToReturnRecipeReportDto()
            {
    
                ItemClass = itemClassReportList,
                Total = new RecipeSalesReportDto()
                {
                    Item = itemClassGroup.ToString(),
                    QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),
                }
            };


            return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
            {
                Data = new ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>()
                {
                    Result = toReturnItemSalesReportDto,
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo,
                        TimeFrom = dateFrom,
                        TimeTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }

        // public async Task<ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>> RecipeSaleReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        // {
        //     var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
        //     if (existingRestaurant.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
        //         {
        //             Message = "Restaurant Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     var revenueCenter = new RevenueCenter();
        //     if (!string.IsNullOrEmpty(revenueCenterId))
        //     {
        //         var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
        //         if (existingRevenueCenter.Status == ResponseStatus.NotFound)
        //         {
        //             return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
        //             {
        //                 Message = "RevenueCenter Does Not Exist",
        //                 Status = ResponseStatus.NotFound
        //             };
        //         }

        //         revenueCenter = existingRevenueCenter.Data;
        //     }

        //     var items = _repositoryManager.ItemOrder.GetItems(true);
        //     var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
        //     .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
        //     .Where(c => c.Item != null)
        //        .Where(c => c.IsRefunded == false
        //        && c.Order.RestaurantId == restaurantId
        //        && c.Order.HasBeenRefunded == false)
        //        .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
        //        .Where(c => c.IsActive == true)
        //        //.Where(c => c.Amount > 0)
        //        .ToList();


        //     var itemClassGroup = _itemClassGroup.GroupBy(c => new
        //     {
        //         ItemClass = c.Item.ItemClass, 
        //         //Item = c.Item,
        //         Date = c.Order.DateCreated,
        //         Location = c.Order.RevenueCenter,
        //         UOM = c.Item.UnitOfMeasurement
        //     });

        //     var group = _itemClassGroup.GroupBy(c => new
        //     {
        //         ItemClass = c.Item.ItemClass,
        //     });

        //     var itemClassReportList = new List<RecipeSaleReportDto>();
        //         foreach (var itemClass in itemClassGroup)
        //         {
        //             var itemClassReportDto = new RecipeSaleReportDto();
        //             //itemClassReportDto.Item = itemClass.Key.Item.Name;
        //             itemClassReportDto.ItemClass = itemClass.Key.ItemClass.Name;
        //             // itemClassReportDto.UOM = itemClass.Key.UOM.Name;
        //             // itemClassReportDto.Location = itemClass.Key.Location.Name;
                
        //             var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new RecipeSalesReportDto()
        //             {
        //                 Item = d.Key.Name,
        //                 //ItemClass = d.Key.ItemClass.Name,
        //                 QuantitySold = d.Sum(c => c.Quantity),
        //                 //SellingPrice = d.Key.SellingPrice,
        //                 // UOM = d.Key.UnitOfMeasurement.Name,

        //             }).ToList();
                    
        //             itemClassReportDto.Items = classGroup;
        //             itemClassReportDto.ReportTotal = new RecipeSalesReportDto()
        //             {
        //                 QuantitySold = classGroup.Sum(c => c.QuantitySold),
        //             };

        //             itemClassReportList.Add(itemClassReportDto);

        //         }

        //         var toReturnItemReportDto =  new ToReturnRecipeReportDto()
        //         {
        //             ItemClass = itemClassReportList,
        //             Total = new RecipeSalesReportDto()
        //             {
        //                 Item = itemClassGroup.ToString(),
        //                 //ItemClass = group.ToString(),
        //                 QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),

        //             }
        //         };
                
        //         return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
        //         {
        //             Data = new ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>()
        //             {
        //                 Result = toReturnItemReportDto,
        //                 ParamFilter = new ItemReportFilterDto()
        //                 {
        //                     RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
        //                     RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
        //                     DateFrom = dateFrom,
        //                     DateTo = dateTo,
        //                     TimeFrom = dateFrom,
        //                     TimeTo = dateTo,
        //                 }
        //             },
        //             Status = ResponseStatus.Success
        //         };
            
        // }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> DailyItemReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //if (revenueCenterId is null)
            //{
            //    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
            //    {
            //        Message = "A Revenue Center Must Be Selected",
            //        Status = ResponseStatus.NotFound
            //    };
            //}

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               //.Where(c => (string.IsNullOrEmpty(itemId) || c.ItemId == itemId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .ToList();

            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
                Date = c.Order.DateCreated,
                Location = c.Order.RevenueCenter,
                PriceList = c.Order.PriceList
            });

            var group = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass.Name,
            });

            // item grouping 
            var itemGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            }).Select(c => new ItemGroupingDto()
            {
                Quantity = c.Sum(c => c.Quantity),
                ItemClass = c.Key.Item.ItemClass.Name,
                Price = (double)c.First().Price,
                Amount = c.Sum(c => c.Amount),
                SellingPrice = (double)c.Key.Item.SellingPrice
            }).AsEnumerable();

            var itemClassReportList = new List<SalesItemReportDto>();
                foreach (var itemClass in itemClassGroup)
                {
                    var itemClassReportDto = new SalesItemReportDto();
                    itemClassReportDto.Item = itemClass.Key.Item.Name;
                    itemClassReportDto.DateCreated = itemClass.Key.Date;
                    itemClassReportDto.Location = itemClass.Key.Location.Name;
                    //itemClassReportDto.PriceList = itemClass.Key.PriceList.Name;

                
                    var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesByItemReportDto()
                    {
                        Item = d.Key.Name,
                        ItemClass = d.Key.ItemClass.Name,
                        QuantitySold = d.Sum(c => c.Quantity),
                        GrossSales = (double)d.Sum(c => c.Amount),
                        SellingPrice = d.Key.SellingPrice,
                        //individual item costprice
                        CostPrice = (double)d.Key.CostPrice,
                        NetSales = (double)d.Key.CostPrice,
                        // AveragePrice = d.Sum(e => e.Amount) / itemClassGroup.Count(),
                        CostOfGoods = d.Sum(c => c.Quantity)

                    }).ToList();
                    
                    itemClassReportDto.Items = classGroup;
                    itemClassReportDto.ReportTotal = new SalesByItemReportDto()
                    {
                        GrossSales = classGroup.Sum(c => c.GrossSales),
                        QuantitySold = classGroup.Sum(c => c.QuantitySold),
                        NetSales = classGroup.Sum(c => c.GrossSales),
                        CostOfGoods = classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice),
                        GrossProfit = classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice)),
                        Margin = (classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice))) / classGroup.Sum(c => c.GrossSales) * 100,
                    };

                    itemClassReportList.Add(itemClassReportDto);

                }

                var toReturnItemReportDto =  new ToReturnItemReportDto()
                {
        
                    Item = itemClassReportList,
                    Total = new SalesByItemReportDto()
                    {
                        Item = itemClassGroup.ToString(),
                        ItemClass = group.ToString(),
                        QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),
                        GrossSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        //NetSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        //CostOfGoods = itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods),  
                        //GrossProfit = itemClassReportList.Sum(c => c.ReportTotal.GrossProfit),
                        //Margin = (itemClassReportList.Sum(c => c.ReportTotal.GrossSales) * (itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods) * cP)) / itemClassReportList.Sum(c => c.ReportTotal.GrossSales),

                    }
                };
                
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnItemReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = timeFrom,
                            TimeTo = timeTo
                        }
                    },
                    Status = ResponseStatus.Success
                };

                
            //}


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>> NewItemSaleReport(string restaurantId, string revenueCenterId, string staffId, string serviceType, string channel, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => (string.IsNullOrEmpty(staffId) || c.Order.CreatedById == staffId))
               .Where(c => (string.IsNullOrEmpty(serviceType) || c.Order.ServiceType == serviceType))
               .Where(c => (string.IsNullOrEmpty(channel) || c.Order.PaymentChannels.Any(c => c.Channel == channel)))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .ToList();


            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass, 
                //Item = c.Item,
                Date = c.Order.DateCreated,
                Location = c.Order.RevenueCenter,
                UOM = c.Item.UnitOfMeasurement
            });

            var group = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass,
            });

            var itemClassReportList = new List<RecipeSaleReportDto>();
                foreach (var itemClass in itemClassGroup)
                {
                    var itemClassReportDto = new RecipeSaleReportDto();
                    //itemClassReportDto.Item = itemClass.Key.Item.Name;
                    itemClassReportDto.ItemClass = itemClass.Key.ItemClass.Name;
                    itemClassReportDto.UOM = itemClass.Key.UOM.Name;
                    itemClassReportDto.Location = itemClass.Key.Location.Name;
                
                    var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new RecipeSalesReportDto()
                    {
                        Item = d.Key.Name,
                        //ItemClass = d.Key.ItemClass.Name,
                        QuantitySold = d.Sum(c => c.Quantity),
                        //SellingPrice = d.Key.SellingPrice,
                        // UOM = d.Key.UnitOfMeasurement.Name,

                    }).ToList();
                    
                    itemClassReportDto.Items = classGroup;
                    itemClassReportDto.ReportTotal = new RecipeSalesReportDto()
                    {
                        QuantitySold = classGroup.Sum(c => c.QuantitySold),
                    };

                    itemClassReportList.Add(itemClassReportDto);

                }

                var toReturnItemReportDto =  new ToReturnRecipeReportDto()
                {
                    ItemClass = itemClassReportList,
                    Total = new RecipeSalesReportDto()
                    {
                        Item = itemClassGroup.ToString(),
                        //ItemClass = group.ToString(),
                        QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),

                    }
                };
                
                return new ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = dateFrom,
                            TimeTo = dateTo,
                        }
                    },
                    Status = ResponseStatus.Success
                };
            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> ItemReport(string restaurantId, string revenueCenterId, string itemId, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //if (revenueCenterId is null)
            //{
            //    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
            //    {
            //        Message = "A Revenue Center Must Be Selected",
            //        Status = ResponseStatus.NotFound
            //    };
            //}

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => (string.IsNullOrEmpty(itemId) || c.ItemId == itemId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .ToList();

               //var sPrice = _itemClassGroup.Select(c => c.Item);
             //var fin = (double)sPrice.First().SellingPrice != 0 ? (double)sPrice.First().SellingPrice : 1;
            //    var cost = (double)sPrice.First().CostPrice != 0 ? (double)sPrice.First().CostPrice : 1 ;


            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            });

            var group = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass.Name,
            });

            // item grouping 
            var itemGroup = _itemClassGroup.GroupBy(c => new
            {
                Item = c.Item,
            }).Select(c => new ItemGroupingDto()
            {
                Quantity = c.Sum(c => c.Quantity),
                ItemClass = c.Key.Item.ItemClass.Name,
                Price = (double)c.First().Price,
                Amount = c.Sum(c => c.Amount),
                SellingPrice = (double)c.Key.Item.SellingPrice
            }).AsEnumerable();

            //var revGroup = _itemClassGroup.GroupBy(c => new
            //{
            //    Item = c.Item.RevenueCenters,
            //}).Select(c => new ItemGroupingDto()
            //{
            //    SellingPrice = (double)c.Key.Item.First().Price

            //}).AsEnumerable();

            //var sP = revGroup.First().SellingPrice;
            //var cP = itemGroup.First().Price;


            var itemClassReportList = new List<SalesItemReportDto>();
                foreach (var itemClass in itemClassGroup)
                {
                    var itemClassReportDto = new SalesItemReportDto();
                    itemClassReportDto.Item = itemClass.Key.Item.Name;

                
                    var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesByItemReportDto()
                    {
                        Item = d.Key.Name,
                        ItemClass = d.Key.ItemClass.Name,
                        QuantitySold = d.Sum(c => c.Quantity),
                        GrossSales = (double)d.Sum(c => c.Amount),
                        SellingPrice = d.Key.SellingPrice,
                        //individual item costprice
                        CostPrice = (double)d.Key.CostPrice,
                        NetSales = (double)d.Key.CostPrice,
                        // AveragePrice = d.Sum(e => e.Amount) / itemClassGroup.Count(),
                        CostOfGoods = d.Sum(c => c.Quantity)

                    }).ToList();
                    
                    itemClassReportDto.Items = classGroup;
                    itemClassReportDto.ReportTotal = new SalesByItemReportDto()
                    {
                        GrossSales = classGroup.Sum(c => c.GrossSales),
                        QuantitySold = classGroup.Sum(c => c.QuantitySold),
                        NetSales = classGroup.Sum(c => c.GrossSales),
                        CostOfGoods = classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice),
                        GrossProfit = classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice)),
                        Margin = (classGroup.Sum(c => c.GrossSales) - (classGroup.Sum(c => c.QuantitySold) * classGroup.Sum(c => c.CostPrice))) / classGroup.Sum(c => c.GrossSales) * 100,
                    };

                    itemClassReportList.Add(itemClassReportDto);

                }

                var toReturnItemReportDto =  new ToReturnItemReportDto()
                {
        
                    Item = itemClassReportList,
                    Total = new SalesByItemReportDto()
                    {
                        Item = itemClassGroup.ToString(),
                        ItemClass = group.ToString(),
                        QuantitySold = itemClassReportList.Sum(c => c.ReportTotal.QuantitySold),
                        GrossSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        NetSales = itemClassReportList.Sum(c => c.ReportTotal.GrossSales),
                        CostOfGoods = itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods),  
                        GrossProfit = itemClassReportList.Sum(c => c.ReportTotal.GrossProfit),
                        //Margin = (itemClassReportList.Sum(c => c.ReportTotal.GrossSales) * (itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods) * cP)) / itemClassReportList.Sum(c => c.ReportTotal.GrossSales),

                    }
                };
                
                return new ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>()
                {
                    Data = new ReportResult<ToReturnItemReportDto, ItemReportFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemReportFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            TimeFrom = timeFrom,
                            TimeTo = timeTo
                        }
                    },
                    Status = ResponseStatus.Success
                };

                
            //}


            
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>> SalesMixReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (revenueCenterId is null)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
                {
                    Message = "A Revenue Center Must Be Selected",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            // var items = _repositoryManager.ItemOrder.GetItems(true);
            // var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            // .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            // .Where(c => c.Item != null)
            //    .Where(c => c.IsRefunded == false
            //    && c.Order.RestaurantId == restaurantId
            //    && c.Order.HasBeenRefunded == false)
            //    .Where(c => string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId)
            //    .Where(c => c.IsActive == true)
            //    .Where(c => c.Amount > 0)
            //    .ToList();

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo
            && c.Item != null
            && !c.IsRefunded
            && c.Order.RestaurantId == restaurantId
            && !c.Order.HasBeenRefunded
            && (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId)
            && c.IsActive
            && c.Amount > 0)
            .ToList();

            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass
            });

            var itemClassReportList = new List<ItemClassSalesReportDto>();
            foreach (var itemClass in itemClassGroup)
            {
                var itemClassReportDto = new ItemClassSalesReportDto();
                itemClassReportDto.ItemClass = itemClass.Key.ItemClass.Name;

             
                var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesMixReportDto()
                {
                    Items = d.Key.Name,
                    GrossSales = d.Sum(e => e.Amount),
                    QuantitySold = d.Sum(c => c.Quantity),
                    ItemQuantity = items.Sum(c => c.Quantity),
                    ItemAmount = items.Sum(c => c.Amount),
                    PercentageQuantitySold = d.Sum(c => c.Quantity),
                    PercentageSales = d.Sum(c => c.Amount) ,
                    SalesLessItems = d.Sum(c => c.Amount) - d.Key.CostPrice,
                    AveragePrice = d.Sum(e => e.Amount) / itemClassGroup.Count(),
                    CostOfGoods = d.Sum(c => c.Price)

                }).ToList();
                
                itemClassReportDto.Items = classGroup;
                itemClassReportDto.Total = new SalesMixReportDto()
                {
                    GrossSales = classGroup.Sum(c => c.GrossSales),
                    QuantitySold = classGroup.Sum(c => c.QuantitySold),
                    ItemQuantity = classGroup.Sum(c => c.ItemQuantity),
                    ItemAmount = classGroup.Sum(c => c.ItemAmount),
                    PercentageQuantitySold = classGroup.Sum(c => c.PercentageQuantitySold),
                    //PercentageSales = classGroup.Sum(c => c.GrossSales) / classGroup.Sum(c => c.ItemAmount) * 100,
                    SalesLessItems = classGroup.Sum(c => c.SalesLessItems),
                    CostOfGoods = classGroup.Sum(c => c.CostOfGoods),
                    //AveragePrice = classGroup.Sum(c => c.GrossSales) / classGroup.Sum(c => c.QuantitySold),
                };
               

                

                itemClassReportList.Add(itemClassReportDto);

            }

            var toReturnItemSalesReportDto =  new ToReturnItemSalesReportDto()
            {
    
                ItemClass = itemClassReportList,
                Total = new SalesMixReportDto()
                {
                    Items = itemClassGroup.ToString(),
                    GrossSales = itemClassReportList.Sum(c => c.Total.GrossSales),
                    GrossProfit = itemClassReportList.Sum(c => c.Total.GrossSales) - itemClassReportList.Sum(c => c.Total.CostOfGoods),
                    Margin = (itemClassReportList.Sum(c => c.Total.GrossSales) - (itemClassReportList.Sum(c => c.Total.CostOfGoods) * (decimal)itemClassReportList.Sum(c => c.Total.QuantitySold))) /  (decimal)(itemClassReportList.Sum(c => c.Total.QuantitySold)) * itemClassReportList.Sum(c => c.Total.CostOfGoods) != 0 ? itemClassReportList.Sum(c => c.Total.CostOfGoods) : 1,
                    QuantitySold = itemClassReportList.Sum(c => c.Total.QuantitySold),
                    PercentageQuantitySold = itemClassReportList.Sum(c => c.Total.QuantitySold) / items.Sum(c => c.Quantity) * 100,
                    PercentageSales = itemClassReportList.Sum(c => c.Total.GrossSales) / items.Sum(c => c.Amount) * 100,
                    SalesLessItems = itemClassReportList.Sum(c => c.Total.SalesLessItems),
                    AveragePrice = itemClassReportList.Sum(c => c.Total.GrossSales) / items.Sum(c => c.Amount) * 100,
                    CostOfGoods = itemClassReportList.Sum(c => c.Total.CostOfGoods) * (decimal)itemClassReportList.Sum(c => c.Total.QuantitySold)
                }
            };


            return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
            {
                Data = new ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>()
                {
                    Result = toReturnItemSalesReportDto,
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>> NewSalesMixReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            // Cache restaurant and revenue center data
            // var restaurantTask = _cache.GetOrCreateAsync($"restaurant_{restaurantId}", entry =>
            // {
            //     entry.SlidingExpiration = TimeSpan.FromMinutes(10);
            //     return _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            // });

            // var revenueCenterTask = revenueCenterId != null ? _cache.GetOrCreateAsync($"revenueCenter_{revenueCenterId}", entry =>
            // {
            //     entry.SlidingExpiration = TimeSpan.FromMinutes(10);
            //     return _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            // }) : Task.FromResult<ServiceResponseModel<RevenueCenter>>(null);

            // await Task.WhenAll(restaurantTask, revenueCenterTask);

            // var existingRestaurant = await restaurantTask;
            // if (existingRestaurant.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
            //     {
            //         Message = "Restaurant Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            // if (revenueCenterId is null)
            // {
            //     return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
            //     {
            //         Message = "A Revenue Center Must Be Selected",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            // var existingRevenueCenter = await revenueCenterTask;
            // if (existingRevenueCenter?.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
            //     {
            //         Message = "RevenueCenter Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //if (revenueCenterId is null)
            //{
            //    return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
            //    {
            //        Message = "A Revenue Center Must Be Selected",
            //        Status = ResponseStatus.NotFound
            //    };
            //}

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            // Optimize LINQ query
            var items = _repositoryManager.ItemOrder.GetItems(true);

            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo
            && c.Item != null
            && !c.IsRefunded
            && c.Order.RestaurantId == restaurantId
            && !c.Order.HasBeenRefunded
            && (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId)
            && c.IsActive
            && c.Amount > 0)
            .AsNoTracking()
            .ToList();

            if (_itemClassGroup.Count <= 0)
            {
                return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NotFound
                };
            }

            var totalQuantity = items.Sum(c => c.Quantity);
            var totalAmount = items.Sum(c => c.Amount);



            // var itemClassGroup = _itemClassGroup.GroupBy(c => new
            // {
            //     ItemClass = c.Item.ItemClass
            // }).ToList(); 
            
            var itemClassGroup = _itemClassGroup
            .GroupBy(c => new { ItemClass = c.ItemClass.Name })
            .ToList(); // Materialize the group to avoid multiple enumerations

            //var itemClassReportList = new List<ItemClassSalesReportDto>();
            var itemClassReportList = new ConcurrentBag<ItemClassSalesReportDto>();


            await Parallel.ForEachAsync(itemClassGroup, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, 
            async (itemClass, ct) =>
            {
                var itemClassReportDto = new ItemClassSalesReportDto
                {
                    ItemClass = itemClass.Key.ItemClass
                };

                var classGroup = itemClass
                    .GroupBy(c => c.Item.Name)
                    .Select(d => new SalesMixReportDto
                    {
                        Items = d.Key,
                        GrossSales = d.Sum(e => e.Amount),
                        QuantitySold = d.Sum(c => c.Quantity),
                        ItemQuantity = totalQuantity,
                        ItemAmount = totalAmount,
                        PercentageQuantitySold = d.Sum(c => c.Quantity),
                        PercentageSales = d.Sum(c => c.Amount),
                        SalesLessItems = d.Sum(c => c.Amount) - d.First().Price,
                        AveragePrice = d.Sum(e => e.Amount) / itemClassGroup.Count,
                        CostOfGoods = d.Sum(c => c.Price)
                    })
                    .ToList();

                itemClassReportDto.Items = classGroup;
                itemClassReportDto.Total = new SalesMixReportDto
                {
                    GrossSales = classGroup.Sum(c => c.GrossSales),
                    QuantitySold = classGroup.Sum(c => c.QuantitySold),
                    ItemQuantity = totalQuantity,
                    ItemAmount = totalAmount,
                    PercentageQuantitySold = classGroup.Sum(c => c.PercentageQuantitySold),
                    SalesLessItems = classGroup.Sum(c => c.SalesLessItems),
                    AveragePrice = classGroup.Sum(c => c.GrossSales) /  itemClassGroup.Count,
                    CostOfGoods = classGroup.Sum(c => c.CostOfGoods),
                };

                itemClassReportList.Add(itemClassReportDto);
            });

            //await Task.WhenAll();
                    // var tasks = itemClassGroup.Select(itemClass =>
                    // {
                    //     return Task.Run(() =>
                    //     {
                    //         var itemClassReportDto = new ItemClassSalesReportDto();
                    //         itemClassReportDto.ItemClass = itemClass.Key.ItemClass.Name;

                    //         var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new SalesMixReportDto()
                    //         {
                    //             Items = d.Key.Name,
                    //             GrossSales = d.Sum(e => e.Amount),
                    //             QuantitySold = d.Sum(c => c.Quantity),
                    //             ItemQuantity = items.Sum(c => c.Quantity),
                    //             ItemAmount = items.Sum(c => c.Amount),
                    //             PercentageQuantitySold = d.Sum(c => c.Quantity),
                    //             PercentageSales = d.Sum(c => c.Amount),
                    //             SalesLessItems = d.Sum(c => c.Amount) - d.Key.CostPrice,
                    //             AveragePrice = d.Sum(e => e.Amount) / itemClassGroup.Count,
                    //             CostOfGoods = d.Sum(c => c.Price)
                    //         }).ToList();

                    //         itemClassReportDto.Items = classGroup;
                    //         itemClassReportDto.Total = new SalesMixReportDto()
                    //         {
                    //             GrossSales = classGroup.Sum(c => c.GrossSales),
                    //             QuantitySold = classGroup.Sum(c => c.QuantitySold),
                    //             ItemQuantity = classGroup.Sum(c => c.ItemQuantity),
                    //             ItemAmount = classGroup.Sum(c => c.ItemAmount),
                    //             PercentageQuantitySold = classGroup.Sum(c => c.PercentageQuantitySold),
                    //             SalesLessItems = classGroup.Sum(c => c.SalesLessItems),
                    //             CostOfGoods = classGroup.Sum(c => c.CostOfGoods),
                    //         };

                    //         itemClassReportList.Add(itemClassReportDto);
                    //     });
                    // });

                    //await Task.WhenAll(tasks);

            var toReturnItemSalesReportDto =  new ToReturnItemSalesReportDto()
            {
    
                ItemClass = itemClassReportList.ToList(),
                Total = new SalesMixReportDto()
                {
                    Items = itemClassGroup.ToString(),
                    GrossSales = itemClassReportList.Sum(c => c.Total.GrossSales),
                    GrossProfit = itemClassReportList.Sum(c => c.Total.GrossSales) - itemClassReportList.Sum(c => c.Total.CostOfGoods),
                    Margin = (itemClassReportList.Sum(c => c.Total.GrossSales) - (itemClassReportList.Sum(c => c.Total.CostOfGoods) * (decimal)itemClassReportList.Sum(c => c.Total.QuantitySold))) /  (decimal)itemClassReportList.Sum(c => c.Total.QuantitySold) * itemClassReportList.Sum(c => c.Total.CostOfGoods) != 0 ? itemClassReportList.Sum(c => c.Total.CostOfGoods) : 1,
                    QuantitySold = itemClassReportList.Sum(c => c.Total.QuantitySold),
                    PercentageQuantitySold = itemClassReportList.Sum(c => c.Total.QuantitySold) / totalQuantity * 100,
                    PercentageSales = itemClassReportList.Sum(c => c.Total.GrossSales) / totalAmount * 100,
                    SalesLessItems = itemClassReportList.Sum(c => c.Total.SalesLessItems),
                    AveragePrice = itemClassReportList.Sum(c => c.Total.GrossSales) / totalAmount * 100,
                    CostOfGoods = itemClassReportList.Sum(c => c.Total.CostOfGoods) * (decimal)itemClassReportList.Sum(c => c.Total.QuantitySold)
                }
            };


            return new ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>()
            {
                Data = new ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>()
                {
                    Result = toReturnItemSalesReportDto,
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo,
                        TimeFrom = dateFrom,
                        TimeTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }


        public async Task<ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>> POSSalesMixReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo
            && c.Item != null
            && !c.IsRefunded
            && c.Order.RestaurantId == restaurantId
            && !c.Order.HasBeenRefunded
            && (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId)
            && c.IsActive
            && c.Amount > 0)
            .AsNoTracking()
            .ToList();

            if (_itemClassGroup.Count <= 0)
            {
                return new ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NotFound
                };
            }

            var totalQuantity = items.Sum(c => c.Quantity);


              var itemClassGroup = _itemClassGroup
            .GroupBy(c => new { ItemClass = c.ItemClass.Name })
            .ToList(); // Materialize the group to avoid multiple enumerations

            //var itemClassReportList = new List<ItemClassSalesReportDto>();
            var itemClassReportList = new ConcurrentBag<POSItemClassSalesReportDto>();

            await Parallel.ForEachAsync(itemClassGroup, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, 
            async (itemClass, ct) =>
            {
                var itemClassReportDto = new POSItemClassSalesReportDto
                {
                    ItemClass = itemClass.Key.ItemClass
                };

                var classGroup = itemClass
                    .GroupBy(c => c.Item.Name)
                    .Select(d => new POSSalesMixReportDto()
                {
                    Items = d.Key,
                    GrossSales = d.Sum(e => e.Amount),
                    QuantitySold = d.Sum(c => c.Quantity),
                    PercentageSales = d.Sum(e => e.Amount),
                    //ItemAmount = itemClass.Sum(c => c.Amount),
                    ItemQuantity = totalQuantity,

                }).ToList();

                itemClassReportDto.Items = classGroup;
                itemClassReportDto.Total = new POSSalesMixReportDto()
                {
                    GrossSales = classGroup.Sum(c => c.GrossSales),
                    QuantitySold = classGroup.Sum(c => c.QuantitySold),
                    PercentageSales = classGroup.Sum(c => c.GrossSales),
                    //TotalItemAmount = _itemClassGroup.Sum(c => c.Amount),
                    ItemQuantity = totalQuantity,
                };

                itemClassReportList.Add(itemClassReportDto);
            });

            // foreach (var itemClass in itemClassGroup)
            // {
            //     var itemClassReportDto = new POSItemClassSalesReportDto();
            //     itemClassReportDto.ItemClass = itemClass.Key.ItemClass;

            //     // var itmAmt = itemClass.Sum(c => c.Amount) * 100;
            //     // var totalItm = _itemClassGroup.Sum(c => c.Amount) * 100;
             
            //     var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new POSSalesMixReportDto()
            //     {
            //         Items = d.Key.Name,
            //         GrossSales = d.Sum(e => e.Amount),
            //         QuantitySold = d.Sum(c => c.Quantity),
            //         PercentageSales = d.Sum(e => e.Amount),
            //         //ItemAmount = itemClass.Sum(c => c.Amount),
            //         ItemQuantity = items.Sum(c => c.Quantity),

            //     }).ToList();
                
            //     itemClassReportDto.Items = classGroup;
            //     itemClassReportDto.Total = new POSSalesMixReportDto()
            //     {
            //         GrossSales = classGroup.Sum(c => c.GrossSales),
            //         QuantitySold = classGroup.Sum(c => c.QuantitySold),
            //         PercentageSales = classGroup.Sum(c => c.GrossSales),
            //         //TotalItemAmount = _itemClassGroup.Sum(c => c.Amount),
            //         ItemQuantity = classGroup.Sum(c => c.ItemQuantity),
            //     };
               

                

            //     itemClassReportList.Add(itemClassReportDto);

            // }

            var toReturnItemSalesReportDto =  new ToReturnPOSItemSalesReportDto()
            {
    
                ItemClass = itemClassReportList.ToList(),
                Total = new POSSalesMixReportDto()
                {
                    Items = itemClassGroup.ToString(),
                    GrossSales = itemClassReportList.Sum(c => c.Total.GrossSales),
                    QuantitySold = itemClassReportList.Sum(c => c.Total.QuantitySold),
                }
            };


            return new ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>()
            {
                Data = new ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>()
                {
                    Result = toReturnItemSalesReportDto,
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>> OldSalesMixReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var items = _repositoryManager.ItemOrder.GetItems(true);

            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.Item != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => c.IsActive == true)
               .Where(c => c.Amount > 0)
               .ToList();

            if (_itemClassGroup.Count <= 0)
            {
                return new ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NotFound
                };
            }


            var itemClassGroup = _itemClassGroup.GroupBy(c => new
            {
                ItemClass = c.Item.ItemClass
            });

            var itemClassReportList = new List<POSItemClassSalesReportDto>();
            foreach (var itemClass in itemClassGroup)
            {
                var itemClassReportDto = new POSItemClassSalesReportDto();
                itemClassReportDto.ItemClass = itemClass.Key.ItemClass.Name;

                var itmAmt = itemClass.Sum(c => c.Amount) / 100;
                var totalItm = _itemClassGroup.Sum(c => c.Amount) / 100 ;
             
                var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new POSSalesMixReportDto()
                {
                    Items = d.Key.Name,
                    GrossSales = d.Sum(e => e.Amount),
                    QuantitySold = d.Sum(c => c.Quantity),
                    PercentageSales = d.Sum(e => e.Amount) / itmAmt,
                    //ItemAmount = itemClass.Sum(c => c.Amount),
                    ItemQuantity = items.Sum(c => c.Quantity),

                }).ToList();
                
                itemClassReportDto.Items = classGroup;
                itemClassReportDto.Total = new POSSalesMixReportDto()
                {
                    GrossSales = classGroup.Sum(c => c.GrossSales),
                    QuantitySold = classGroup.Sum(c => c.QuantitySold),
                    PercentageSales = classGroup.Sum(c => c.GrossSales) / totalItm,
                    //TotalItemAmount = _itemClassGroup.Sum(c => c.Amount),
                    ItemQuantity = classGroup.Sum(c => c.ItemQuantity),
                };
               

                

                itemClassReportList.Add(itemClassReportDto);

            }

            var toReturnItemSalesReportDto =  new ToReturnPOSItemSalesReportDto()
            {
    
                ItemClass = itemClassReportList,
                Total = new POSSalesMixReportDto()
                {
                    Items = itemClassGroup.ToString(),
                    GrossSales = itemClassReportList.Sum(c => c.Total.GrossSales),
                    QuantitySold = itemClassReportList.Sum(c => c.Total.QuantitySold),
                }
            };


            return new ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>()
            {
                Data = new ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>()
                {
                    Result = toReturnItemSalesReportDto,
                    ParamFilter = new ItemReportFilterDto()
                    {
                        RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                        RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                        DateFrom = dateFrom,
                        DateTo = dateTo
                    }
                },
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<List<DiscountReportDto>>> DiscountsReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<List<DiscountReportDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<DiscountReportDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                .Where(c => c.IsDiscounted == true)
                .Where(c => c.IsPaid == true)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo);
            //.Where(c => c.DateCreated.Hour >= dateFrom.Hour && c.DateCreated.Hour <= dateTo.Hour);

            var reports = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                //.Where(c => c.IsDiscounted == true)
                .Where(c => c.IsPaid == true)
                //.Where(c => c.HasRefunds == false)
                //.Where(c => c.HasBeenRefunded == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo);

            //decimal taxAmount = 0;

            // foreach (var tax in orders.Select(c => c.Taxes))
            // {
            //     taxAmount += Convert.ToDecimal(tax.Select(c => c.Tax.Amount / 100));  
            // }

            if (orders.Count() <= 0)
            {
                return new ServiceResponseModel<List<DiscountReportDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }


            var resultSet = orders.Select(c => new DiscountReportDto()
            {
                Code = c.Code.Code,
                StaffName = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                DiscountType = c.Code.DiscountType,
                DiscountPercentage = c.Code.Value,
                DiscountValue = c.Code.Amount,
                DiscountAmount = c.DiscountAmount,
                CheckNumber = c.Slug,
                ChecksDiscounted = orders.Count(),
                GrossSales = c.TotalAmount,
                Authorizer = c.VoidedBy.FirstName + " " + c.VoidedBy.LastName,
                RevCenter = c.RevenueCenter.Name,
                DateUsed = c.DateCreated,
                UseCount = c.Code.LimitCount,
                Items = c.Items.Select(c => new GetReportItemOrderDto()
                    {
                        Id = c.Id,
                        ItemId = c.ItemId,
                        ItemPackageId = c.ItemPackageId,
                        ItemParentId = c.ItemParentId,
                        ItemRecipeId = c.ItemRecipeId,
                        ItemPreparationAreaId = c.ItemPreparationAreaId,
                        ItemStatus = c.ItemStatus.ToString(),
                        OrderId = c.OrderId,
                        Quantity = c.Quantity,
                        Amount = c.Amount,
                        Name = c.Name
                    }).ToList(),
                //AverageCheckBeforeDiscount = reports.Sum(c => c.TotalAmount - (c.Charges.Sum(c => c.Amount))) / reports.Count(),
                //AverageDepthOfDiscount = c.DiscountAmount * reports.Sum(c => c.TotalAmount - (c.Charges.Sum(c => c.Amount) - taxAmount) / 100)

            });

            return new ServiceResponseModel<List<DiscountReportDto>>()
            {
                Data = resultSet.OrderByDescending(c => c.StaffName).ToList(),
                //Message = orders.Message,
                //Status = respo
            };
        }

        public async Task<ServiceResponseModel<List<ItemDiscountReportDto>>> ItemDiscountsReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<List<ItemDiscountReportDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<ItemDiscountReportDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            // var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
            //     .Where(c => c.IsDiscounted == true)
            //     .Where(c => c.IsPaid == true)
            //     .Where(c => c.HasRefunds == false)
            //     .Where(c => c.HasBeenRefunded == false)
            //     .Where(c => c.IsRefundOrder == false)
            //     .Where(c => string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId)
            //     .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo);
            //.Where(c => c.DateCreated.Hour >= dateFrom.Hour && c.DateCreated.Hour <= dateTo.Hour);

            var orders = _repositoryManager.ItemOrder.ListItems(true)
            .Where(c => c.IsDiscounted == true)
            .Where(c => c.Order.IsPaid == true)
            .Where(c => c.Order.IsVoid == false)
            .Where(c => c.Order.HasRefunds == false)
            .Where(c => c.Order.HasBeenRefunded == false)
            .Where(c => c.Order.IsRefundOrder == false)
            .Where(c => string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo);


            var reports = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                //.Where(c => c.IsDiscounted == true)
                .Where(c => c.IsPaid == true)
                //.Where(c => c.HasRefunds == false)
                //.Where(c => c.HasBeenRefunded == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo);

            //decimal taxAmount = 0;

            // foreach (var tax in orders.Select(c => c.Taxes))
            // {
            //     taxAmount += Convert.ToDecimal(tax.Select(c => c.Tax.Amount / 100));  
            // }

            if (orders.Count() <= 0)
            {
                return new ServiceResponseModel<List<ItemDiscountReportDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }


            var resultSet = orders.Select(c => new ItemDiscountReportDto()
            {
                Code = c.Code.Code,
                //StaffName = c.Order.CreatedBy.FirstName + " " + c.Order.CreatedBy.LastName,
                DiscountType = c.Code.DiscountType,
                DiscountPercentage = c.Code.Value,
                DiscountValue = c.Code.Amount,
                DiscountAmount = c.DiscountAmount,
                CheckNumber = c.Order.Slug,
                ChecksDiscounted = orders.Count(),
                GrossSales = c.Amount,
                // //Authorizer = c.Order.VoidedBy.FirstName + " " + c.Order.VoidedBy.LastName,
                RevCenter = c.Order.RevenueCenter.Name,
                DateUsed = c.DateCreated,
                UseCount = c.Code.LimitCount,
                ItemId = c.ItemId,
                ItemPackageId = c.ItemPackageId,
                ItemParentId = c.ItemParentId,
                ItemPreparationAreaId = c.ItemPreparationAreaId,
                Quantity = c.Quantity,
                Name = c.Name
                //Items = c.Order.Items.Select(c => new GetDiscountReportItemOrderDto()
                //{
                //    Id = c.Id,
                //    ItemId = c.ItemId,
                //    ItemPackageId = c.ItemPackageId,
                //    ItemParentId = c.ItemParentId,
                //    ItemRecipeId = c.ItemRecipeId,
                //    ItemPreparationAreaId = c.ItemPreparationAreaId,
                //    ItemStatus = c.ItemStatus.ToString(),
                //    OrderId = c.OrderId,
                //    Quantity = c.Quantity,
                //    Amount = c.Amount,
                //    Name = c.Name,

                //}).ToList(),
                //AverageCheckBeforeDiscount = reports.Sum(c => c.TotalAmount - (c.Charges.Sum(c => c.Amount))) / reports.Count(),
                //AverageDepthOfDiscount = c.DiscountAmount * reports.Sum(c => c.TotalAmount - (c.Charges.Sum(c => c.Amount) - taxAmount) / 100)

            });

            return new ServiceResponseModel<List<ItemDiscountReportDto>>()
            {
                Data = resultSet.OrderBy(c => c.CheckNumber).ToList(),
                //Message = orders.Message,
                //Status = respo
            };
        }


        public async Task<ServiceResponseModel<List<ChannelReportDto>>> ChannelReport(string restaurantId, string revenueCenterId, string channelId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<ChannelReportDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<ChannelReportDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Where(c => c.IsPaid == true)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.IsVoid == false)
                .Where(c => c.CustomChannels.Any(c => c.CustomChannelId == channelId))
                .Where(c => c.DateCreated.Date >= dateFrom.Date && c.DateCreated.Date <= dateTo.Date);

            if (orders.Count() <= 0)
            {
                return new ServiceResponseModel<List<ChannelReportDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }

            var orderChannels = _repositoryManager.ChannelRevenueCenter.GetChannels(trackChanges)
            .Where(c => c.RevenueCenterId == revenueCenterId)
            .FirstOrDefault(c => c.CustomChannelId == channelId);

            if (orderChannels is null)
            {
                return new ServiceResponseModel<List<ChannelReportDto>>()
                {
                    Message = $"Kindly Add This Channel to Rev Center {revenueCenter.Data.Name}",
                    Status = ResponseStatus.NoContent
                };
            }

           

            decimal chanAm = orderChannels.Percentage / 100;
  


            var resultSet = orders.Select(c => new ChannelReportDto()
            {
                Name = orderChannels.CustomChannel.Name,
                RevCenterId = c.RevenueCenterId,
                RevCenter = revenueCenter.Data.Name,
                Amount = c.TotalAmount,
                ChannelAmount = c.TotalAmount * chanAm,
                ItemsSold = c.Items.Select(c => new GetReportItemOrderDto()
                    {
                        Id = c.Id,
                        ItemId = c.ItemId,
                        ItemPackageId = c.ItemPackageId,
                        ItemParentId = c.ItemParentId,
                        ItemRecipeId = c.ItemRecipeId,
                        ItemPreparationAreaId = c.ItemPreparationAreaId,
                        ItemStatus = c.ItemStatus.ToString(),
                        OrderId = c.OrderId,
                        Quantity = c.Quantity,
                        Amount = c.Amount,
                        Name = c.Name
                    }).ToList(),

            });

            return new ServiceResponseModel<List<ChannelReportDto>>()
            {
                Data = resultSet.OrderByDescending(c => c.RevCenterId).ToList(),

            };
        }

        public async Task<ServiceResponseModel<OperationsReportDto>> OperationReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<OperationsReportDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<OperationsReportDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                //.Where(c => c.IsDiscounted == true)
                //.Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => c.IsPaid == true)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
                .Where(c => c.HasRefunds == false);

            if ( orders is null)
            {
                return new ServiceResponseModel<OperationsReportDto>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }
            //var itemAmount = Convert.ToDecimal(orders.Select(c => c.Items.Sum(c => c.Amount))) ;

            var resultSet = orders.Select(c => new OperationsReportDto()
            {
                NetSales = orders.Sum(c => c.TotalAmount),
                GrossSales = orders.Sum(c => c.TotalAmount),
                AverageGuests = orders.Sum(c => c.GuestCount) / orders.Count() ,
                ChecksAverageSpend = orders.Sum(c => c.TotalAmount) / orders.Count(),
                TableTurnsPerSpend = orders.Sum(c => c.TotalAmount) - c.Items.Sum(c => c.Amount),

            });

            return new ServiceResponseModel<OperationsReportDto>()
            {
                Data = new OperationsReportDto()
                {
                    NetSales = orders.Sum(c => c.TotalAmount),
                    GrossSales = orders.Sum(c => c.TotalAmount),
                    AverageGuests = orders.Sum(c => c.GuestCount) / orders.Count() ,
                    ChecksAverageSpend = orders.Sum(c => c.TotalAmount) / orders.Count(),
                    TableTurnsPerSpend = orders.Sum(c => c.TotalAmount),
                    Voids = orders.Where(c => c.IsVoid == true).Count(),
                    Returns = orders.Select(c => c.Items.Where(c => c.ItemStatus == ItemStatus.Rejected)).Count(),
                    Discounts = orders.Where(c => c.IsDiscounted == true).Count(),

                }
                //Message = orders.Message,
                //Status = respo
            };
        }

        public async Task<ServiceResponseModel<List<ProcurementReportDto>>> ProcurementReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<ProcurementReportDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<ProcurementReportDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var items = _repositoryManager.Item.ListItems(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.DateCreated.Date >= dateFrom.Date && c.DateCreated.Date <= dateTo.Date);

            if (items is null)
            {
                return new ServiceResponseModel<List<ProcurementReportDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }

             var resultSet = items.Select(c => new ProcurementReportDto()
                {
                    CostPrice = c.CostPrice,
                    Item = c.Name,
                    ItemId = c.Id,
                    DateCreated = c.DateCreated

                });


            return new ServiceResponseModel<List<ProcurementReportDto>>()
            {
                Data = resultSet.OrderByDescending(c => c.DateCreated).ToList()
            };
        }


        public async Task<ServiceResponseModel<List<VendorPaymentReportDto>>> VendorPaymentReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<VendorPaymentReportDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<VendorPaymentReportDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var items = _repositoryManager.PurchaseReceipt.ListAllPurchaseReceipt(trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.Status == StockReceiptStatus.Completed.ToString())
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.DateCreated.Date >= dateFrom.Date && c.DateCreated.Date <= dateTo.Date);

            if (items is null)
            {
                return new ServiceResponseModel<List<VendorPaymentReportDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }
            foreach(var item in items )
            {
            
            }
            //var group = items.GroupBy(c => c.)

             var resultSet = items.Select(c => new VendorPaymentReportDto()
                {
                    // CostPrice = c.,
                    // Item = c.Name,
                    ItemId = c.Id,
                    DateCreated = c.DateCreated

                });


            return new ServiceResponseModel<List<VendorPaymentReportDto>>()
            {
                Data = resultSet.OrderByDescending(c => c.DateCreated).ToList()
            };
        }

        public async Task<ServiceResponseModel<List<GetRefundDto>>> RefundReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetRefundDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<List<GetRefundDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var orders = _repositoryManager.RefundLog.ListAllRefundLog(trackChanges)
                .Include(c => c.Order)
                .Include(c => c.RefundedByUser)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.DateCreated.Date >= dateFrom.Date && c.DateCreated.Date <= dateTo.Date)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId));

            if (orders is null)
            {
                return new ServiceResponseModel<List<GetRefundDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }

             var resultSet = orders.Select(c => new GetRefundDto()
                {
                    OrderId = c.OrderId,
                    RestaurantId = c.RestaurantId,
                    Restaurant = c.Restaurant.Name,
                    RefundedByUserId = c.RefundedByUserId,
                    RefundedByUser = c.RefundedByUser.FirstName + " " + c.RefundedByUser.LastName,
                    Amount = c.Amount,
                    Reason = c.Reason,
                    DateCreated = c.DateCreated,
                    OrderDate = c.OrderDate,
                    

                });


            return new ServiceResponseModel<List<GetRefundDto>>()
            {
                Data = resultSet.OrderByDescending(c => c.DateCreated).ToList()
            };
        }

        public async Task<ServiceResponseModel<List<ZenbedRevenueDto>>> ZenbedRevenue(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<ZenbedRevenueDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<List<ZenbedRevenueDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.DateCreated.Date >= model.DateFrom && c.DateCreated.Date <= model.DateTo)
                .Where(c => c.PaymentChannels.Any(c => c.Channel == Channel.RoomCheck.ToString()))
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId));

            if (orders is null)
            {
                return new ServiceResponseModel<List<ZenbedRevenueDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }

             var resultSet = orders.Select(c => new ZenbedRevenueDto()
                {
                    OrderId = c.Id,
                    Slug = c.Slug,
                    FoodItems = c.Items.Select(c => new GetReportItemOrderDto()
                    {
                        Id = c.Id,
                        ItemId = c.ItemId,
                        ItemPackageId = c.ItemPackageId,
                        ItemParentId = c.ItemParentId,
                        ItemRecipeId = c.ItemRecipeId,
                        ItemPreparationAreaId = c.ItemPreparationAreaId,
                        ItemStatus = c.ItemStatus.ToString(),
                        OrderId = c.OrderId,
                        Quantity = c.Quantity,
                        Amount = c.Amount,
                        Name = c.Name
                    }).ToList(),
                    DateCreated = c.DateCreated,
                    Revenue = c.TotalAmount,
                    

                });


            return new ServiceResponseModel<List<ZenbedRevenueDto>>()
            {
                Data = resultSet.OrderByDescending(c => c.DateCreated).ToList()
            };
        }


        public async Task<ServiceResponseModel<List<ZenbedRevenueDto>>> VendorRevenue(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<ZenbedRevenueDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<List<ZenbedRevenueDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.IsPaid == true)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CreatedBy)
                //.Where(c => c.PaymentChannels.Any(c => c.Channel == Channel.RoomCheck.ToString()))
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId));

            if (orders is null)
            {
                return new ServiceResponseModel<List<ZenbedRevenueDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }

             var resultSet = orders.Select(c => new ZenbedRevenueDto()
                {
                    OrderId = c.Id,
                    Staff = c.CreatedBy.FirstName + " " + c.CreatedBy.LastName,
                    Slug = c.Slug,
                    RevenueCenter = c.RevenueCenter.Name,
                    Tip = c.Tip,
                    FoodItems = c.Items.Select(c => new GetReportItemOrderDto()
                    {
                        Id = c.Id,
                        ItemId = c.ItemId,
                        ItemPackageId = c.ItemPackageId,
                        ItemParentId = c.ItemParentId,
                        ItemRecipeId = c.ItemRecipeId,
                        ItemPreparationAreaId = c.ItemPreparationAreaId,
                        ItemStatus = c.ItemStatus.ToString(),
                        OrderId = c.OrderId,
                        Quantity = c.Quantity,
                        Amount = c.Amount,
                        Name = c.Name
                    }).ToList(),
                    PaymentChannels = c.PaymentChannels.Select(c => new GetReportChannelsDto()
                    {
                        Id = c.Id,
                        Channel = c.Channel,
                        OrderId = c.OrderId,
                        AmountPaid = c.AmountPaid,
                        RestaurantId = c.RestaurantId

                    }).ToList(),
                    CustomChannels = c.CustomChannels.Select(c => new GetReportCustomChannelsDto()
                    {
                        Name = c.Name,
                        OrderId = c.OrderId,
                        Amount = c.Amount,

                    }).ToList(),
                    DateCreated = c.DateCreated,
                    Revenue = c.TotalAmount,
                    TiplessRevenue = c.TotalAmount - c.Tip,
                    AverageSpent =  orders.Sum(c => c.TotalAmount) / orders.Count(),
                    NoOfChecks = orders.Count(), 
                    

                });


            return new ServiceResponseModel<List<ZenbedRevenueDto>>()
            {
                Data = resultSet.OrderByDescending(c => c.DateCreated).ToList()
            };
        }

        public async Task<ServiceResponseModel<ReportResult<ToReturnDashboardRevenueReportDto, ItemChannelFilterDto>>> DashboardRevenueReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnDashboardRevenueReportDto, ItemChannelFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnDashboardRevenueReportDto, ItemChannelFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }



                var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                .Where(c => c.IsActive == true)
                .Where(c => c.IsPaid == true)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.DateCreated >= c.Restaurant.StartTime && c.DateCreated <= c.Restaurant.EndTime)
                .Include(c => c.RevenueCenter)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .ToList();

            var revGroup = orders.GroupBy(c => new
            {
                RevCenter = c.RevenueCenter,
            });
            


            var chanReportList = new List<DashboardRevenueReportDto>();
           
            foreach (var channel in revGroup)
            {
                var reportDto = new DashboardRevenueReportDto();
                reportDto.RevCenter = channel.Key.RevCenter.Name;

                var chanGroup = channel.GroupBy(c => c.RevenueCenter).Select(d => new DashboardRevenueDto()
                {
                    RevenueCenter = d.Key.Name,
                    Revenue = d.Sum(c => c.TotalAmount),
                    

                }).ToList();

                reportDto.Sales = chanGroup;

                reportDto.SalesTotal = new DashboardRevenueDto()
                {
                    Revenue = chanGroup.Sum(c => c.Revenue),
                   

                };

                chanReportList.Add(reportDto);

            }

            var toReturnItemReportDto =  new ToReturnDashboardRevenueReportDto()
            {
                Report = chanReportList,
                Total = new DashboardRevenueDto ()
                {
                    Revenue = chanReportList.Sum(c => c.SalesTotal.Revenue)
                },
            };
                
                return new ServiceResponseModel<ReportResult<ToReturnDashboardRevenueReportDto, ItemChannelFilterDto>>()
                {
                    Data = new ReportResult<ToReturnDashboardRevenueReportDto, ItemChannelFilterDto>()
                    {
                        Result = toReturnItemReportDto,
                        ParamFilter = new ItemChannelFilterDto()
                        {
                            RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
                            RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
                            DateFrom = dateFrom,
                            DateTo = dateTo
                        }
                    },
                    Status = ResponseStatus.Success
                };


            
        }

        public async Task<ServiceResponseModel<List<POSReport>>> POSReport(DateFilter model, string staffId, string revenueCenterId)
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

            var orders = _repositoryManager.Order.POSReport(model, staffId, revenueCenterId, false);

            var resultSet = orders.Select(c => new POSReport()
            {
                CashSales = c.PaymentChannels.Where(c => c.Channel == Channel.Cash.ToString()).Sum((c => c.AmountPaid)),
                CardSales = c.PaymentChannels.Where(c => c.Channel == Channel.Card.ToString()).Sum((c => c.AmountPaid)),
                TransferSales = c.PaymentChannels.Where(c => c.Channel == Channel.Transfer.ToString()).Sum((c => c.AmountPaid)),
                TableNumber = c.Table.TableNumber,
                CashPayment = c.PaymentChannels.Where(c => c.Channel == Channel.Cash.ToString()).First().AmountPaid,
                CardPayment = c.PaymentChannels.Where(c => c.Channel == Channel.Card.ToString()).First().AmountPaid,
                TransferPayment = c.PaymentChannels.Where(c => c.Channel == Channel.Transfer.ToString()).First().AmountPaid,

            }).ToList();
               

            return new ServiceResponseModel<List<POSReport>> ()
            {
                Data = resultSet,

            };
        }

        public async Task<string> GenerateReportView(ReportType reportType, bool sendEmpty, ReportFileFormat reportFileFormat, string restaurantId, DateTime dateFrom, DateTime dateTo,  bool trackChanges,string revenueCenterId = null)
        {
            switch (reportType)
            {
                case ReportType.SalesByItem:
                var byItem = await SalesByItemReport(restaurantId, revenueCenterId, dateFrom, dateTo, dateFrom, dateTo, trackChanges);
                    
                    if (!sendEmpty && byItem.Data is null) 
                    {
                        return null;
                    }
                
                var viewModel = new SalesByItemModel(byItem.Data);
                var htmlView = await _razorView.GetHTMLFromView("SalesByItem.cshtml", viewModel);
                return await _razorView.GenerateFile(reportFileFormat, htmlView, $"SalesByItemReport_{restaurantId}_{DateTime.UtcNow.ToString("yyyymmddhhmmss")}");
                default:
                break;
                
            }

            return null;
        }
    }
}
