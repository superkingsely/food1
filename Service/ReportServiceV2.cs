using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Entities.ViewModel;
using jsreport.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Entities.DatabaseModels.ShiftReport;

namespace Service
{
    public class ReportServiceV2 : IReportServiceV2
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IRazorViewService _razorView;
        private readonly IMapper mapper;

        public ReportServiceV2(IRepositoryManager repositoryManager, IRazorViewService razorView, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _razorView = razorView;
            this.mapper = mapper;
        }

        // public async Task<ServiceResponseModel<ReportResult<ToReturnWasteDto, ItemReportFilterDto>>> Wasteeport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        // {
        //     var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
        //     if (existingRestaurant.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<ReportResult<ToReturnWasteDto, ItemReportFilterDto>>()
        //         {
        //             Message = "Restaurant Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     var revenueCenter = new RevenueCenter();
        //     var prim = new StoreLocation();
        //     if (!string.IsNullOrEmpty(revenueCenterId))
        //     {
        //         var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
        //         if (existingRevenueCenter.Status == ResponseStatus.NotFound)
        //         {
        //             return new ServiceResponseModel<ReportResult<ToReturnWasteDto, ItemReportFilterDto>>()
        //             {
        //                 Message = "RevenueCenter Does Not Exist",
        //                 Status = ResponseStatus.NotFound
        //             };
        //         }

        //         revenueCenter = existingRevenueCenter.Data;

        //         var primF = await _repositoryManager.StoreLocation.ListStoreLocation(false)
        //         .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

        //         if (primF is null)
        //         {
        //             return new ServiceResponseModel<ReportResult<ToReturnWasteDto, ItemReportFilterDto>>()
        //             {
        //                 Message = "RevenueCenter Does not have a primary Store Location",
        //                 Status = ResponseStatus.NotFound
        //             };
        //         }

        //         prim = primF;
        //     }


        //     var foodCosts =  _repositoryManager.ShiftReport.ListAllShiftReport(true)
        //     .Where(c => c.RestaurantId == restaurantId)
        //     .Where(c => (string.IsNullOrEmpty(revenueCenterId) ||  c.StoreLocationId == prim.Id))
        //     .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
        //     .ToList();

        //     if (foodCosts.Count() < 1)
        //     {
        //         return new ServiceResponseModel<ReportResult<ToReturnWasteDto, ItemReportFilterDto>>()
        //         {
        //             Message = "Report is empty",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     var stockGroup = foodCosts.GroupBy(c => new 
        //     {
        //         Location = c.StoreLocation, 
        //         Item = c.Item
        //     });


        //     var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
        //     .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
        //     .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
        //     .Where(c => c.IsPaid == true);


        //     decimal taxes = 0;
        //     decimal taxSum = 0;

        //     if(existingRestaurant.Data.TaxExclusive == false)
        //         {

        //             var toAdd = await _repositoryManager.Tax.GetAllTax(existingRestaurant.Data.Id, trackChanges);

        //             foreach(var tax in toAdd.Data.Where(c => c.IsActive == true))
        //             {
        //                 taxSum += tax.Amount; 
        //             }


        //             // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
        //             taxes += taxSum / (taxSum + 100) * reports.Sum(c => c.TotalAmount);


        //         }
        //         else
        //         {

        //             foreach (var order in reports)
        //             {

        //                 foreach (var tax in order.Taxes)
        //                 {
        //                     taxes += tax.Tax.Amount;

        //                 }

        //             }

        //         }


        //     var itemClassReportList = new List<RepWasteReportDto>();
        //         foreach (var itemClass in stockGroup)
        //         {
        //             var itemClassReportDto = new RepWasteReportDto();
        //             itemClassReportDto.Item = itemClass.Key.Item.Name;
        //             itemClassReportDto.StoreLocation = itemClass.Key.Location.Name;

        //             var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new WasteReportDto()
        //             {

