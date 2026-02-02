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
using Ubiety.Dns.Core;
using static Entities.DatabaseModels.ShiftReport;

namespace Service
{
    public class InventoryShiftService : IInventoryShiftService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public InventoryShiftService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<List<FinalShiftReportDto>>> GetAllShiftReports(ShiftFilter model, string restaurantId, string revenueCenterId)
        {
           var prim = await _repositoryManager.StoreLocation.ListStoreLocation(false)
             .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);
                
            if (prim is null)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "RevenueCenter Does not have a primary Store Location",
                    Status = ResponseStatus.NotFound
                };
            }

            var startTime = model.ShiftStart + new TimeSpan(01,00,00);
            var endTime = model.ShiftEnd + new TimeSpan(01,00,00);

            var inventoryShifts = await _repositoryManager.FinalShift
                .GetAllFinalShiftsByRestaurant(startTime, endTime, restaurantId, prim.Id,false);


            return new ServiceResponseModel<List<FinalShiftReportDto>>()
            {
                Data = mapper.Map<List<FinalShiftReportDto>>(inventoryShifts.Data),
                Message = inventoryShifts.Message,
                Status = inventoryShifts.Status
            };
        }

        public async Task<ServiceResponseModel<List<FinalShiftReportDto>>> InventoryShiftReport(GenShiftFilter model, string restaurantId, string revenueCenterId, string staffId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);

           
            if (prim is null)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "RevenueCenter Does not have a primary Store Location",
                    Status = ResponseStatus.Failed
                };
            }

            var date = new DateTime? ();

            // var lastShift = await _repositoryManager.ShiftReport.ListAllShiftReport(trackChanges)
            //         .Where(c => c.RestaurantId == restaurantId)
            //         .Where(c => c.StoreLocationId == prim.Id)
            //         .Where(c => c.Item.ItemGroup != ItemGroup.Recipe.ToString())
            //         .OrderBy(c => c.DateCreated)
            //         .LastOrDefaultAsync(c => c.Status == ShiftStatus.Approved.ToString());

            var lastShift = await _repositoryManager.FinalShift.ListAllFinalShift(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                    .Where(c => c.StoreLocationId == prim.Id)
                    .OrderBy(c => c.DateCreated)
                    .LastOrDefaultAsync(c => c.Status == ShiftStatus.Approved.ToString());

            if (lastShift is not null)
            {
                date = lastShift.ShiftEnd;
            }
            else
            {
                date = restaurant.Data.StartTime;

            }

           

            

 
            var time = new TimeSpan(01, 00, 00);
            var startTime = date + new TimeSpan(00,01,00);
            var endTime = model.ShiftEnd; //+ new TimeSpan(01,00,00);
            var fetchEnd = model.ShiftEnd + new TimeSpan(01,00,00);

            var inventoryShifts =  _repositoryManager.InventoryShift.ListAllInventoryShift(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.StoreLocationId == prim.Id)
            .Where(c => c.Item.ItemGroup != ItemGroup.Recipe.ToString())
            //.Where(c => c.)
            .Where(c => c.DateCreated + time >= startTime && c.DateCreated <= fetchEnd)
            .ToList();

            if (inventoryShifts.Count < 1)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "Report For This Shift Is Empty",
                    Status = ResponseStatus.Failed
                };
            }

            var stockGroup = inventoryShifts.GroupBy(c => new 
            {
                Location = c.StoreLocation, 
                Item = c.Item,
                ItemClass = c.Item.ItemClass
            });

            // foreach(var item in stockGroup)
            // {
            //     foreach(var data in items)
            //     {
            //         if(item.First().ItemId == data.ItemId)
            //         {
            //             var shiftReport = new ShiftReport ()
            //             {
            //                 QuantitySold = item.Sum(c => c.QuantitySold),
            //                 OpeningQuantity = 0,
            //                 ClosingExpected = (item.Sum(c => c.Received) + item.Sum(c => c.Purchase) + item.Sum(c => c.TransferIn) - (item.Sum(c => c.TransferOut) + item.Sum(c => c.QuantitySold))),
            //                 Status = ShiftStatus.Draft.ToString()
            //             };

            //         }
            //     }
            // }


            // var unclosed =  _repositoryManager.ShiftReport.ListAllShiftReport(trackChanges)
            // .Where(c => c.RestaurantId == restaurantId)
            // .Where(c => c.StoreLocationId == prim.Id)
            // .Where(c => c.Item.ItemGroup != ItemGroup.Recipe.ToString())
            // .Where(c => c.Status == ShiftStatus.Pending.ToString()|| c.Status == ShiftStatus.Draft.ToString())
            // .ToList();

            var unclosed = _repositoryManager.FinalShift.ListAllFinalShift(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.StoreLocationId == prim.Id)
            .Where(c => c.Status == ShiftStatus.Pending.ToString()|| c.Status == ShiftStatus.Draft.ToString())
            .ToList();

            if (unclosed.Count <= 0)
            {
                foreach (var shift in stockGroup)
                {
                    if (shift.Key.Item.InventoryUOMId == null)
                    {
                        return new ServiceResponseModel<List<FinalShiftReportDto>>()
                        {
                            Message = $"Item {shift.Key.Item.Name} Does Not Have An Inventory UOM",
                            Status = ResponseStatus.Failed
                        };
                    }
                    
                    var opening =  _repositoryManager.ShiftReport.ListAllShiftReport(trackChanges)
                    .Where(c => c.RestaurantId == restaurantId)
                    .Where(c => c.StoreLocationId == prim.Id)
                    .Where(c => c.ItemId == shift.Key.Item.Id)
                    .Where(c => c.Item.ItemGroup != ItemGroup.Recipe.ToString())
                    .Where(c => c.Status == ShiftStatus.Approved.ToString())
                    .ToList();

                    if (opening.Count < 1)
                    {
                        var shiftReport = shift.GroupBy(c => c.Item).Select(d => new ShiftReport()
                        {
                            StaffId = staffId,
                            ShiftStart = startTime,
                            ShiftEnd = model.ShiftEnd,
                            RestaurantId = d.Key.RestaurantId,
                            ItemId = d.Key.Id,
                            StoreLocationId = d.First().StoreLocationId,
                            UnitOfMeasurementId = d.Key.InventoryUOMId,
                            Received = d.Sum(c => c.Received),
                            Purchase = d.Sum(c => c.Purchase),
                            TransferIn = d.Sum(c => c.TransferIn),
                            TransferOut = d.Sum(c => c.TransferOut),
                            QuantitySold = d.Sum(c => c.QuantitySold),
                            OpeningQuantity = 0,
                            ClosingExpected = d.Sum(c => c.Received) + d.Sum(c => c.Purchase) + d.Sum(c => c.TransferIn) - (d.Sum(c => c.TransferOut) + d.Sum(c => c.QuantitySold)),
                            Status = ShiftStatus.Draft.ToString()

                        }).ToList();

                        await _repositoryManager.ShiftReport.AddMulti(shiftReport, trackChanges);

                    }
                    else
                    {
                        var shiftReport = shift.GroupBy(c => c.Item).Select(d => new ShiftReport()
                        {
                            StaffId = staffId,
                            ShiftStart = startTime,
                            ShiftEnd = model.ShiftEnd,
                            RestaurantId = d.Key.RestaurantId,
                            ItemId = d.Key.Id,
                            StoreLocationId = d.First().StoreLocationId,
                            UnitOfMeasurementId = d.Key.InventoryUOMId,
                            Received = d.Sum(c => c.Received),
                            Purchase = d.Sum(c => c.Purchase),
                            TransferIn = d.Sum(c => c.TransferIn),
                            TransferOut = d.Sum(c => c.TransferOut),
                            QuantitySold = d.Sum(c => c.QuantitySold),
                            OpeningQuantity = opening.Last().ClosingActual,
                            ClosingExpected = opening.Last().ClosingActual  + (d.Sum(c => c.Received) + d.Sum(c => c.Purchase) + d.Sum(c => c.TransferIn) - (d.Sum(c => c.TransferOut) + d.Sum(c => c.QuantitySold))),
                            Status = ShiftStatus.Draft.ToString()

                        }).ToList();

                        await _repositoryManager.ShiftReport.AddMulti(shiftReport, trackChanges);
                    }
                    
                }
            }
            else
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "You Have An Unclosed Shift Report",
                    Status = ResponseStatus.Failed
                };
            }



            var finalReport = await _repositoryManager.ShiftReport.GetAllShiftReportsByRestaurant(startTime, fetchEnd, restaurantId, prim.Id, trackChanges);

            var finalShift = new FinalShift()
            {
                RestaurantId = restaurantId, 
                StoreLocationId = prim.Id,
                StaffId = staffId,
                Status = ShiftStatus.Draft.ToString(),
                ShiftStart = startTime,
                ShiftEnd = endTime

            };

            //var shiftsToAdd = finalReport.Data;
            finalShift.ShiftReports = finalReport.Data;

            var create = await _repositoryManager.FinalShift.AddFinalShift(finalShift, trackChanges);
            if (create.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "Failed To Generate Report",
                    Status = ResponseStatus.Failed
                };
            }

            // foreach (var shift in finalReport.Data)
            // {
            //     shiftsToAdd.Add(new ShiftReport()
            //     {
            //         StaffId = staffId,
            //         ShiftStart = startTime,
            //         ShiftEnd = model.ShiftEnd,
            //         RestaurantId = restaurantId,
            //         ItemId = shift.ItemId,
            //         StoreLocationId = shift.StoreLocationId,
            //         UnitOfMeasurementId = shift.UnitOfMeasurementId,
            //         Received = shift.Received,
            //         Purchase = shift.Purchase,
            //         TransferIn = shift.TransferIn,
            //         TransferOut = shift.TransferOut,
            //         QuantitySold = shift.QuantitySold,
            //         OpeningQuantity = shift.OpeningQuantity,
            //         ClosingExpected = shift.ClosingExpected,
            //         Status = ShiftStatus.Draft.ToString()

            //     });
            // }

            var toReturn = await _repositoryManager.FinalShift.GetAllDraft(startTime, fetchEnd, restaurantId, prim.Id, trackChanges);


            return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Data = mapper.Map<List<FinalShiftReportDto>>(toReturn.Data),
                    Message = finalReport.Message,
                    Status = ResponseStatus.Success
                };


            
        }

        public async Task<ServiceResponseModel<List<CheckUOM>>> CheckUOM(string restaurantId, string revCenterId,bool trackChanges)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<CheckUOM>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revCenterId);
            if (prim is null)
            {
                return new ServiceResponseModel<List<CheckUOM>>()
                {
                    Message = "RevenueCenter Does not have a primary Store Location",
                    Status = ResponseStatus.Failed
                };
            }


            //var stockItems = _repositoryManager.ItemStoreLocation
            //.ListItemStock(restaurantId, prim.Id, null, false)
            //.Where(c => c.IsActive == true && c.Item.IsActive == true)
            //.ToList();

            var items = await _repositoryManager.Item.GetAllItemsByRestaurant(restaurantId, true, trackChanges);

            var toAdd = new List<Item>();

            foreach (var stockItem in items.Data)
                {
                    if(stockItem.ItemGroup != ItemGroup.Recipe.ToString())
                    {
                        if (stockItem.InventoryUOMId == null)
                        {
                            toAdd.Add(stockItem);
                        }

                    }
                   
                }

            return new ServiceResponseModel<List<CheckUOM>>()
                {
                    Data = mapper.Map<List<CheckUOM>>(toAdd),
                    Message = "Success",
                    Status = ResponseStatus.Success
                };
           
            
        }

        public async Task<ServiceResponseModel<List<FinalShiftReportDto>>> NewShiftReport(GenShiftFilter model, string restaurantId, string revenueCenterId, string staffId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "Restaurant Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var shiftList = await _repositoryManager.ShiftList.GetShiftList(model.ShiftListId, trackChanges);
            if (shiftList.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "Shift List Not Found",
                    Status = ResponseStatus.NotFound
                };
            }


            var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revenueCenterId);
            if (prim is null)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "RevenueCenter Does not have a primary Store Location",
                    Status = ResponseStatus.Failed
                };
            }

            var date = new DateTime? ();

            var lastShift = await _repositoryManager.FinalShift.ListAllFinalShift(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                    .Where(c => c.StoreLocationId == prim.Id)
                    .OrderBy(c => c.DateCreated)
                    .LastOrDefaultAsync(c => c.Status == ShiftStatus.Approved.ToString());

            if (lastShift is not null)
            {
                date = lastShift.ShiftEnd;
            }
            else
            {
                date = restaurant.Data.StartTime;

            }

            

 
            var time = new TimeSpan(01, 00, 00);
            var startTime = date + new TimeSpan(00,01,00);
            var endTime = model.ShiftEnd; //+ new TimeSpan(01,00,00);
            var fetchEnd = model.ShiftEnd + new TimeSpan(01,00,00);

            // var stockItems = _repositoryManager.ItemStoreLocation
            // .ListItemStock(restaurantId, prim.Id, null, false)
            // .Where(c => c.IsActive == true && c.Item.IsActive == true)
            // .ToList();


            var inventoryShifts =  _repositoryManager.InventoryShift.ListAllInventoryShift(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.StoreLocationId == prim.Id)
            .Where(c => c.Item.ItemGroup != ItemGroup.Recipe.ToString())
            .Where(c => c.DateCreated + time >= startTime && c.DateCreated <= fetchEnd)
            .ToList();

            if (inventoryShifts.Count < 1)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "Report For This Shift Is Empty",
                    Status = ResponseStatus.Failed
                };
            }

            var stockGroup = inventoryShifts.GroupBy(c => new 
            {
                Location = c.StoreLocation, 
                Item = c.Item,
                ItemClass = c.Item.ItemClass
            });

            // Create a dictionary for quick lookup of inventory shifts
            var inventoryShiftDict = inventoryShifts
                .GroupBy(c => c.ItemId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // Create a list to store new ShiftReports
            var newShiftReports = new List<ShiftReport>();



            var unclosed = _repositoryManager.FinalShift.ListAllFinalShift(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.StoreLocationId == prim.Id)
            .Where(c => c.Status == ShiftStatus.Pending.ToString()|| c.Status == ShiftStatus.Draft.ToString())
            .ToList();

            if (unclosed.Count <= 0)
            {
                foreach (var stockItem in shiftList.Data.Items)
                {
                    if (stockItem.Item.IsActive == true)
                    {
                        if (stockItem.Item.InventoryUOMId == null)
                        {
                            return new ServiceResponseModel<List<FinalShiftReportDto>>()
                            {
                                Message = $"Item {stockItem.Item.Name} Does Not Have An Inventory UOM",
                                Status = ResponseStatus.Failed
                            };
                        }

                        var itemStock =  await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
                        .Include(c => c.Item)
                        .FirstOrDefaultAsync(c => c.ItemId == stockItem.ItemId && c.StoreLocationId == prim.Id);

                        if (itemStock is null)
                        {
                            return new ServiceResponseModel<List<FinalShiftReportDto>>()
                            {
                                Message = $"Item {stockItem.Item.Name} Is Not In Stock For This Location",
                                Status = ResponseStatus.Failed
                            };
                        }


                        double opn = 0;
                        var opening =  await _repositoryManager.ShiftReport.ListAllShiftReport(trackChanges)
                                .Where(c => c.RestaurantId == restaurantId)
                                .Where(c => c.StoreLocationId == prim.Id)
                                .Where(c => c.ItemId == stockItem.ItemId)
                                .Where(c => c.Item.ItemGroup != ItemGroup.Recipe.ToString())
                                .OrderBy(c => c.DateCreated)
                                .LastOrDefaultAsync(c => c.Status == ShiftStatus.Approved.ToString());

                        if (opening is not null)
                        {
                            opn += opening.ClosingActual;
                        }

                        // Check if there's a matching inventory shift
                        if (inventoryShiftDict.TryGetValue(stockItem.ItemId, out var matchingShifts))
                        {
                            // Process items with matching shifts
                            var shiftReport = CreateShiftReport(itemStock, matchingShifts, startTime, model.ShiftEnd, staffId, opn);
                            newShiftReports.Add(shiftReport);
                        }
                        else
                        {
                            // Create a ShiftReport for items without matching shifts
                            var shiftReport = CreateShiftReport(itemStock, new List<InventoryShift>(), startTime, model.ShiftEnd, staffId, opn);
                            newShiftReports.Add(shiftReport);
                        }
                    }
                    else
                    {
                        continue;
                    }


                
                        
                    
                }

                await _repositoryManager.ShiftReport.AddMulti(newShiftReports, trackChanges);
                    
            }
            else
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "You Have An Unclosed Shift Report",
                    Status = ResponseStatus.Failed
                };
            }



            var finalReport = await _repositoryManager.ShiftReport.GetAllShiftReportsByRestaurant(startTime, fetchEnd, restaurantId, prim.Id, trackChanges);

            var finalShift = new FinalShift()
            {
                RestaurantId = restaurantId, 
                StoreLocationId = prim.Id,
                StaffId = staffId,
                Status = ShiftStatus.Draft.ToString(),
                ShiftStart = startTime,
                ShiftEnd = endTime

            };

            //var shiftsToAdd = finalReport.Data;
            finalShift.ShiftReports = finalReport.Data;

            var create = await _repositoryManager.FinalShift.AddFinalShift(finalShift, trackChanges);
            if (create.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Message = "Failed To Generate Report",
                    Status = ResponseStatus.Failed
                };
            }

            var toReturn = await _repositoryManager.FinalShift.GetAllDraft(startTime, fetchEnd, restaurantId, prim.Id, trackChanges);


            return new ServiceResponseModel<List<FinalShiftReportDto>>()
                {
                    Data = mapper.Map<List<FinalShiftReportDto>>(toReturn.Data),
                    Message = finalReport.Message,
                    Status = ResponseStatus.Success
                };


            
        }


        public async Task<ServiceResponseModel<FinalShiftReportDto>> GetShiftReport(string shiftReportId, bool trackChanges)
        {
                var shift = await _repositoryManager.FinalShift.GetFinalShift(shiftReportId, trackChanges);
                if (shift.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Shift Report Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }


            return new ServiceResponseModel<FinalShiftReportDto>()
                {
                    Data = mapper.Map<FinalShiftReportDto>(shift.Data), 
                    Message = shift.Message,
                    Status = shift.Status,
                };
             

        }

        public async Task<ServiceResponseModel<FinalShiftReportDto>> UpdateShiftReport(string shiftReportId, List<UpdateInventoryShiftDto> shiftReports)
        {
            var shift = await _repositoryManager.FinalShift.GetFinalShift(shiftReportId, true);
            if (shift.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Shift Report Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

            if (shift.Data.Status != ShiftStatus.Draft.ToString())
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Stock Count has Already Been Updated",
                        Status = ResponseStatus.NotFound
                    };
                }
                
            shift.Data.Status = ShiftStatus.Pending.ToString();
            
            var toUpdate = new List<ShiftReport> ();

            
                foreach(var model in shiftReports)
                {
                    var shiftItem = await _repositoryManager.ShiftReport.GetShiftReport(model.Id, true);
                    if (shiftItem.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<FinalShiftReportDto>()
                        {
                            Message = $"Shift Item with Id {model.Id} not Found",
                            Status = ResponseStatus.Failed
                        };
                    }

                    
                        shiftItem.Data.Waste = model.Waste;
                        shiftItem.Data.ClosingActual = model.ClosingActual;
                        shiftItem.Data.Variance = model.ClosingActual - shiftItem.Data.ClosingExpected;
                        //shiftItem.Data.UnitOfMeasurementId = model.UnitOfMeasurementId;
                        shiftItem.Data.Status = ShiftStatus.Pending.ToString();
                    
                    


                    toUpdate.Add(shiftItem.Data);
                }

                
            

            var shiftUpdate = await _repositoryManager.FinalShift.UpdateFinalShift(shift.Data, true);
            if (shiftUpdate.Status == ResponseStatus.Success)
            {
                var update = await _repositoryManager.ShiftReport.UpdateShiftReports(toUpdate, true);
                if (update.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                        {
                            Message = "Failed To Update Stock Count",
                            Status = ResponseStatus.Failed
                        };

                }

            }
            
            return new ServiceResponseModel<FinalShiftReportDto>()
                {
                    Data = mapper.Map<FinalShiftReportDto>(shiftUpdate.Data), 
                    Message = shiftUpdate.Message,
                    Status = shiftUpdate.Status,
                };
             

        }


        public async Task<ServiceResponseModel<FinalShiftReportDto>> AddItemToReport(string shiftReportId, List<AddInventoryShiftDto> model)
        {
            var shift = await _repositoryManager.FinalShift.GetFinalShift(shiftReportId, true);
            if (shift.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Shift Report Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

            if (shift.Data.Status != ShiftStatus.Draft.ToString())
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Stock Count has Already Been Updated",
                        Status = ResponseStatus.NotFound
                    };
                }
                
                var toUp = new List<ShiftReport> ();
                //toUp.AddRange(shift.Data.ShiftReports);

                var del = await _repositoryManager.ShiftReport.RemoveShiftReports(shift.Data.ShiftReports);

                foreach (var item in model)
                {
                    var shiftItem = new ShiftReport ()
                    {
                            StaffId = null,
                            ShiftStart = shift.Data.ShiftStart,
                            ShiftEnd = shift.Data.ShiftEnd,
                            RestaurantId = shift.Data.RestaurantId,
                            ItemId = item.ItemId,
                            StoreLocationId = shift.Data.StoreLocationId,
                            UnitOfMeasurementId = item.UnitOfMeasuremenId,
                            Received = item.Received,
                            Purchase = item.Purchase,
                            TransferIn = item.TransferIn,
                            TransferOut = item.TransferOut,
                            QuantitySold = item.QuantitySold,
                            OpeningQuantity = item.OpeningQuantity,
                            ClosingExpected = item.Received + item.Purchase + item.TransferIn - item.TransferOut + item.QuantitySold,
                            Waste = item.Waste,
                            ClosingActual = item.ClosingActual,
                            Variance = item.Variance,
                            Status = ShiftStatus.Draft.ToString(),
                            
                    };

                    toUp.Add(shiftItem);
                }    
                    
                shift.Data.ShiftReports = toUp;

            var finalShift = await _repositoryManager.FinalShift.UpdateFinalShift(shift.Data, true);
            

            //var shiftUpdate = await _repositoryManager.ShiftReport.AddMulti(toUp, true);
            
            return new ServiceResponseModel<FinalShiftReportDto>()
                {
                    Data = mapper.Map<FinalShiftReportDto>(finalShift.Data), 
                    Message = finalShift.Message,
                    Status = finalShift.Status,
                };
             

        }

        public async Task<ServiceResponseModel<FinalShiftReportDto>> ShiftReport(string shiftReportId, List<UpdateInventoryShiftDto> shiftReports)
        {
            var shift = await _repositoryManager.FinalShift.GetFinalShift(shiftReportId, true);
            if (shift.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Shift Report Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

            if (shift.Data.Status != ShiftStatus.Draft.ToString())
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Stock Count has Already Been Updated",
                        Status = ResponseStatus.NotFound
                    };
                }
                
            shift.Data.Status = ShiftStatus.Pending.ToString();
            
            var toUpdate = new List<ShiftReport> ();

            
                foreach(var model in shiftReports)
                {
                    var shiftItem = await _repositoryManager.ShiftReport.GetShiftReport(model.Id, true);
                    if (shiftItem.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<FinalShiftReportDto>()
                        {
                            Message = $"Shift Item with Id {model.Id} not Found",
                            Status = ResponseStatus.Failed
                        };
                    }

                    
                        shiftItem.Data.Waste = model.Waste;
                        shiftItem.Data.ClosingActual = model.ClosingActual;
                        shiftItem.Data.Variance = model.ClosingActual - shiftItem.Data.ClosingExpected;
                        //shiftItem.Data.UnitOfMeasurementId = model.UnitOfMeasurementId;
                        shiftItem.Data.Status = ShiftStatus.Pending.ToString();
                    
                    


                    toUpdate.Add(shiftItem.Data);
                }

                
            

            var shiftUpdate = await _repositoryManager.FinalShift.UpdateFinalShift(shift.Data, true);
            if (shiftUpdate.Status == ResponseStatus.Success)
            {
                var update = await _repositoryManager.ShiftReport.UpdateShiftReports(toUpdate, true);
                if (update.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                        {
                            Message = "Failed To Update Stock Count",
                            Status = ResponseStatus.Failed
                        };

                }

            }
            
            return new ServiceResponseModel<FinalShiftReportDto>()
                {
                    Data = mapper.Map<FinalShiftReportDto>(shiftUpdate.Data), 
                    Message = shiftUpdate.Message,
                    Status = shiftUpdate.Status,
                };
             

        }
        
        public async Task<ServiceResponseModel<FinalShiftReportDto>> ApproveShiftReport(ApproveShiftReportDto model)
        {
           
                var shift = await _repositoryManager.FinalShift.GetFinalShift(model.ShiftReportId, true);
                if (shift.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Stock Count Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                if (shift.Data.Status != ShiftStatus.Pending.ToString())
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Only Pending Stock Counts Can be Approved",
                        Status = ResponseStatus.NotFound
                    };
                }

                shift.Data.Status = ShiftStatus.Approved.ToString();
                shift.Data.ApprovedById = model.ApprovedById;
                shift.Data.DateApproved = DateTime.UtcNow;


                var update = await _repositoryManager.FinalShift.UpdateFinalShift(shift.Data, true);
                if (update.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Failed To Update",
                        Status = ResponseStatus.Failed
                    };

                }
                else
                {

                    foreach (var item in shift.Data.ShiftReports)
                    {
                        //double avquantity = 0; 
                        double opening = 0;
                        if (item.Item.ItemGroup != ItemGroup.Recipe.ToString())
                        {
                            var itemStock = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(true)
                            .FirstOrDefaultAsync(c => c.StoreLocationId == shift.Data.StoreLocationId && c.ItemId == item.ItemId);

                            opening = itemStock.AvailableQuantity;

                            //  var relationship = _repositoryManager.UnitOfMeasurementRelationship.ListAllRelationshipByUOM(shift.Data.UnitOfMeasurementId, true)
                            //     .FirstOrDefault(c => c.UnitOfMeasurementId == shift.Data.UnitOfMeasurementId);
                            //     if (relationship is null)
                            //     {
                            //         return new ServiceResponseModel<GetInventoryShiftDto>()
                            //             {
                            //                 Message = $"You have not created a relationship for your unit of measure {shift.Data.UnitOfMeasurement.Name}",
                            //                 Status = ResponseStatus.Failed
                            //             };

                            //     }; 
                            
                            //avquantity = itemStock.AvailableQuantity;

                            itemStock.AvailableQuantity = item.ClosingActual;

                           

                            var updateResult = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(itemStock, true);
                            if(updateResult.Status == ResponseStatus.Success)
                            {
                                if(item.ClosingActual > item.ClosingExpected )
                                {
                                
                                    var deductLog = new DeductionLog ()
                                    { 
                                        Activity = StockActions.DailyStockAdjustment,
                                        RestaurantId = shift.Data.RestaurantId,
                                        ItemId = item.ItemId,
                                        QuantityAdded = item.ClosingActual - item.ClosingExpected,
                                        QuantityDeducted = 0,
                                        Reason = $"Stock Addition through Daily Stock Count {shift.Data.Id}",
                                        OpeningQuantity = opening,
                                        ClosingQuantity = item.ClosingActual,
                                        UnitOfMeasurementId = item.UnitOfMeasurementId,
                                        StoreLocationId = shift.Data.StoreLocationId,
                                        OriginLocationId = shift.Data.StoreLocationId
                                    };

                                    await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);
                                }
                                else if(item.ClosingActual < item.ClosingExpected)
                                { 
                                    var deductLog = new DeductionLog ()
                                    { 
                                        Activity = StockActions.DailyStockAdjustment,
                                        RestaurantId = shift.Data.RestaurantId,
                                        ItemId = item.ItemId,
                                        QuantityAdded = 0,
                                        QuantityDeducted = item.ClosingExpected -  item.ClosingActual ,
                                        Reason = $"Stock Deduction through Daily Stock Count {shift.Data.Id}",
                                        OpeningQuantity = opening,
                                        ClosingQuantity = item.ClosingActual,
                                        UnitOfMeasurementId = item.UnitOfMeasurementId,
                                        StoreLocationId = shift.Data.StoreLocationId,
                                        OriginLocationId = shift.Data.StoreLocationId

                                    };

                                    await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);


                                }

                            
                            }

                            item.Status = ShiftStatus.Approved.ToString();
                            item.ApprovedById = update.Data.ApprovedById;

                            var stat = await _repositoryManager.ShiftReport.UpdateShiftReport(item, true);
                            if(stat.Status != ResponseStatus.Success)
                            {
                                    return new ServiceResponseModel<FinalShiftReportDto>()
                                {
                                    Message = "Failed",
                                    Status = ResponseStatus.Failed
                                };
                            }

                        }
                        
                        

                    }
                    
                }
                
                return new ServiceResponseModel<FinalShiftReportDto>()
                {
                    Data = mapper.Map<FinalShiftReportDto>(update.Data), 
                    Message = update.Message,
                    Status = update.Status,
                };                         

        }

        public async Task<ServiceResponseModel<FinalShiftReportDto>> RejectShiftReport(RejectShiftReportDto model)
        {

                var shift = await _repositoryManager.FinalShift.GetFinalShift(model.ShiftReportId, true);
                if (shift.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Stock Count Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                // if (shift.Data.Status != ShiftStatus.Pending.ToString())
                // {
                //     return new ServiceResponseModel<FinalShiftReportDto>()
                //     {
                //         Message = "Only Pending Stock Counts Can be Rejected",
                //         Status = ResponseStatus.NotFound
                //     };
                // }

                shift.Data.Status = ShiftStatus.Rejected.ToString();
                shift.Data.RejectedById= model.RejectedById;

                foreach (var item in shift.Data.ShiftReports)
                {
                    item.Status = ShiftStatus.Rejected.ToString();

                            var stat = await _repositoryManager.ShiftReport.UpdateShiftReport(item, true);
                            if(stat.Status != ResponseStatus.Success)
                            {
                                    return new ServiceResponseModel<FinalShiftReportDto>()
                                {
                                    Message = "Failed",
                                    Status = ResponseStatus.Failed
                                };
                            }
                }

                var update = await _repositoryManager.FinalShift.UpdateFinalShift(shift.Data, true);
                
                return new ServiceResponseModel<FinalShiftReportDto>()
                {
                    Data = mapper.Map<FinalShiftReportDto>(update.Data), 
                    Message = update.Message,
                    Status = update.Status,
                };                         

        }

        public async Task<ServiceResponseModel<FinalShiftReportDto>> DraftShiftReport(string shiftReportId, List<AddInventoryShiftDto > shiftReports)
        {
            var shift = await _repositoryManager.FinalShift.GetFinalShift(shiftReportId, true);
            if (shift.Status != ResponseStatus.Success)
                {
                    return new ServiceResponseModel<FinalShiftReportDto>()
                    {
                        Message = "Stock Count Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

            // if (shift.Data.Status != ShiftStatus.Draft.ToString())
            //     {
            //         return new ServiceResponseModel<FinalShiftReportDto>()
            //         {
            //             Message = "Stock Count has Already Been Updated",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }
                

            var del = await _repositoryManager.ShiftReport.RemoveShiftReports(shift.Data.ShiftReports);
            
            var toUp = new List<ShiftReport> ();

            foreach (var item in shiftReports)
                {
                    var shiftItem = new ShiftReport ()
                    {
                            StaffId = null,
                            ShiftStart = shift.Data.ShiftStart,
                            ShiftEnd = shift.Data.ShiftEnd,
                            RestaurantId = shift.Data.RestaurantId,
                            ItemId = item.ItemId,
                            StoreLocationId = shift.Data.StoreLocationId,
                            UnitOfMeasurementId = item.UnitOfMeasuremenId,
                            Received = item.Received,
                            Purchase = item.Purchase,
                            TransferIn = item.TransferIn,
                            TransferOut = item.TransferOut,
                            QuantitySold = item.QuantitySold,
                            OpeningQuantity = item.OpeningQuantity,
                            ClosingActual = item.ClosingActual,
                            Variance = item.Variance,
                            ClosingExpected = item.Received + item.Purchase + item.TransferIn - item.TransferOut + item.QuantitySold,
                            Waste = item.Waste,
                            Status = ShiftStatus.Draft.ToString(),
                            
                    };

                    toUp.Add(shiftItem);
                }    
                    
                shift.Data.ShiftReports = toUp;
                shift.Data.Status = ShiftStatus.Draft.ToString();

            // var finalShift = await _repositoryManager.FinalShift.UpdateFinalShift(shift.Data, true);

            
                // foreach(var model in shiftReports)
                // {
                //     var shiftItem = await _repositoryManager.ShiftReport.GetShiftReport(model.Id, true);
                //     if (shiftItem.Status != ResponseStatus.Success)
                //     {
                //         return new ServiceResponseModel<FinalShiftReportDto>()
                //         {
                //             Message = $"Shift Item with Id {model.Id} not Found",
                //             Status = ResponseStatus.Failed
                //         };
                //     }

                    
                //         shiftItem.Data.Waste = model.Waste;
                //         shiftItem.Data.ClosingActual = model.ClosingActual;
                //         shiftItem.Data.Variance = model.ClosingActual - shiftItem.Data.ClosingExpected;
                //         //shiftItem.Data.UnitOfMeasurementId = model.UnitOfMeasurementId;
                //         shiftItem.Data.Status = ShiftStatus.Draft.ToString();
                    
                    


                //     toUpdate.Add(shiftItem.Data);
                // }

                
            

            var shiftUpdate = await _repositoryManager.FinalShift.UpdateFinalShift(shift.Data, true);
            // if (shiftUpdate.Status == ResponseStatus.Success)
            // {
            //     var update = await _repositoryManager.ShiftReport.UpdateShiftReports(toUpdate, true);
            //     if (update.Status != ResponseStatus.Success)
            //     {
            //         return new ServiceResponseModel<FinalShiftReportDto>()
            //             {
            //                 Message = "Failed To Update Stock Count",
            //                 Status = ResponseStatus.Failed
            //             };

            //     }

            // }
            
            return new ServiceResponseModel<FinalShiftReportDto>()
                {
                    Data = mapper.Map<FinalShiftReportDto>(shiftUpdate.Data), 
                    Message = shiftUpdate.Message,
                    Status = shiftUpdate.Status,
                };
             

        }

        // create shift report method
        private ShiftReport CreateShiftReport(ItemStoreLocation stockItem, List<InventoryShift> shifts, DateTime? startTime, DateTime? endTime, string staffId, double opening)
        {
            return new ShiftReport
            {
                StaffId = staffId,
                ShiftStart = startTime,
                ShiftEnd = endTime,
                RestaurantId = stockItem.RestaurantId,
                ItemId = stockItem.Item.Id,
                StoreLocationId = stockItem.StoreLocationId,
                UnitOfMeasurementId = stockItem.Item.InventoryUOMId,
                Received = shifts.Sum(c => c.Received),
                Purchase = shifts.Sum(c => c.Purchase),
                TransferIn = shifts.Sum(c => c.TransferIn),
                TransferOut = shifts.Sum(c => c.TransferOut),
                QuantitySold = shifts.Sum(c => c.QuantitySold),
                OpeningQuantity = opening, 
                ClosingExpected = opening + shifts.Sum(c => c.Received + c.Purchase + c.TransferIn - c.TransferOut - c.QuantitySold),
                Status = ShiftStatus.Draft.ToString()
            };
        }



        

        
    }
	
}

