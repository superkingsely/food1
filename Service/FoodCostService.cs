using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static Entities.DatabaseModels.FoodCost;
using static Entities.DatabaseModels.ShiftReport;

namespace Service
{
    public class FoodCostService : IFoodCostService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public FoodCostService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<List<FinalCostDto>>> GetAllFoodCosts(DateFilter model, string restaurantId, string revenueCenterId)
        { 
            if (revenueCenterId is null)
            {
                var foodCosts = await _repositoryManager.FinalCost.GetAllFinalCosts(model.DateFrom, model.DateTo, restaurantId, false);
                
                return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Data = mapper.Map<List<FinalCostDto>>(foodCosts.Data),
                    Message = foodCosts.Message,
                    Status = foodCosts.Status
                };
            
            }

            var prim = await _repositoryManager.StoreLocation.ListStoreLocation(false)
            .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

            if (prim is null)
            {
                return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Message = "RevenueCenter Does not have a primary Store Location",
                    Status = ResponseStatus.NotFound
                };
            }


            var foodCost =  await _repositoryManager.FinalCost.GetAllFinalCostsByRestaurant(model.DateFrom, model.DateTo, restaurantId, prim.Id, false);


            return new ServiceResponseModel<List<FinalCostDto>>()
            {
                Data = mapper.Map<List<FinalCostDto>>(foodCost.Data),
                Message = foodCost.Message,
                Status = foodCost.Status
            };
        }

        public async Task<ServiceResponseModel<List<FinalCostDto>>> FoodCostReport(DateFilter model, string restaurantId, string revenueCenterId,  bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
             .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

            //var prim = await _repositoryManager.ItemLocation.GetLocations(trackChanges)
            //    .FirstOrDefaultAsync(c =>  c.StoreLocation.IsPrimary == true && c.StoreLocation.RevenueCenterId == revenueCenterId);
            if (prim is null)
            {
                return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Message = "RevenueCenter Does not have a primary Store Location",
                    Status = ResponseStatus.NotFound
                };
            }

            // var unclosed =  _repositoryManager.FoodCostReport.ListAllFoodCostReport(trackChanges)
            // .Where(c => c.RestaurantId == restaurantId)
            // .Where(c => c.StoreLocationId == prim.Id)
            // .Where(c => c.Status == CostStatus.Open.ToString())
            // .ToList();

            // if(unclosed is not null)
            // {
            //     return new ServiceResponseModel<List<GetFoodCostDto>>()
            //     {
            //         Message = "You Have An Unclosed Food Cost Report",
            //         Status = ResponseStatus.NotFound
            //     };

            // }

            // var startTime = model.DateFrom + new TimeSpan(01,00,00);
            // var endTime = model.DateTo + new TimeSpan(01,00,00);

            var FoodCosts =  _repositoryManager.FoodCost.ListAllFoodCost(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.StoreLocationId == prim.Id)
            .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo)
            .ToList();

            if (FoodCosts.Count() < 1)
            {
                return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Message = "Report is empty",
                    Status = ResponseStatus.NotFound
                };
            }

            var stockGroup = FoodCosts.GroupBy(c => new 
            {
                Location = c.StoreLocation, 
                Item = c.Item,
                ItemClass = c.Item.ItemClass
            });


            var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo)
            .Where(c => c.IsPaid == true);


            decimal taxes = 0;
            decimal taxSum = 0;

            if(restaurant.Data.TaxExclusive == false)
                {
                    
                    var toAdd = await _repositoryManager.Tax.GetAllTax(restaurant.Data.Id, trackChanges);

                    foreach(var tax in toAdd.Data.Where(c => c.IsActive == true))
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



        //    var existing =  _repositoryManager.FoodCostReport.ListAllFoodCostReport(trackChanges)
        //     .Where(c => c.RestaurantId == restaurantId)
        //     .Where(c => c.StoreLocationId == prim.Id)
        //     .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo)
        //     .Where(c => c.Status == CostStatus.Open.ToString())
        //     .ToList();

            //if (existing.Count < 1)
            //{
                foreach (var shift in stockGroup)
                {
                    // var opening =  _repositoryManager.FoodCostReport.ListAllFoodCostReport(trackChanges)
                    // .Where(c => c.RestaurantId == restaurantId)
                    // .Where(c => c.StoreLocationId == prim.Id)
                    // .Where(c => c.ItemId == shift.Key.Item.Id)
                    // .Where(c => c.Status == CostStatus.Closed.ToString())
                    // .ToList();

                    // if (opening.Count < 1)
                    // {
                        var foodCost = shift.GroupBy(c => c.Item).Select(d => new FoodCostReport()
                        {
                            ShiftStart = model.DateFrom,
                            ShiftEnd = model.DateTo,
                            RestaurantId = d.Key.RestaurantId,
                            ItemId = d.Key.Id,
                            StoreLocationId = d.First().StoreLocationId,
                            UnitOfMeasurementId = d.First().UnitOfMeasurementId,
                            CostItem = d.First().ActualCost,
                            TransferIn = d.Sum(c => c.TransferIn),
                            TransferOut = d.Sum(c => c.TransferOut),
                            QuantitySold = d.Sum(c => c.QuantitySold),
                            OpeningQuantity = d.First().OpeningQuantity,
                            ClosingExpected = d.First().OpeningQuantity + d.Sum(c => c.TransferIn) - (d.Sum(c => c.TransferOut) + d.Sum(c => c.QuantitySold)),
                            PricePerItem = d.First().PricePerItem,
                            PricePerUnit = d.First().PricePerUnit,
                            TotalAmountSold = d.Sum(c => c.TotalAmountSold),
                            ActualCost = d.First().ActualCost * (decimal)d.Sum(c => c.QuantitySold),
                            FoodCostPercentage = d.Sum(c => c.ActualCost) / (d.Sum(c => c.TotalAmountSold) - taxes) * 100,
                            Status = CostStatus.Open.ToString()

                        }).ToList();

                        await _repositoryManager.FoodCostReport.AddMulti(foodCost, trackChanges);

                    // }
                    // else
                    // {
                    //     var foodCost = shift.GroupBy(c => c.Item).Select(d => new FoodCostReport()
                    //     {
                    //         ShiftStart = model.DateFrom,
                    //         ShiftEnd = model.DateTo,
                    //         RestaurantId = d.Key.RestaurantId,
                    //         ItemId = d.Key.Id,
                    //         StoreLocationId = d.First().StoreLocationId,
                    //         UnitOfMeasurementId = d.First().UnitOfMeasurementId,
                    //         CostItem = d.First().ActualCost,
                    //         TransferIn = d.Sum(c => c.TransferIn),
                    //         TransferOut = d.Sum(c => c.TransferOut),
                    //         QuantitySold = d.Sum(c => c.QuantitySold),
                    //         OpeningQuantity = opening.Last().ClosingExpected,
                    //         ClosingExpected = opening.Last().ClosingExpected + d.Sum(c => c.TransferIn) - (d.Sum(c => c.TransferOut) + d.Sum(c => c.QuantitySold)),
                    //         PricePerItem = d.First().PricePerItem,
                    //         PricePerUnit = d.First().PricePerUnit,
                    //         TotalAmountSold = d.Sum(c => c.TotalAmountSold),
                    //         ActualCost = d.First().ActualCost * (decimal)d.Sum(c => c.QuantitySold),
                    //         FoodCostPercentage = d.Sum(c => c.ActualCost) / (d.Sum(c => c.TotalAmountSold) - taxes) * 100,
                    //         Status = CostStatus.Open.ToString()

                    //     }).ToList();

                    //     await _repositoryManager.FoodCostReport.AddMulti(foodCost, trackChanges);
                    // }
                    
                }
            //}

            var finalReport = await _repositoryManager.FoodCostReport.GetAllFoodCostReportsByRestaurant(model, restaurantId, prim.Id, trackChanges);

            var finalCost = new FinalCost
            {
                RestaurantId = restaurantId,
                StoreLocationId = prim.Id,
                Status = CostStatus.Open.ToString(),
                ShiftStart = model.DateFrom,
                ShiftEnd = model.DateTo,
           
            };

            finalCost.FoodCosts = finalReport.Data;


            var create = await _repositoryManager.FinalCost.AddFinalCost(finalCost, trackChanges);
            if (create.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Message = "Failed To Generate Report",
                    Status = ResponseStatus.Failed
                };
            }

            var toReturn = await _repositoryManager.FinalCost.GetAllFinalCostsByRestaurant(model.DateFrom, model.DateTo, restaurantId, prim.Id, trackChanges);

            return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Data = mapper.Map<List<FinalCostDto>>(toReturn.Data),
                    Message = toReturn.Message,
                    Status = toReturn.Status
                };
            
        }


        public async Task<ServiceResponseModel<List<FinalCostDto>>> TotalFoodCostReport(DateFilter model, string restaurantId,  bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            //  .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

            // if (prim is null)
            // {
            //     return new ServiceResponseModel<List<GetFoodCostDto>>()
            //     {
            //         Message = "RevenueCenter Does not have a primary Store Location",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            
            var FoodCosts =  _repositoryManager.FoodCost.ListAllFoodCost(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            //.Where(c => c.StoreLocationId == prim.Id)
            .Where(c => c.DateCreated >= model.DateFrom.Value && c.DateCreated <= model.DateTo.Value)
            .ToList();

            var stockGroup = FoodCosts.GroupBy(c => new 
            {
                Location = c.StoreLocation, 
                Item = c.Item,
                ItemClass = c.Item.ItemClass,
                Rev = c.StoreLocation.RevenueCenter
            });

            var reports = _repositoryManager.Order.OrdersByTable(restaurantId, trackChanges)
            .Where(c => c.DateCreated >= model.DateFrom.Value && c.DateCreated <= model.DateTo.Value)
            .Where(c => c.IsPaid == true);


            decimal taxes = 0;
            decimal taxSum = 0;

            if(restaurant.Data.TaxExclusive == false)
                {
                    
                    var toAdd = await _repositoryManager.Tax.GetAllTax(restaurant.Data.Id, trackChanges);

                    foreach(var tax in toAdd.Data.Where(c => c.IsActive == true))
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



        //    var existing =  _repositoryManager.FoodCostReport.ListAllFoodCostReport(trackChanges)
        //     .Where(c => c.RestaurantId == restaurantId)
        //     //.Where(c => c.StoreLocationId == prim.Id)
        //     .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo)
        //     .Where(c => c.Status == CostStatus.Open.ToString())
        //     .ToList();

        //     if (existing.Count < 1)
        //     {
                foreach (var shift in stockGroup)
                {
                    // var opening =  _repositoryManager.FoodCostReport.ListAllFoodCostReport(trackChanges)
                    // .Where(c => c.RestaurantId == restaurantId)
                    // //.Where(c => c.StoreLocationId == prim.Id)
                    // .Where(c => c.ItemId == shift.Key.Item.Id)
                    // .Where(c => c.Status == CostStatus.Closed.ToString())
                    // .ToList();

                    // if (opening.Count < 1)
                    // {
                        var foodCost = shift.GroupBy(c => c.StoreLocation.RevenueCenter).Select(d => new FoodCostReport()
                        {
                            ShiftStart = model.DateFrom,
                            ShiftEnd = model.DateTo,
                            RestaurantId = d.Key.RestaurantId,
                            ItemId = d.First().ItemId,
                            StoreLocationId = d.First().StoreLocationId,
                            UnitOfMeasurementId = d.First().UnitOfMeasurementId,
                            CostItem = d.First().ActualCost,
                            TransferIn = d.Sum(c => c.TransferIn),
                            TransferOut = d.Sum(c => c.TransferOut),
                            QuantitySold = d.Sum(c => c.QuantitySold),
                            OpeningQuantity = d.First().OpeningQuantity,
                            ClosingExpected = d.First().OpeningQuantity + d.Sum(c => c.TransferIn) - (d.Sum(c => c.TransferOut) + d.Sum(c => c.QuantitySold)),
                            PricePerItem = d.First().PricePerItem,
                            PricePerUnit = d.First().PricePerUnit,
                            TotalAmountSold = d.Sum(c => c.TotalAmountSold),
                            ActualCost = d.First().ActualCost * (decimal)d.Sum(c => c.QuantitySold),
                            FoodCostPercentage = d.Sum(c => c.ActualCost) / (d.Sum(c => c.TotalAmountSold) - taxes) * 100,
                            Status = CostStatus.Open.ToString()

                        }).ToList();

                        await _repositoryManager.FoodCostReport.AddMulti(foodCost, trackChanges);

                    //}
                    // else
                    // {
                    //     var foodCost = shift.GroupBy(c => c.StoreLocation.RevenueCenter).Select(d => new FoodCostReport()
                    //     {
                    //         ShiftStart = model.DateFrom,
                    //         ShiftEnd = model.DateTo,
                    //         RestaurantId = d.Key.RestaurantId,
                    //         ItemId = d.Key.Id,
                    //         StoreLocationId = d.First().StoreLocationId,
                    //         UnitOfMeasurementId = d.First().UnitOfMeasurementId,
                    //         CostItem = d.First().ActualCost,
                    //         TransferIn = d.Sum(c => c.TransferIn),
                    //         TransferOut = d.Sum(c => c.TransferOut),
                    //         QuantitySold = d.Sum(c => c.QuantitySold),
                    //         OpeningQuantity = opening.Last().ClosingExpected,
                    //         ClosingExpected = opening.Last().ClosingExpected + d.Sum(c => c.TransferIn) - (d.Sum(c => c.TransferOut) + d.Sum(c => c.QuantitySold)),
                    //         PricePerItem = d.First().PricePerItem,
                    //         PricePerUnit = d.First().PricePerUnit,
                    //         TotalAmountSold = d.Sum(c => c.TotalAmountSold),
                    //         ActualCost = d.First().ActualCost * (decimal)d.Sum(c => c.QuantitySold),
                    //         FoodCostPercentage = d.Sum(c => c.ActualCost) / (d.Sum(c => c.TotalAmountSold) - taxes) * 100,
                    //         Status = CostStatus.Open.ToString()

                    //     }).ToList();

                    //     await _repositoryManager.FoodCostReport.AddMulti(foodCost, trackChanges);
                    // }
                    
                }
            //}

            var finalReport = await _repositoryManager.FoodCostReport.GetAllFoodCostReports(model, restaurantId,  trackChanges);

            var finalCost = new FinalCost ()
            {
                RestaurantId = restaurantId,
                StoreLocationId = null,
                Status = CostStatus.Open.ToString(),
                ShiftStart = model.DateFrom,
                ShiftEnd = model.DateTo,

            };

            finalCost.FoodCosts = finalReport.Data;

            var create = await _repositoryManager.FinalCost.AddFinalCost(finalCost, trackChanges);
            if (create.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Message = "Failed To Generate Report",
                    Status = ResponseStatus.Failed
                };
            }

            var toReturn = await _repositoryManager.FinalCost.GetAllFinalCosts(model.DateFrom, model.DateTo, restaurantId, trackChanges);


            return new ServiceResponseModel<List<FinalCostDto>>()
                {
                    Data = mapper.Map<List<FinalCostDto>>(toReturn.Data),
                    Message = toReturn.Message,
                    Status = toReturn.Status
                };


            
        }

        public async Task<ServiceResponseModel<FinalCostDto>> UpdateFoodCost(string foodCostId, List<UpdateFoodCostDto> model)
        {
            var shift = await _repositoryManager.FinalCost.GetFinalCost(foodCostId, true);
            if (shift.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<FinalCostDto>()
                {
                    Message = "Report Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (shift.Data.Status == CostStatus.Closed.ToString())
            {
                return new ServiceResponseModel<FinalCostDto>()
                {
                    Message = "Report Has Already Been Closed",
                    Status = ResponseStatus.NotFound
                };
            }

            shift.Data.Status = CostStatus.Closed.ToString();

            var toUpdate = new List<FoodCostReport> ();
            foreach (var cost in model)
            {
                var food = await _repositoryManager.FoodCostReport.GetFoodCostReport(cost.Id, true);
                if (food.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalCostDto>()
                    {
                        Message = $"Cost with ID {cost.Id} Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                food.Data.Waste = cost.Waste;
                food.Data.ClosingActual = cost.ClosingActual;
                food.Data.Variance = cost.Variance;
                food.Data.Status = CostStatus.Closed.ToString();
                


                toUpdate.Add(food.Data);

            }

            var shiftUpdate = await _repositoryManager.FinalCost.UpdateFinalCost(shift.Data, true);
            if (shiftUpdate.Status == ResponseStatus.Success)
            {
                var update = await _repositoryManager.FoodCostReport.UpdateFoodCostReports(toUpdate, true);
                if (update.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalCostDto>()
                        {
                            Message = "Failed To Update Stock Count",
                            Status = ResponseStatus.Failed
                        };

                }

            }

            

             return new ServiceResponseModel<FinalCostDto>()
                {
                    Data = mapper.Map<FinalCostDto>(shiftUpdate.Data), 
                    Message = shiftUpdate.Message,
                    Status = ResponseStatus.NotFound,
                };

        }



        

        
    }
	
}