        //                     Item = d.First().Item.Name,
        //                     UOM = d.First().UnitOfMeasurement.Name,
        //                     Quantity = d.Sum(c => c.Waste),
        //                     UnitCost = d.First().Item.CostPrice,
        //                     // ShiftMember = ,
        //                     // ShiftManager = ,



        //             }).ToList();

        //             itemClassReportDto.Items = classGroup;
        //             itemClassReportDto.ReportTotal = new WasteReportDto()
        //             {

        //                     UOM = classGroup.First().UOM,
        //                     Item = classGroup.First().Item,
        //                     Quantity = classGroup.Sum(c => c.Quantity),
        //                     UnitCost = classGroup.First().UnitCost,
        //                     TotalAmount = (decimal)classGroup.Sum(c => c.Quantity) * classGroup.First().UnitCost,


        //             };

        //             itemClassReportList.Add(itemClassReportDto);

        //         }

        //         var toReturnItemReportDto =  new ToReturnWasteDto()
        //         {

        //             Item = itemClassReportList,

        //         };

        //         return new ServiceResponseModel<ReportResult<ToReturnWasteDto, ItemReportFilterDto>>()
        //         {
        //             Data = new ReportResult<ToReturnWasteDto, ItemReportFilterDto>()
        //             {
        //                 Result = toReturnItemReportDto,
        //                 ParamFilter = new ItemReportFilterDto()
        //                 {
        //                     RevenueCenterId = revenueCenterId != null ? revenueCenter.Name : "All",
        //                     RestaurantId = restaurantId != null ? existingRestaurant.Data.Name : "All",
        //                     DateFrom = dateFrom,
        //                     DateTo = dateTo,
        //                     TimeFrom = dateFrom,
        //                     TimeTo = dateTo
        //                 }
        //             },
        //             Status = ResponseStatus.Success
        //         };


        //     //}



        // }

        public async Task<ServiceResponseModel<ReportResult<List<WasteReportDto>, ItemReportFilterDto>>> WasteReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<List<WasteReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            var prim = new StoreLocation();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<List<WasteReportDto>, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;

                var primF = await _repositoryManager.StoreLocation.ListStoreLocation(false)
                .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

