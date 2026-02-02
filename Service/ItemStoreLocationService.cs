using AutoMapper;
using ClosedXML.Excel;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Entities.Utilities;
using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ItemStoreLocationService : IItemStoreLocationService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICommsService _commsService;
        private readonly IMapper mapper;

        public ItemStoreLocationService(IRepositoryManager repositoryManager, ICommsService commsService, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _commsService = commsService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetItemStoreLocationDto>> CreateItemInLocation(string itemId, double quantity, string unitOfMeasurementId, string uOMRId, string storeLocationId, string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemStoreLocationDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var storeLocation = await _repositoryManager.StoreLocation.GetStoreLocation(storeLocationId, trackChanges);
            if (storeLocation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemStoreLocationDto>()
                {
                    Message = "Store Location Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var item = await _repositoryManager.Item.GetItem(itemId, trackChanges);
            if (item.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemStoreLocationDto>()
                {
                    Message = "Item Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var unitOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(unitOfMeasurementId, trackChanges);
            if (unitOM.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemStoreLocationDto>()
                {
                    Message = "Unit Of Measurement Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var itemStoreLocation = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
            .FirstOrDefaultAsync(c => c.StoreLocationId == storeLocationId && c.ItemId == itemId);
            if (itemStoreLocation is null)
            {
                var itemStoreLocationToAdd = new ItemStoreLocation()
                {
                    AvailableQuantity = quantity,
                    StoreLocationId = storeLocationId,
                    ItemId = itemId,
                    UnitOfMeasurementId = unitOfMeasurementId,
                    RestaurantId = restaurantId,
                    UnitOfMeasurementRelationshipId = uOMRId

                };

                var createResult = await _repositoryManager.ItemStoreLocation
                .AddItemStoreLocation(itemStoreLocationToAdd, trackChanges);

                return new ServiceResponseModel<GetItemStoreLocationDto>()
                {
                    Data = mapper.Map<GetItemStoreLocationDto>(createResult.Data),
                    Message = createResult.Message,
                    Status = createResult.Status
                };
            }
            else
            {
                //var origin =  await _repositoryManager.UnitOfMeasurementRelationship.GetUOMR(uOMRId, trackChanges);

                itemStoreLocation.AvailableQuantity += quantity; //* origin.Data.Ratio;

                var updateResult = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(itemStoreLocation, true);


                return new ServiceResponseModel<GetItemStoreLocationDto>()
                {
                    Data = mapper.Map<GetItemStoreLocationDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
                };

            }



        }

        public async Task<ServiceResponseModel<List<GetItemStoreLocationDto>>> GetAllItemStoreLocations()
        {
            var itemStoreLocation = await _repositoryManager.ItemStoreLocation
                .GetAllItemStoreLocation(false);

            return new ServiceResponseModel<List<GetItemStoreLocationDto>>()
            {
                Data = mapper.Map<List<GetItemStoreLocationDto>>(itemStoreLocation.Data),
                Message = itemStoreLocation.Message,
                Status = itemStoreLocation.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemStoreLocationDto>>> GetAllItemStoreLocationsByRestaurant(string restaurantId)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            setting = res.Data.RestaurantSetting;

            var itemStoreLocation = await _repositoryManager.ItemStoreLocation
                .GetAllItemStoreLocationByRestaurant(restaurantId, setting.ShowInActive, false);

            return new ServiceResponseModel<List<GetItemStoreLocationDto>>()
            {
                Data = mapper.Map<List<GetItemStoreLocationDto>>(itemStoreLocation.Data),
                Message = itemStoreLocation.Message,
                Status = itemStoreLocation.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemStockDto>>> GetAllItemStock(string restaurantId, string storeLocationId, string itemGroup)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetItemStockDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            if (!string.IsNullOrEmpty(storeLocationId))
            {
                var storeLocation = await _repositoryManager.StoreLocation.GetStoreLocation(storeLocationId, false);
                if (storeLocation.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<List<GetItemStockDto>>()
                    {
                        Message = "Store Location Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }
            }

            var itemStoreLocation = _repositoryManager.ItemStoreLocation
                .ListItemStock(restaurantId, storeLocationId, itemGroup, false);

            return new ServiceResponseModel<List<GetItemStockDto>>()
            {
                Data = mapper.Map<List<GetItemStockDto>>(itemStoreLocation),
                // Message = itemStoreLocation.Message,
                // Status = itemStoreLocation.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemStockDto>>> ShiftItemStock(string restaurantId, string revCenterId)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetItemStockDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var prim = await _repositoryManager.StoreLocation.ListStoreLocation(false)
            .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revCenterId);

            if (prim is null)
            {
                return new ServiceResponseModel<List<GetItemStockDto>>()
                {
                    Message = "RevenueCenter Does not have a primary Store Location",
                    Status = ResponseStatus.NotFound
                };
            }


            // if ( !string.IsNullOrEmpty(storeLocationId) )
            // {
            //     var storeLocation = await _repositoryManager.StoreLocation.GetStoreLocation(storeLocationId, false);
            //     if (storeLocation.Status == ResponseStatus.NotFound)
            //     {
            //         return new ServiceResponseModel<List<GetItemStockDto>>()
            //         {
            //             Message = "Store Location Does Not Exist",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }
            // }

            var itemStoreLocation = _repositoryManager.ItemStoreLocation
                .ListItemStock(restaurantId, prim.Id, null, false);

            return new ServiceResponseModel<List<GetItemStockDto>>()
            {
                Data = mapper.Map<List<GetItemStockDto>>(itemStoreLocation),
                // Message = itemStoreLocation.Message,
                // Status = itemStoreLocation.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemStockDto>>> StockTakeItems(string restaurantId, string storeLocationId)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetItemStockDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var storeLocation = await _repositoryManager.StoreLocation.GetStoreLocation(storeLocationId, false);
            if (storeLocation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetItemStockDto>>()
                {
                    Message = "Store Location Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var vendor = await _repositoryManager.Vendor.GetVendor(vendorId, false);
            // if (vendor.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<List<GetItemStockDto>>()
            //     {
            //         Message = "Store Location Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var itemStoreLocation = _repositoryManager.ItemStoreLocation
                .StockTakeItems(restaurantId, storeLocationId, false);

            return new ServiceResponseModel<List<GetItemStockDto>>()
            {
                Data = mapper.Map<List<GetItemStockDto>>(itemStoreLocation),
                // Message = itemStoreLocation.Message,
                // Status = itemStoreLocation.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemStockDto>>> TransformationItems(string restaurantId, string storeLocationId)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetItemStockDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var storeLocation = await _repositoryManager.StoreLocation.GetStoreLocation(storeLocationId, false);
            if (storeLocation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetItemStockDto>>()
                {
                    Message = "Store Location Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var itemStoreLocation = _repositoryManager.ItemStoreLocation
                .TransformationItems(restaurantId, storeLocationId, false);

            return new ServiceResponseModel<List<GetItemStockDto>>()
            {
                Data = mapper.Map<List<GetItemStockDto>>(itemStoreLocation),
                // Message = itemStoreLocation.Message,
                // Status = itemStoreLocation.Status
            };
        }

        public async Task<ServiceResponseModel<bool>> TakeStock(string restaurantId)
        {
            var stockLog = await _repositoryManager.StockMovementLog.ListAllStockMovementLog(true)
            .Include(c => c.StoreLocation)
            .Include(c => c.Item)
            .Where(c => c.IsSettled == true)
            .Where(c => c.RestaurantId == restaurantId)
            .ToListAsync();

            var toDelete = new List<StockMovementLog>();
            var fCost = new List<FoodCost>();
            var shift = new List<InventoryShift>();
            var dLog = new List<DeductionLog>();

            var stockGroup = stockLog.GroupBy(c => new { c.StoreLocation, c.Item });

            foreach (var log in stockLog)
            {
                var item = await _repositoryManager.ItemStoreLocation.GetByItemId(log.StoreLocationId, log.ItemId, true);
                if (item.Status != ResponseStatus.Success)
                {
                    continue;
                }

                if (log.Type == StockMovement.Remove && log.Description != "Stock Transfer")
                {
                    var inventoryShift = new InventoryShift()
                    {
                        Activity = StockActions.StockDeduction,
                        Reason = log.Description,
                        RestaurantId = log.RestaurantId,
                        ItemId = log.ItemId,
                        UnitOfMeasurementId = log.UnitOfMeasurementId,
                        OpeningQuantity = log.OpeningQuantity,
                        Purchase = 0,
                        Received = 0,
                        ClosingExpected = log.OpeningQuantity - log.Quantity,
                        StoreLocationId = log.StoreLocationId,
                        TransferIn = 0,
                        TransferOut = 0,
                        QuantitySold = log.Quantity,

                    };

                    shift.Add(inventoryShift);


                    //await _repositoryManager.InventoryShift.AddInventoryShift(inventoryShift, true);

                    var foodCost = new FoodCost()
                    {
                        Activity = StockActions.StockDeduction,
                        Reason = $"Stock Deduction through Sale",
                        RestaurantId = log.RestaurantId,
                        ItemId = log.ItemId,
                        UnitOfMeasurementId = log.UnitOfMeasurementId,
                        OpeningQuantity = log.OpeningQuantity,
                        ClosingExpected = log.OpeningQuantity - log.Quantity,
                        StoreLocationId = log.StoreLocationId,
                        TransferIn = 0,
                        TransferOut = 0,
                        ActualCost = log.Item.CostPrice,
                        TotalAmountSold = log.Price,
                        QuantitySold = log.Quantity,
                        PricePerItem = (double)log.Item.SellingPrice,
                        PricePerUnit = (double)log.Item.CostPrice,

                    };

                    //await _repositoryManager.FoodCost.AddFoodCost(foodCost, true);
                    fCost.Add(foodCost);

                }

                if (log.Type == StockMovement.Remove)
                {
                    var deductLog = new DeductionLog()
                    {
                        Activity = StockActions.StockDeduction,
                        RestaurantId = log.RestaurantId,
                        ItemId = log.ItemId,
                        QuantityDeducted = log.Quantity,
                        QuantityAdded = 0,
                        Reason = log.Description,
                        OpeningQuantity = log.OpeningQuantity,
                        ClosingQuantity = log.OpeningQuantity - log.Quantity,
                        UnitOfMeasurementId = log.UnitOfMeasurementId,
                        StoreLocationId = log.StoreLocationId,
                        OriginLocationId = log.StoreLocationId
                    };

                    //await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);
                    dLog.Add(deductLog);
                }

                else if (log.Type == StockMovement.Add)
                {
                    var deductLog = new DeductionLog()
                    {
                        Activity = StockActions.StockAddition,
                        RestaurantId = log.RestaurantId,
                        ItemId = log.ItemId,
                        QuantityAdded = log.Quantity,
                        QuantityDeducted = 0,
                        Reason = log.Description,
                        OpeningQuantity = log.OpeningQuantity,
                        ClosingQuantity = log.OpeningQuantity + log.Quantity,
                        UnitOfMeasurementId = log.UnitOfMeasurementId,
                        StoreLocationId = log.StoreLocationId,
                        OriginLocationId = log.StoreLocationId
                    };

                    //await _repositoryManager.DeductionLog.AddDeductionLog(deductLog, true);
                    dLog.Add(deductLog);
                }

            }


            foreach (var _stock in stockGroup)
            {
                var item = await _repositoryManager.ItemStoreLocation.GetByItemId(_stock.Key.StoreLocation.Id, _stock.Key.Item.Id, true);
                if (item.Status != ResponseStatus.Success)
                {
                    continue;
                }



                //item.Data.LastModifiedDate = DateTime.UtcNow;

                var addQuantity = _stock.Where(c => c.Type == StockMovement.Add).Sum(c => c.Quantity);
                var removeQuantity = _stock.Where(c => c.Type == StockMovement.Remove).Sum(c => c.Quantity);

                var diff = addQuantity - removeQuantity;
                var abs = Math.Abs(diff);

                if (diff > 0)
                {
                    await _repositoryManager.ItemStoreLocation.AddStock(item.Data, abs, true);

                }
                else
                {
                    await _repositoryManager.ItemStoreLocation.RemoveStock(item.Data, abs, true);

                }

                toDelete.AddRange(_stock);

            }

            var costUp = await _repositoryManager.FoodCost.AddFoodCosts(fCost, true);

            var shiftUp = await _repositoryManager.InventoryShift.AddInventoryShifts(shift, true);

            var logUp = await _repositoryManager.DeductionLog.AddDeductionLogs(dLog, true);

            var deleteResult = await _repositoryManager.StockMovementLog.DeleteStock(stockLog);
            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };


        }

        public async Task<ServiceResponseModel<bool>> LowStockNotif(string restaurantId)
        {
            var staffs = _repositoryManager.Staff.ListAllStaff(false)
            .Where(c => c.RestaurantId == restaurantId & c.IsActive == true)
            .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
            .ToList();

            var emailReceivers = new List<Staff>();

            foreach (var staff in staffs)
            {
                // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                    restaurantId, false);

                if (getClaimsResult.Data.Any(c => c.Claim.Name == "RECEIVE_STOCK_ALERTS"))
                {
                    emailReceivers.Add(staff);
                }


            }

            foreach (var receiver in emailReceivers)
            {
                var prim = await _repositoryManager.StoreLocation.ListStoreLocation(false)
                .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == receiver.RevenueCenterId);

                if (prim != null)
                {
                    var stockItems = _repositoryManager.ItemStoreLocation
                    .ListItemStock(restaurantId, prim.Id, null, false)
                    .Where(c => c.IsActive == true && c.Item.IsActive == true && c.StoreLocation.IsActive == true)
                    .OrderBy(c => c.StoreLocation.Name)
                    .ToList();

                    var toAdd = new List<ItemStoreLocation>();

                    foreach (var item in stockItems)
                    {
                        if (item.AvailableQuantity <= item.ThresholdQuantity)
                        {
                            toAdd.Add(item);
                        }
                    }

                    // Create Excel file
                    byte[] excelBytes;
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Low Stock Items");

                        // Add headers
                        worksheet.Cell(1, 1).Value = "No.";
                        worksheet.Cell(1, 2).Value = "Item Name";
                        worksheet.Cell(1, 3).Value = "Store Location";
                        worksheet.Cell(1, 4).Value = "Available Qty";

                        // Style headers
                        var headerRow = worksheet.Row(1);
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

                        // Add data
                        for (int i = 0; i < toAdd.Count; i++)
                        {
                            var rowIndex = i + 2;
                            worksheet.Cell(rowIndex, 1).Value = i + 1;
                            worksheet.Cell(rowIndex, 2).Value = toAdd[i].Item.Name;
                            worksheet.Cell(rowIndex, 3).Value = toAdd[i].StoreLocation.Name;
                            worksheet.Cell(rowIndex, 4).Value = toAdd[i].AvailableQuantity;
                        }

                        // Auto-fit columns
                        worksheet.Columns().AdjustToContents();

                        // Convert to bytes
                        using (var ms = new MemoryStream())
                        {
                            workbook.SaveAs(ms);
                            excelBytes = ms.ToArray();
                        }
                    }

                    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    // Convert byte array to IFormFile
                    var fileName = $"LowStockItems_{timestamp}.xlsx";
                    var formFile = new FormFile(
                        new MemoryStream(excelBytes),
                        0,
                        excelBytes.Length,
                        "Excel",
                        fileName
                    );
                    await _commsService.SendEmailWithAttachmentV2(new SendEmailWithAttachmentsDto()
                    {
                        Message = $"Hi {receiver.FirstName},\n\n" +
                                "Find attached the stock report for items below their threshold quantities, with their current quantity in the inventory unit of measurement.:\n\n" +
                                //$"{}\n\n" +
                                "Please login to review and take necessary action.\n\n" +
                                "Thank You",
                        Subject = "Stock Count Notification",
                        ReciepeintAddress = receiver.Email,
                        IsHtml = false,
                        // Attachments = new List<EmailAttachment>
                        // {
                        //     new EmailAttachment
                        //     {
                        //         FileName = $"LowStockItems_{timestamp}.xlsx",
                        //         Content = excelBytes,
                        //         ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                        //     }
                        // },
                        Files = new List<IFormFile>() { formFile }
                    });


                }
                else
                {
                    continue;
                }


            }



            //var file = await FileUtil.ConvertToIForm(excelBytes);


            // email receivers by claim 
            // if (emailReceivers is not null)
            // {

            // }

            return new ServiceResponseModel<bool>()
            {
                Message = "Ok"
            };


        }


        public async Task<ServiceResponseModel<bool>> AdminLowStockNotif(string restaurantId)
        {
            var staffs = _repositoryManager.Staff.ListAllStaff(false)
            .Where(c => c.RestaurantId == restaurantId & c.IsActive == true)
            .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
            .ToList();

            var emailReceivers = new List<Staff>();

            foreach (var staff in staffs)
            {
                // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                    restaurantId, false);

                if (getClaimsResult.Data.Any(c => c.Claim.Name == "ADMIN_STOCK_ALERTS"))
                {
                    emailReceivers.Add(staff);
                }


            }

            foreach (var receiver in emailReceivers)
            {
                
                    var stockItems = _repositoryManager.ItemStoreLocation
                    .ListItemStock(restaurantId, null, null, false)
                    .Where(c => c.IsActive == true && c.Item.IsActive == true && c.StoreLocation.IsActive == true)
                    .OrderBy(c => c.StoreLocation.Name)
                    .ToList();

                    var toAdd = new List<ItemStoreLocation>();

                    // foreach (var item in stockItems)
                    // {
                    //     if (item.AvailableQuantity <= item.ThresholdQuantity)
                    //     {
                    //         toAdd.Add(item);
                    //     }
                    // }

                    toAdd.AddRange(stockItems);

                    // Create Excel file
                    byte[] excelBytes;
                    using (var workbook = new XLWorkbook())
                    {
                    //var worksheet = workbook.Worksheets.Add("Low Stock Items");
                    var locationGroup = toAdd.GroupBy(c => c.StoreLocation.Name);
                    foreach(var location in locationGroup)
                    {
                        var key = "";
                        if (location.Key.Length >= 31)
                            {
                               key = SmartTruncate(location.Key);
                            }
                        else
                            {
                                key = location.Key;
                            }

                        var locWorksheet = workbook.Worksheets.Add(key);
                        


                        // Add headers
                        locWorksheet.Cell(1, 1).Value = "No.";
                        locWorksheet.Cell(1, 2).Value = "Item Name";
                        locWorksheet.Cell(1, 3).Value = "Available Qty";
                        locWorksheet.Cell(1, 4).Value = "IUOM";
                        locWorksheet.Cell(1, 5).Value = "UOM";

                        // Style headers
                        var headerRow = locWorksheet.Row(1);
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

                        // Sort items alphabetically by Item.Name

                        var sortedItems = location.OrderBy(l => l.Item.Name).ToList();

                        // Add data
                        for (int i = 0; i < sortedItems.Count; i++)
                        {
                            var rowIndex = i + 2;
                            var loc = sortedItems[i];
                            var itemName = loc.Item.Name;

                            if (itemName.Length >= 31)
                            {
                                itemName = SmartTruncate(itemName);
                            }

                            locWorksheet.Cell(rowIndex, 1).Value = i + 1;
                            locWorksheet.Cell(rowIndex, 2).Value = itemName;
                            locWorksheet.Cell(rowIndex, 3).Value = loc.AvailableQuantity;
                            locWorksheet.Cell(rowIndex, 4).Value = loc.Item.InventoryUOM.Name;
                            locWorksheet.Cell(rowIndex, 5).Value = loc.Item.UnitOfMeasurement.Name;
                        }

                        // Auto-fit columns
                        locWorksheet.Columns().AdjustToContents();
                    }

                    // Convert to bytes
                    using (var ms = new MemoryStream())
                    {
                        workbook.SaveAs(ms);
                        excelBytes = ms.ToArray();
                    }
                }

                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                // Convert byte array to IFormFile
                var fileName = $"FullStockCount_{timestamp}.xlsx";
                var formFile = new FormFile(
                    new MemoryStream(excelBytes),
                    0,
                    excelBytes.Length,
                    "Excel",
                    fileName
                );
                await _commsService.SendEmailWithAttachmentV2(new SendEmailWithAttachmentsDto()
                {
                    Message = $"Hi {receiver.FirstName},\n\n" +
                                "Find attached the stock report for all items, with their current quantity in the inventory unit of measurement.:\n\n" +
                                //$"{}\n\n" +
                                "Please login to review and take necessary action.\n\n" +
                                "Thank You",
                        Subject = "Full Stock Count Notification",
                        ReciepeintAddress = receiver.Email,
                        IsHtml = false,
                        // Attachments = new List<EmailAttachment>
                        // {
                        //     new EmailAttachment
                        //     {
                        //         FileName = $"LowStockItems_{timestamp}.xlsx",
                        //         Content = excelBytes,
                        //         ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                        //     }
                        // },
                        Files = new List<IFormFile>() { formFile }
                    });


                //}
                // else
                // {
                //     continue;
                // }


            }



            //var file = await FileUtil.ConvertToIForm(excelBytes);


            // email receivers by claim 
            // if (emailReceivers is not null)
            // {

            // }

            return new ServiceResponseModel<bool>()
            {
                Message = "Ok"
            };


        }

        public string SmartTruncate(string name, int maxLength = 31)
                            {
                                if (name.Length <= maxLength)
                                    return name;
                                
                                return name.Substring(0, maxLength - 7) + "...";
                            }

        public async Task<ServiceResponseModel<GetItemStoreLocationDto>> GetItemStoreLocation(string itemStoreLocationId, bool trackChanges)
        {
            var result = await _repositoryManager.ItemStoreLocation.GetItemStoreLocation(itemStoreLocationId, trackChanges);

            return new ServiceResponseModel<GetItemStoreLocationDto>()
            {
                Data = mapper.Map<GetItemStoreLocationDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemStoreLocationDto>> ToggleItemStoreLocation(string itemStoreLocationId)
        {
            var checkForItemStoreLocation = await _repositoryManager.ItemStoreLocation.GetItemStoreLocation(itemStoreLocationId, true);

            if (checkForItemStoreLocation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemStoreLocationDto>()
                {
                    Message = "ItemStoreLocation not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItemStoreLocation.Data.IsActive = !checkForItemStoreLocation.Data.IsActive;
            var updateResult = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(checkForItemStoreLocation.Data, true);

            return new ServiceResponseModel<GetItemStoreLocationDto>()
            {
                Data = mapper.Map<GetItemStoreLocationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemStoreLocationDto>> UpdateItemStoreLocation(string ItemStoreLocationId, UpdateItemStoreLocationDto model)
        {
            var checkForItemStoreLocation = await _repositoryManager.ItemStoreLocation.GetItemStoreLocation(ItemStoreLocationId, true);

            if (checkForItemStoreLocation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemStoreLocationDto>()
                {
                    Message = "ItemStoreLocation does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //checkForItemStoreLocation.Data.AvailableQuantity = model.StockTakeQuantity;
            checkForItemStoreLocation.Data.ThresholdQuantity = model.ThresholdQuantity;
            checkForItemStoreLocation.Data.LastModifiedDate = DateTime.UtcNow;



            var updateResult = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(checkForItemStoreLocation.Data, true);


            return new ServiceResponseModel<GetItemStoreLocationDto>()
            {
                Data = mapper.Map<GetItemStoreLocationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        // public async Task StockTakeCron()
        // {
        //     string cronExpression = Cron.Daily(22);
        //     await Task.Run(() =>  RecurringJob.AddOrUpdate<ItemStoreLocationService> ("TakeStock", c => c.TakeStock(), cronExpression));
        // }


        //Background job to send low stock notifications by 7AM
        public async ValueTask InitilizeStockNotif(string restaurantId, int minute = 0)
        {
            var cronExpression = Cron.Daily(7, 0);
            await Task.Run(() => RecurringJob.AddOrUpdate<IItemStoreLocationService>("LowStockNotif",
                    c => c.LowStockNotif(restaurantId), cronExpression));
        }

        public async Task InitilizeStockTakeCron(string restaurantId, int minute = 0)
        {
            await Task.Run(() => RecurringJob.AddOrUpdate<IItemStoreLocationService>("StockUpdate", c => c.TakeStock(restaurantId), $"*/{minute} * * * *"));
        }
        public async Task InitilizeStockTakeCron(string restaurantId)
        {
            await Task.Run(() => BackgroundJob.Enqueue(() => TakeStock(restaurantId)));
        }

        public async Task<ServiceResponseModel<List<CheckUOM>>> CheckIUOM(string restaurantId, string revCenterId, bool trackChanges)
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


            // var prim = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            // .FirstOrDefaultAsync(c => c.IsPrimary == true && c.RevenueCenterId == revCenterId);
            // if (prim is null)
            // {
            //     return new ServiceResponseModel<List<CheckUOM>>()
            //     {
            //         Message = "RevenueCenter Does not have a primary Store Location",
            //         Status = ResponseStatus.Failed
            //     };
            // }


            var stockItems = _repositoryManager.ItemStoreLocation
            .ListItemStock(restaurantId, null, null, false)
            .Where(c => c.IsActive == true && c.Item.IsActive == true)
            .ToList();

            //var items = await _repositoryManager.Item.GetAllItemsByRestaurant(restaurantId, true, trackChanges);

            var toAdd = new List<CheckUOM>();

            foreach (var item in stockItems)
            {
                var check = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                if (item.UnitOfMeasurementId != check.Data.InventoryUOMId)
                {
                    toAdd.Add(new CheckUOM
                    {
                        IUom = check.Data.InventoryUOM.Name,
                        CurrentUom = item.UnitOfMeasurement.Name,
                        ChangeUom = check.Data.InventoryUOM.Name,
                        Name = check.Data.Name

                    });
                }
            }

            // foreach (var stockItem in items.Data)
            //     {
            //         if(stockItem.ItemGroup != ItemGroup.Recipe.ToString())
            //         {
            //             if (stockItem.InventoryUOMId == null)
            //             {
            //                 toAdd.Add(stockItem);
            //             }

            //         }

            //     }

            return new ServiceResponseModel<List<CheckUOM>>()
            {
                Data = toAdd,
                Message = "Success",
                Status = ResponseStatus.Success
            };


        }

        public async Task<ServiceResponseModel<List<GetItemStoreLocationDto>>> FixLocation(string restaurantId, string locationId)
        {

            // var stockItems = _repositoryManager.ItemStoreLocation
            // .ListItemStock(restaurantId, locationId, null, false)
            // .Where(c => c.IsActive == true && c.Item.IsActive == true)
            // .ToList();

            var stockItems = await _repositoryManager.ItemStoreLocation.GetAllItemStoreLocations(restaurantId, locationId, true);

            var toAdd = new List<ItemStoreLocation>();

            foreach (var item in stockItems.Data)
            {
                var check = await _repositoryManager.Item.GetItem(item.ItemId, true);

                if (item.UnitOfMeasurementId != check.Data.InventoryUOMId)
                {
                    item.UnitOfMeasurementId = check.Data.InventoryUOMId;

                    toAdd.Add(item);
                }
                else
                {
                    continue;
                }
            }


            var updateResult = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocations(toAdd, true);


            return new ServiceResponseModel<List<GetItemStoreLocationDto>>()
            {
                //Data = mapper.Map<GetItemStoreLocationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
        
        public async Task<ServiceResponseModel<List<GetItemStoreLocationDto>>> FixIUom(string restaurantId, string revCenterId)
        {

            var stockItems = await _repositoryManager.Item.GetAllItemsByRestaurant(restaurantId, true, true);
            //var locationItems = await _repositoryManager.ItemStoreLocation.GetAllItemStoreLocations(restaurantId, locationId, true);

            var toAdd = new List<Item>();

            foreach(var item in stockItems.Data)
            {
                //var check = await _repositoryManager.Item.GetItem(item.Id, true);

                if (item.InventoryUOM != null && item.InventoryUOM.Name.ToLower().Contains("pack of"))
                {
                    item.InventoryUOMId = "22b3823a-150e-4d1a-824d-7f685af9a220";
                    toAdd.Add(item);
                }

            }


            var updateResult = await _repositoryManager.Item.UpdateItems(toAdd, true);


            return new ServiceResponseModel<List<GetItemStoreLocationDto>>()
            {
                //Data = mapper.Map<GetItemStoreLocationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

    }
}