                if (primF is null)
                {
                    return new ServiceResponseModel<ReportResult<List<WasteReportDto>, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does not have a primary Store Location",
                        Status = ResponseStatus.NotFound
                    };
                }

                prim = primF;
            }


            var _reports = _repositoryManager.ShiftReport.ListAllShiftReport(true)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.StoreLocationId == prim.Id))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.Status == ShiftStatus.Approved.ToString())
            .Where(c => c.Waste > 0)
            .ToList();

            if (_reports.Count <= 0)
            {
                return new ServiceResponseModel<ReportResult<List<WasteReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            decimal taxes = 0;
            decimal taxSum = 0;

            var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.IsPaid == true);

            if (!reports.Any())
            {
                return new ServiceResponseModel<ReportResult<List<WasteReportDto>, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            var count = reports.Count();

            if (existingRestaurant.Data.TaxExclusive == false)
            {

                var toAdd = await _repositoryManager.Tax.GetAllTax(existingRestaurant.Data.Id, trackChanges);

                foreach (var tax in toAdd.Data.Where(c => c.IsActive == true))
                {
                    taxSum += tax.Amount;
                }


                // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                taxes += taxSum / (taxSum + 100) * reports.Sum(c => c.TotalAmount);


            }
            else
            {

                foreach (var order in reports)
                {

                    foreach (var tax in order.Taxes)
                    {
                        taxes += tax.Tax.Amount;

                    }

                }

            }


            var resultSet = _reports.Select(c => new WasteReportDto()
            {
                Item = c.Item.Name,
                UOM = c.UnitOfMeasurement.Name,
                Quantity = c.Waste,
                UnitCost = c.Item.CostPrice,
                TotalAmount = (decimal)c.Waste * c.Item.CostPrice,
                ShiftMember = c.Staff.FirstName + ' ' + c.Staff.LastName,
                ShiftManager = c.ApprovedBy != null ? c.ApprovedBy.FirstName + ' ' + c.ApprovedBy.LastName : null,
                WastePercentage = (decimal)_reports.Sum(c => c.Waste) / (reports.Sum(c => c.TotalAmount) - taxes) * 100,
            });


            return new ServiceResponseModel<ReportResult<List<WasteReportDto>, ItemReportFilterDto>>()
            {
                Data = new ReportResult<List<WasteReportDto>, ItemReportFilterDto>()
                {
                    Result = resultSet.OrderByDescending(c => c.Item).ToList(),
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

        public async Task<ServiceResponseModel<ReportResult<ToReturnFoodCostDto, ItemReportFilterDto>>> FoodCostReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnFoodCostDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            var prim = new StoreLocation();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnFoodCostDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;

                var primF = await _repositoryManager.StoreLocation.ListStoreLocation(false)
                .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

                if (primF is null)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnFoodCostDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does not have a primary Store Location",
                        Status = ResponseStatus.NotFound
                    };
                }

                prim = primF;
            }


            var foodCosts = _repositoryManager.FoodCost.ListAllFoodCost(true)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.StoreLocationId == prim.Id))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .ToList();

            if (foodCosts.Count() < 1)
            {
                return new ServiceResponseModel<ReportResult<ToReturnFoodCostDto, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NotFound
                };
            }

            var stockGroup = foodCosts.GroupBy(c => new
            {
                Location = c.StoreLocation,
                Item = c.Item,
                ItemId = c.ItemId
            });


            var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.IsPaid == true)
            .ToList();




            decimal taxes = 0;
            decimal taxSum = 0;


            if (existingRestaurant.Data.TaxExclusive == false)
            {

                var toAdd = await _repositoryManager.Tax.GetAllTax(existingRestaurant.Data.Id, trackChanges);

                foreach (var tax in toAdd.Data.Where(c => c.IsActive == true))
                {
                    taxSum += tax.Amount;
                }


                // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                taxes += taxSum / (taxSum + 100); //* reports.Sum(c => c.TotalAmount);


            }
            else
            {

                foreach (var order in reports)
                {

                    foreach (var tax in order.Taxes)
                    {
                        taxes += tax.Tax.Amount;

                    }

                }

            }



            var itemClassReportList = new List<ReportFoodCostDto>();
            foreach (var itemClass in stockGroup)
            {
                double recQty = 0;
                //double itemTax = 0;

                var itemClassReportDto = new ReportFoodCostDto();
                itemClassReportDto.Item = itemClass.Key.Item.Name;
                itemClassReportDto.StoreLocation = itemClass.Key.Location.Name;

                var itemStock = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                    .FirstOrDefaultAsync(c => c.StoreLocationId == prim.Id && c.ItemId == itemClass.Key.ItemId);

                var recipeQty = _repositoryManager.DeductionLog.ListAllDeductionLog(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.StoreLocationId == prim.Id))
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
                .Where(c => c.ItemId == itemClass.Key.ItemId)
                .Where(c => c.Reason == "Deduction From Sale")
                .ToList();

                foreach (var ded in recipeQty)
                {
                    recQty += ded.QuantityDeducted;
                }

                var classGroup = itemClass.GroupBy(c => c.Item).Select(d => new FoodCostDto()
                {

                    ItemId = d.First().ItemId,
                    Item = d.First().Item.Name,
                    StoreLocationId = d.First().StoreLocationId,
                    UnitOfMeasurementId = d.First().UnitOfMeasurementId,
                    CostItem = d.First().ActualCost,
                    TransferIn = d.Sum(c => c.TransferIn),
                    TransferOut = d.Sum(c => c.TransferOut),
                    QuantitySold = d.Sum(c => c.QuantitySold),
                    OpeningQuantity = d.First().OpeningQuantity,
                    ReceiptQuantity = d.Sum(c => c.ReceiptQuantity),
                    //ClosingExpected = d.First().OpeningQuantity + d.Sum(c => c.TransferIn) - (d.Sum(c => c.TransferOut) + d.Sum(c => c.QuantitySold)),
                    PricePerItem = d.First().PricePerItem,
                    PricePerUnit = d.First().PricePerUnit,
                    TotalAmountSold = d.Sum(c => c.TotalAmountSold),
                    ActualCost = (double)d.First().ActualCost,
                    FoodCostPercentage = d.Sum(c => c.ActualCost),
                    Waste = d.Sum(c => c.Waste),
                    StoreLocation = d.First().StoreLocation.Name,
                    UnitOfMeasurement = d.First().UnitOfMeasurement.Name,
                    DateCreated = d.First().DateCreated

                }).ToList();

                itemClassReportDto.Items = classGroup;
                itemClassReportDto.ReportTotal = new FoodCostDto()
                {
                    StoreLocationId = classGroup.First().StoreLocationId,
                    StoreLocation = classGroup.First().StoreLocation,
                    UnitOfMeasurementId = classGroup.First().UnitOfMeasurementId,
                    UnitOfMeasurement = classGroup.First().UnitOfMeasurement,
                    CostItem = (decimal)classGroup.First().ActualCost,
                    TransferIn = classGroup.Sum(c => c.TransferIn),
                    TransferOut = classGroup.Sum(c => c.TransferOut),
                    QuantitySold = classGroup.Sum(c => c.QuantitySold),
                    ReceiptQuantity = recQty,
                    OpeningQuantity = classGroup.First().OpeningQuantity * (double)classGroup.First().ActualCost,
                    ActualOpening = classGroup.First().OpeningQuantity,
                    ClosingActual = classGroup.First().OpeningQuantity + classGroup.Sum(c => c.ReceiptQuantity) + classGroup.Sum(c => c.TransferIn) - (classGroup.Sum(c => c.TransferOut) + classGroup.Sum(c => c.QuantitySold)),
                    ClosingExpected = recQty * (double)classGroup.First().ActualCost,
                    ClosingQuantity = itemStock.AvailableQuantity,
                    PricePerItem = classGroup.First().PricePerItem,
                    PricePerUnit = classGroup.First().PricePerUnit,
                    TotalAmountSold = classGroup.Sum(c => c.TotalAmountSold),
                    ActualCost = classGroup.First().ActualCost * (classGroup.First().OpeningQuantity + classGroup.Sum(c => c.ReceiptQuantity) + classGroup.Sum(c => c.TransferIn) - (classGroup.Sum(c => c.TransferOut) + classGroup.Sum(c => c.QuantitySold))),
                    //FoodCostPercentage = Math.Round((decimal)classGroup.Sum(c => c.ActualCost) / (classGroup.Sum(c => c.TotalAmountSold) * taxes), 2) * 100,
                    Waste = classGroup.Sum(c => c.Waste),
                    Item = classGroup.First().Item,
                    ItemId = classGroup.First().ItemId,

                };

                itemClassReportList.Add(itemClassReportDto);

            }

            var toReturnItemReportDto = new ToReturnFoodCostDto()
            {

                Item = itemClassReportList,
                // Total = new ReportFoodCostDto()
                // {
                //     Item = stockGroup.ToString(),
                //     i

                //     //Margin = (itemClassReportList.Sum(c => c.ReportTotal.GrossSales) * (itemClassReportList.Sum(c => c.ReportTotal.CostOfGoods) * cP)) / itemClassReportList.Sum(c => c.ReportTotal.GrossSales),

                // }
            };

            return new ServiceResponseModel<ReportResult<ToReturnFoodCostDto, ItemReportFilterDto>>()
            {
                Data = new ReportResult<ToReturnFoodCostDto, ItemReportFilterDto>()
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


        public async Task<ServiceResponseModel<ReportResult<ToReturnResFoodCostDto, ItemReportFilterDto>>> TotalFoodCostReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<ReportResult<ToReturnResFoodCostDto, ItemReportFilterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = new RevenueCenter();
            var prim = new StoreLocation();
            if (!string.IsNullOrEmpty(revenueCenterId))
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnResFoodCostDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;

                var primF = await _repositoryManager.StoreLocation.ListStoreLocation(false)
                .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

                if (primF is null)
                {
                    return new ServiceResponseModel<ReportResult<ToReturnResFoodCostDto, ItemReportFilterDto>>()
                    {
                        Message = "RevenueCenter Does not have a primary Store Location",
                        Status = ResponseStatus.NotFound
                    };
                }

                prim = primF;
            }


            var foodCosts = _repositoryManager.FoodCost.ListAllFoodCost(true)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.StoreLocationId == prim.Id))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .ToList();

            if (foodCosts.Count < 1)
            {
                return new ServiceResponseModel<ReportResult<ToReturnResFoodCostDto, ItemReportFilterDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NotFound
                };
            }

            var stockGroup = foodCosts.GroupBy(c => new
            {
                Location = c.StoreLocation,
            });


            var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.IsPaid == true);

            var recipeQty = _repositoryManager.DeductionLog.ListAllDeductionLog(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.StoreLocationId == prim.Id))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.Reason == "Deduction From Sale")
            .Include(c => c.Item)
            .ToList();

            double recQty = 0;
            decimal cost = 0;


            foreach (var ded in recipeQty)
            {
                recQty += ded.QuantityDeducted;
                cost += ded.Item.CostPrice;
            }



            decimal taxes = 0;
            decimal taxSum = 0;

            if (existingRestaurant.Data.TaxExclusive == false)
            {

                var toAdd = await _repositoryManager.Tax.GetAllTax(existingRestaurant.Data.Id, trackChanges);

                foreach (var tax in toAdd.Data.Where(c => c.IsActive == true))
                {
                    taxSum += tax.Amount;
                }


                // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                taxes += taxSum / (taxSum + 100);


            }
            else
            {

                foreach (var order in reports)
                {

                    foreach (var tax in order.Taxes)
                    {
                        taxes += tax.Tax.Amount;

                    }

                }

            }


            var itemClassReportList = new List<ResReportFoodCostDto>();
            foreach (var itemClass in stockGroup)
            {
                var itemClassReportDto = new ResReportFoodCostDto();
                //itemClassReportDto.Item = itemClass.Key.Item.Name;
                itemClassReportDto.StoreLocation = itemClass.Key.Location.Name;

                var classGroup = itemClass.GroupBy(c => c.StoreLocation).Select(d => new ResFoodCostDto()
                {
                    CostItem = d.First().ActualCost,
                    Transfers = d.Sum(c => c.TransferIn),
                    TransferOut = d.Sum(c => c.TransferOut),
                    Receipts = d.Sum(c => c.ReceiptQuantity),
                    Opening = d.First().OpeningQuantity,
                    QuantitySold = d.Sum(c => c.QuantitySold),
                    //ClosingExpected = d.First().OpeningQuantity + d.Sum(c => c.TransferIn) - (d.Sum(c => c.TransferOut) + d.Sum(c => c.QuantitySold)),
                    ActualCost = (double)d.First().ActualCost,
                    FoodCostPercentage = d.Sum(c => c.ActualCost),
                    WasteCost = d.Sum(c => c.Waste),
                    StoreLocation = d.First().StoreLocation.Name,
                    NetSales = d.Sum(c => c.TotalAmountSold)

                }).ToList();

                //itemClassReportDto.Items = classGroup;
                itemClassReportDto.ReportTotal = new ResFoodCostDto()
                {

                    StoreLocation = classGroup.First().StoreLocation,
                    Opening = (double)classGroup.Sum(c => c.Opening) * classGroup.First().ActualCost,
                    Receipts = classGroup.Sum(c => c.Transfers),
                    Transfers = classGroup.Sum(c => c.TransferOut),
                    Closing = (double)classGroup.First().Opening + classGroup.Sum(c => c.Transfers) - (classGroup.Sum(c => c.TransferOut) + classGroup.Sum(c => c.QuantitySold)),
                    ActualCost = ((double)classGroup.First().Opening + classGroup.Sum(c => c.Receipts) + classGroup.Sum(c => c.Transfers) - (classGroup.Sum(c => c.TransferOut) + classGroup.Sum(c => c.QuantitySold))) * classGroup.First().ActualCost,
                    TheoreticalCost = cost * (decimal)classGroup.Sum(c => c.QuantitySold),
                    WasteCost = (double)classGroup.First().ActualCost * classGroup.Sum(c => c.QuantitySold),
                    //FoodCostPercentage = classGroup.Sum(c => c.ActualCost) / (classGroup.Sum(c => c.NetSales) - taxes) * 100,
                    NetSales = classGroup.Sum(c => c.NetSales) * taxes,

                };

                itemClassReportList.Add(itemClassReportDto);

            }

            var toReturnItemReportDto = new ToReturnResFoodCostDto()
            {

                Item = itemClassReportList,
                // Total = new ResFoodCostDto()
                // {





                // }
            };

            return new ServiceResponseModel<ReportResult<ToReturnResFoodCostDto, ItemReportFilterDto>>()
            {
                Data = new ReportResult<ToReturnResFoodCostDto, ItemReportFilterDto>()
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



        public async Task<ServiceResponseModel<DashBoardCardDto>> DashboardCardReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<DashBoardCardDto>()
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
                return new ServiceResponseModel<DashBoardCardDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var orders = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.IsPaid == true)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo);

            var reports = _repositoryManager.Order.SalesByIndividualReport(restaurantId, trackChanges)

                .Where(c => c.IsPaid == true)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo);



            if (orders.Count() <= 0)
            {
                return new ServiceResponseModel<DashBoardCardDto>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NoContent
                };
            }


            // var resultSet = orders.Select(c => new DashBoardCardDto()
            // {
            //     GrossProfit = orders.Sum(c => c.TotalAmount),
            //     NoOfOrders = orders.Count(),
            //     SalesTotal = orders.Sum(c => c.TotalAmount),
            //     CostOfGoodsSold = 


            // });

            decimal cP = 0;
            decimal taxes = 0;
            decimal taxSum = 0;

            if (existingRestaurant.Data.TaxExclusive == false)
            {

                var toAdd = await _repositoryManager.Tax.GetAllTax(existingRestaurant.Data.Id, trackChanges);

                foreach (var tax in toAdd.Data.Where(c => c.IsActive == true))
                {
                    taxSum += tax.Amount;
                }


                // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                taxes += taxSum / (taxSum + 100) * orders.Sum(c => c.TotalAmount);


            }


            foreach (var order in orders)
            {
                foreach (var item in order.Items)
                {
                    cP += item.Price;

                }

                if (existingRestaurant.Data.TaxExclusive == true)
                {
                    foreach (var tax in order.Taxes)
                    {
                        taxes += tax.Tax.Amount;
                    }


                }

            }



            return new ServiceResponseModel<DashBoardCardDto>()
            {
                Data = new DashBoardCardDto()
                {
                    GrossProfit = orders.Sum(c => c.TotalAmount) - cP,
                    NoOfOrders = orders.Count(),
                    SalesTotal = orders.Sum(c => c.TotalAmount),
                    CostOfGoodsSold = cP,
                    NetSales = orders.Sum(c => c.TotalAmount) - taxes,
                    CostOfGoodsPercent = cP / (orders.Sum(c => c.TotalAmount) - taxes) * 100,
                }
                //Message = orders.Message,
                //Status = respo
            };
        }

        public async Task<ServiceResponseModel<SalesMetricsReportDto>> SalesMetricsReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<SalesMetricsReportDto>()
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
                    return new ServiceResponseModel<SalesMetricsReportDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revenueCenter = existingRevenueCenter.Data;
            }


            var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.IsPaid == true);
            // .Where(c => c.HasBeenRefunded == false)
            // .Where(c => c.HasRefunds == false)
            // .Where(c => c.IsRefundOrder == false);
            //.Where(c => c.Id == orderId);

            var unpaid = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => c.RevenueCenterId == revenueCenter.Id)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            .Where(c => c.IsPaid == false);

            if (reports.Count() <= 0)
            {
                return new ServiceResponseModel<SalesMetricsReportDto>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.Success
                };
            }

            decimal taxes = 0;
            decimal taxSum = 0;

            if (existingRestaurant.Data.TaxExclusive == false)
            {

                var toAdd = await _repositoryManager.Tax.GetAllTax(existingRestaurant.Data.Id, trackChanges);

                foreach (var tax in toAdd.Data.Where(c => c.IsActive == true))
                {
                    taxSum += tax.Amount;
                }


                // How Much the restaurant Pays in Taxes (Tax Inclusive Calculation)
                taxes += taxSum / (taxSum + 100) * reports.Sum(c => c.TotalAmount);


            }
            else
            {

                foreach (var order in reports)
                {

                    foreach (var tax in order.Taxes)
                    {
                        taxes += tax.Tax.Amount;

                    }

                }

            }




            return new ServiceResponseModel<SalesMetricsReportDto>()
            {
                Data = new SalesMetricsReportDto()
                {
                    NetSales = reports.Sum(c => c.TotalAmount) - taxes,
                    Tips = reports.Sum(c => c.Tip),
                    ServiceCharges = reports.Sum(c => c.Charges.Sum(c => c.Amount)),
                    TaxCollected = taxes,
                    TotalRevenue = reports.Sum(c => c.TotalAmount),
                    TotalDiscounts = reports.Where(c => c.IsDiscounted == true).Count(),
                    Deleted = 0,
                    Voids = reports.Where(c => c.IsVoid == true).Count(),
                    OutStandingChecks = unpaid.Count(),
                    ChecksPaid = reports.Count(),
                    ChecksBegun = reports.Count() + unpaid.Count(),
                    EatIn = reports.Where(c => c.ServiceType == ServiceType.EatIn.ToString()).Count(),
                    TakeOut = reports.Where(c => c.ServiceType == ServiceType.TakeOut.ToString()).Count(),
                    Delivery = reports.Where(c => c.ServiceType == ServiceType.Delivery.ToString()).Count(),

                },
                Status = ResponseStatus.Success
            };
        }

        public async Task<ServiceResponseModel<List<SynergyItemClassRevDto>>> SynergyItemClassReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            var revenueCenter = new RevenueCenter();
            if (revenueCenterId is not null)
            {
                var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
                if (existingRevenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<List<SynergyItemClassRevDto>>()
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
                return new ServiceResponseModel<List<SynergyItemClassRevDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            //var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFrom && c.DateCreated <= dateTo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null && c.ItemClass != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => c.IsActive == true)
               .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => c.Amount > 0)
               .ToList()
               .GroupBy(c => c.ItemClass);

            if (!_itemClassGroup.Any())
            {
                return new ServiceResponseModel<List<SynergyItemClassRevDto>>()
                {
                    Message = "No sales data found for this period",
                    Status = ResponseStatus.NoContent
                };
            }


            var resultSet = _itemClassGroup.Select(group => new SynergyItemClassRevDto()
            {
                ItemClass = group.Key?.Name ?? "Unknown",
                Amount = group.Sum(item => item.Amount),
                //ItemCount = group.Count()

            }).OrderByDescending(c => c.Amount)
            .ToList();

            return new ServiceResponseModel<List<SynergyItemClassRevDto>>()
            {
                Data = resultSet,
                Message = "Success",
                Status = ResponseStatus.Success

            };
        }
        
        public async Task<ServiceResponseModel<List<SynergyHubRevDto>>> SynergyHubReport(string restaurantId, DateTime dateFrom, DateTime dateTo, bool trackChanges)
        {
            // var revenueCenter = new RevenueCenter();
            // if (revenueCenterId is not null)
            // {
            //     var existingRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            //     if (existingRevenueCenter.Status == ResponseStatus.NotFound)
            //     {
            //         return new ServiceResponseModel<List<SynergyItemClassRevDto>>()
            //         {
            //             Message = "RevenueCenter Does Not Exist",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }

            //     revenueCenter = existingRevenueCenter.Data;
            // }

            var existingRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (existingRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<SynergyHubRevDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var dateFromm = dateFrom.ToUniversalTime(); 
            var dateToo = dateTo.ToUniversalTime(); 


            //var items = _repositoryManager.ItemOrder.GetItems(true);
            var _itemClassGroup = _repositoryManager.ItemOrder.GetItems(true)
            .Where(c => c.DateCreated >= dateFromm && c.DateCreated <= dateToo)
            //.Where(c => c.DateCreated.Hour >= timeFrom.Hour && c.DateCreated.Hour <= timeTo.Hour)
            .Where(c => c.Item != null && c.ItemClass != null)
               .Where(c => c.IsRefunded == false
               && c.Order.RestaurantId == restaurantId
               && c.Order.HasBeenRefunded == false)
               .Where(c => c.IsActive == true)
               //.Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.Order.RevenueCenterId == revenueCenterId))
               .Where(c => c.Amount > 0)
               .ToList();

            if (!_itemClassGroup.Any())
            {
                return new ServiceResponseModel<List<SynergyHubRevDto>>()
                {
                    Message = "No sales data found for this period",
                    Status = ResponseStatus.NoContent
                };
            }

            var itemClassGroups = _itemClassGroup
            .GroupBy(c => new { 
                //RevenueCenterId = c.Order.RevenueCenterId,
                RevenueCenterName = c.Order.RevenueCenter?.Name ?? "Unknown Revenue Center",
                //ItemClass = c.ItemClass 
            })
            //.Where(g => g.Key.ItemClass != null && !string.IsNullOrEmpty(g.Key.ItemClass.Name))
            .ToList();


            var resultSet = itemClassGroups.Select(group => 
            {
                var itemClass = group.Where(item => item.ItemClass != null && !string.IsNullOrEmpty(item.ItemClass.Name))
                .GroupBy(item => item.ItemClass)
                .ToList();

                return new SynergyHubRevDto()
                {
                    //RevCenterId = group.Key.RevenueCenterId,
                    RevCenter = group.Key.RevenueCenterName,
                    Amount = group.Sum(item => item.Amount),
                    ItemClasses = itemClass.Select(itemClassGroup => new SynergyItemClass()
                    {
                        ItemClass = itemClassGroup.Key?.Name ?? "Unknown",
                        Amount = itemClassGroup.Sum(item => item.Amount),
                
                    }).OrderByDescending(ic => ic.ItemClass).ToList()
                    //ItemClass = group.Key?.ItemClass.Name ?? "Unknown",
                    
                    //ItemCount = group.Count()

                };
                
                
            }).OrderByDescending(c => c.RevCenter) 
            .ToList();

            return new ServiceResponseModel<List<SynergyHubRevDto>>()
            {
                Data = resultSet,
                Message = "Success",
                Status = ResponseStatus.Success
                
            };
        }


    }
}
