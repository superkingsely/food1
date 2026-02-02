using AutoMapper;
using Contracts;
using CronEspresso.NETCore;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.SqlServer;
using static Entities.NonDbModels.DateTimeExtension;

namespace Service
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IWhatsappService _whatsappService;
        private readonly IClaimService _claimService;
        private readonly ICommsService _commsService;
        private readonly IMapper mapper;

        public RestaurantService(IRepositoryManager repositoryManager, IWhatsappService whatsappService, IClaimService claimService, ICommsService commsService, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _whatsappService = whatsappService;
            _claimService = claimService;
            _commsService = commsService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetRestaurantDto>> AddRestaurant(AddRestaurantDto restaurantDto, bool trackChanges)
        {
            //Do any validation here

            var restaurantToAdd = new Restaurant()
            {
                Name = restaurantDto.Name.Trim(),
                Description = restaurantDto.Description.Trim(),
                TaxExclusive = restaurantDto.TaxExclusive,
                Email = restaurantDto.Email,
                ContactNumber = restaurantDto.ContactNumber,
                KDSEnabled = restaurantDto.KDSEnabled,
                IsQuickService = restaurantDto.IsQuickService,
                isFineDining = restaurantDto.isFineDining,
                MultiRevCenter = restaurantDto.MultiRevCenter,
                HasWebsite = restaurantDto.HasWebsite,
                WebsiteUrl = restaurantDto.WebsiteUrl,
                CountryCode = restaurantDto.CountryCode,
                StartTime = restaurantDto.StartTime,
                EndTime = restaurantDto.EndTime,
                DeliveryEnd = restaurantDto.DeliveryEnd,
                WhatsappEnabled = restaurantDto.WhatsappEnabled,
                ThirdPartyDelivery = restaurantDto.ThirdPartyDelivery,
                AvgPrepTime = restaurantDto.AvgPrepTime,
                RestaurantType = restaurantDto.RestaurantType
            };

            var imgToAdd = new List<BannerImages>();

            foreach (var image in restaurantDto.BannerImages)
            {
                imgToAdd.Add(new BannerImages
                {
                    ImageUrl = image.ImageUrl

                });
            }

            restaurantToAdd.BannerImages = imgToAdd;

            var bnToAdd = new List<MobileImages>();

            foreach (var image in restaurantDto.MobileImages)
            {
                bnToAdd.Add( new MobileImages
                {
                    ImageUrl = image.ImageUrl

                });
            }

            restaurantToAdd.MobileImages = bnToAdd;


            var itmToAdd = new List<FeatureItems>();

            foreach(var item in restaurantDto.FeatureItems)
            {
                itmToAdd.Add(new FeatureItems
                {
                    ItemId = item.ItemId,
                    ItemClassId = item.ItemClassId,
                    Description = item.Description

                });
            }

            restaurantToAdd.FeatureItems = itmToAdd;

            var hrsToAdd = new List<OpeningHours>();

            foreach(var item in restaurantDto.OpeningHours)
            {
                hrsToAdd.Add(new OpeningHours
                {
                    Day = item.Day,
                    StartTime = item.StartTime,
                    EndTime = item.EndTime

                });
            }

            restaurantToAdd.OpeningHours = hrsToAdd;

            var createResult = await _repositoryManager.Restaurant
                .AddRestaurant(restaurantToAdd, trackChanges);

                if (createResult.Status == ResponseStatus.Success)
                {
                    //var rolesToAdd = new List<string>();
                    await _repositoryManager.RestaurantSetting.AddRestaurantSetting(new RestaurantSetting() { RestaurantId = createResult.Data.Id }, trackChanges);
                    var role = await _repositoryManager.Role.AddUserRole(new UserRole() {RestaurantId = createResult.Data.Id, Alias = "Super Admin", Name = "Super Admin"}, trackChanges);
                    var addClaim = await _claimService.AddDefaultClaims(createResult.Data.Id, role.Data.Id);
                    //var role1 = await _repositoryManager.Role.AddUserRole(new UserRole() {RestaurantId = createResult.Data.Id, Alias = "Cashier", Name = "Cashier"}, trackChanges);

                    //rolesToAdd.Add(role.Data.Id);
                    //rolesToAdd.Add(role1.Data.Id);

                    // foreach(var roleId in rolesToAdd)
                    // {
                    //    var addClaim = await _claimService.AddDefaultClaims(createResult.Data.Id, roleId);
                    //    if (addClaim.Status != ResponseStatus.Success)
                    //    {
                    //         return new ServiceResponseModel<GetRestaurantDto>()
                    //         {
                    //             //Data = mapper.Map<GetRestaurantDto>(createResult.Data),
                    //             Message = $"Failed To Add Claims To Role {roleId}",
                    //             Status = ResponseStatus.Failed
                    //         };
                    //     }

                    // }

                    
                }

            return new ServiceResponseModel<GetRestaurantDto>()
            {
                //Data = new GetRestaurantDto()
                //{
                //    Description = createResult.Data?.Description,
                //    Name = createResult.Data?.Name,
                //    Id = createResult.Data?.Id
                //},
                Data = mapper.Map<GetRestaurantDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemDtoV2>>> AddFeaturedItems(string restaurantId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            // var items = await _repositoryManager.Item
            //     .WhatsappItems(restaurantId, setting.ShowInActive, trackChanges);
            var revs = new List<string>();
            
               

                foreach (var item in res.Data.FeatureItems)
                {
                    
                    revs.Add(item.ItemId);
                    
                }

            var catalogs = new AddWhatsappFeatureItems()
            {
                RetailerIds = revs
            };


            var result = await _whatsappService.AddFeaturedItems(res.Data.BusinessId, catalogs);

            return new ServiceResponseModel<List<GetOfficeItemDtoV2>>()
            {
                //Data = mapper.Map<List<GetOfficeItemDtoV2>>(items.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetRestaurantDto>>> GetAllRestaurants()
        {
            var restaurants = await _repositoryManager.Restaurant
                .GetAllRestaurants(false);

            return new ServiceResponseModel<List<GetRestaurantDto>>()
            {
                //Data = restaurants.Data.Select(c => new GetRestaurantDto()
                //{
                //    Description = c.Description,
                //    Id = c.Id,
                //    Name = c.Name
                //}).ToList(),
                Data = mapper.Map<List<GetRestaurantDto>>(restaurants.Data),
                Message = restaurants.Message,
                Status = restaurants.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetWhatsappResDto>>> GetWhatsappRestaurants()
        {
            var restaurants = await _repositoryManager.Restaurant
                .GetWhatsappRestaurants(false);
    
            return new ServiceResponseModel<List<GetWhatsappResDto>>()
            {
                Data = mapper.Map<List<GetWhatsappResDto>>(restaurants.Data),
                Message = restaurants.Message,
                Status = restaurants.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantDto>> GetRestaurant(string restaurantId, bool trackChanges)
        {
            var result = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);

            return new ServiceResponseModel<GetRestaurantDto>()
            {
                //Data = new GetRestaurantDto()
                //{
                //    Description = result.Data?.Description,
                //    Name = result.Data?.Name,
                //    Id = result.Data?.Id
                //},
                Data = mapper.Map<GetRestaurantDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetWhatsappRestaurantDto>> GetFeaturedItems(string restaurantId, bool trackChanges)
        {
            var result = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);

            return new ServiceResponseModel<GetWhatsappRestaurantDto>()
            {
                Data = mapper.Map<GetWhatsappRestaurantDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantDto>> ToggleRestaurant(string restaurantId)
        {
            var checkForRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, true);

            if(checkForRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantDto>()
                {
                    Message = "restaurant not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRestaurant.Data.IsActive = !checkForRestaurant.Data.IsActive;
            var updateResult = await _repositoryManager.Restaurant.UpdateRestaurant(checkForRestaurant.Data, true);

            return new ServiceResponseModel<GetRestaurantDto>()
            {
                //Data = new GetRestaurantDto()
                //{
                //    Description = updateResult.Data?.Description,
                //    Name = updateResult.Data?.Name,
                //    Id = updateResult.Data?.Id
                //},
                Data = mapper.Map<GetRestaurantDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantDto>> UpdateRestaurant(string userId, string restaurantId, UpdateRestaurantDto model)
        {
            var user = await _repositoryManager.Staff.GetStaff(userId, true);
            {
                if (user.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetRestaurantDto>()
                    {
                        Message = "Staff not found",
                        Status = ResponseStatus.NotFound
                    };
                }
            }

            var checkForRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, true);

            if(checkForRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantDto>()
                {
                    Message = "Restaurant does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRestaurant.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForRestaurant.Data.Name : model.Name;
            checkForRestaurant.Data.Description = String.IsNullOrWhiteSpace(model.Description) ? checkForRestaurant.Data.Description : model.Description;
            checkForRestaurant.Data.KDSEnabled = model.KDSEnabled;
            checkForRestaurant.Data.IsQuickService = model.IsQuickService;
            checkForRestaurant.Data.MultiRevCenter = model.MultiRevCenter;
            checkForRestaurant.Data.isFineDining = model.isFineDining;
            checkForRestaurant.Data.Email = model.Email;
            checkForRestaurant.Data.ContactNumber = model.ContactNumber;
            checkForRestaurant.Data.TaxExclusive = model.TaxExclusive;
            checkForRestaurant.Data.HasWebsite = model.HasWebsite;
            checkForRestaurant.Data.WebsiteUrl = model.WebsiteUrl;
            checkForRestaurant.Data.StartTime = model.StartTime;
            checkForRestaurant.Data.EndTime = model.EndTime;
            checkForRestaurant.Data.DeliveryEnd = model.DeliveryEnd;
            checkForRestaurant.Data.AvgPrepTime = model.AvgPrepTime;
            checkForRestaurant.Data.RestaurantType = model.RestaurantType;
            checkForRestaurant.Data.ThirdPartyDelivery = model.ThirdPartyDelivery;
            //checkForRestaurant.Data.WhatsappEnabled = model.WhatsappEnabled;
            //checkForRestaurant.Data.LoyaltyValue = model.LoyaltyValue;

            var imgsToDelete = await _repositoryManager.BannerImages.RemoveBannerImagess(checkForRestaurant.Data.BannerImages);
            
            var imgToAdd = new List<BannerImages>();

            foreach (var image in model.BannerImages)
            {
                imgToAdd.Add(new BannerImages
                {
                    ImageUrl = image.ImageUrl

                });
            }

            checkForRestaurant.Data.BannerImages = imgToAdd;

            var bnsToDelete = await _repositoryManager.MobileImages.RemoveMobileImages(checkForRestaurant.Data.MobileImages);
            
            var bnsToAdd = new List<MobileImages>();

            foreach (var image in model.MobileImages)
            {
                bnsToAdd.Add(new MobileImages
                {
                    ImageUrl = image.ImageUrl

                });
            }

            checkForRestaurant.Data.MobileImages = bnsToAdd;

            var itmsToDelete = await _repositoryManager.FeatureItems.RemoveFeatureItemss(checkForRestaurant.Data.FeatureItems);

            var itmToAdd = new List<FeatureItems>();

            foreach(var item in model.FeatureItems)
            {
                itmToAdd.Add(new FeatureItems
                {
                    ItemId = item.ItemId,
                    ItemClassId = item.ItemClassId,
                    Description = item.Description

                });
            }

            checkForRestaurant.Data.FeatureItems = itmToAdd;

            var hrsToDelete = await _repositoryManager.OpeningHours.RemoveOpeningHours(checkForRestaurant.Data.OpeningHours);

            var hrsToAdd = new List<OpeningHours>();

            foreach (var item in model.OpeningHours)
            {
                hrsToAdd.Add(new OpeningHours
                {
                    RestaurantId = checkForRestaurant.Data.Id,
                    Day = item.Day,
                    StartTime = item.StartTime,
                    EndTime = item.EndTime

                });
            }
            
            checkForRestaurant.Data.OpeningHours = hrsToAdd;

            var stockTeamsToDelete = await _repositoryManager.StockTeams.RemoveStockTeams(checkForRestaurant.Data.StockTeams);

            var stockTeamsToAdd = new List<StockTeams>();
            foreach (var item in model.StockTeams)
            {
                stockTeamsToAdd.Add(new StockTeams
                {
                    RestaurantId = checkForRestaurant.Data.Id,
                    TeamName = item.TeamName,
                    EmailRecipients = item.EmailRecipients

                });
            }

            checkForRestaurant.Data.StockTeams = stockTeamsToAdd;
            

            var updateResult = await _repositoryManager.Restaurant.UpdateRestaurant(checkForRestaurant.Data, true);

            if (updateResult.Status == ResponseStatus.Success)
            {

                if (updateResult.Data.FeatureItems.Count() <= 0 && updateResult.Data.WhatsappEnabled)
                {
                    var revs = new List<string>();
            

                    foreach (var item in updateResult.Data.FeatureItems)
                    {
                        
                        revs.Add(item.ItemId);
                        
                    }

                    var catalogs = new AddWhatsappFeatureItems()
                    {
                        RetailerIds = revs
                    };


                    var result = await _whatsappService.AddFeaturedItems(updateResult.Data.BusinessId, catalogs);
                }

                var staffs = _repositoryManager.Staff.ListAllStaff(false)
                .Where(c => c.RestaurantId == checkForRestaurant.Data.Id & c.IsActive == true)
                .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
                .ToList();

                var emailReceivers = new List<Staff>();

                foreach (var staff in staffs)
                {
                    // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                    var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                        checkForRestaurant.Data.Id, false);

                    if (getClaimsResult.Data.Any(c => c.Claim.Name == "ENABLE_STOCK"))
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
                                    $"Restaurant Settings have been changed by {user.Data.FirstName + " " + user.Data.LastName}",
                            Subject = "Restaurant Settings Notification",
                            ReciepeintAddress = emailReceiver.Email,
                            IsHtml = false
                        });
                    }
                }
                
                 await _commsService.SendEmail(new SendEmailDto()
                        {
                            Message = $"Hi , \n\n" +
                                    $"Restaurant Settings For {checkForRestaurant.Data.Name} have been changed by {user.Data.FirstName+" "+ user.Data.LastName}",
                            Subject = "Restaurant Settings Notification",
                            ReciepeintAddress = "malik@food-ease.io",
                            IsHtml = false
                        });

            }


            return new ServiceResponseModel<GetRestaurantDto>()
            {
                //Data = new GetRestaurantDto()
                //{
                //    Description = updateResult.Data?.Description,
                //    Name = updateResult.Data?.Name,
                //    Id = updateResult.Data?.Id
                //},
                Data = mapper.Map<GetRestaurantDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantDto>> UpdateRestaurantImage(string restaurantId, UpdateRestaurantImageDto model)
        {
            var checkForRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, true);

            if(checkForRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantDto>()
                {
                    Message = "Restaurant does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var imgsToDelete = await _repositoryManager.BannerImages.RemoveBannerImagess(checkForRestaurant.Data.BannerImages);
            
            var imgToAdd = new List<BannerImages>();

            foreach (var image in model.BannerImages)
            {
                imgToAdd.Add(new BannerImages
                {
                    ImageUrl = image.ImageUrl

                });
            }

            checkForRestaurant.Data.BannerImages = imgToAdd;

            var bnsToDelete = await _repositoryManager.MobileImages.RemoveMobileImages(checkForRestaurant.Data.MobileImages);
            
            var bnsToAdd = new List<MobileImages>();

            foreach (var image in model.MobileImages)
            {
                bnsToAdd.Add(new MobileImages
                {
                    ImageUrl = image.ImageUrl

                });
            }

            checkForRestaurant.Data.MobileImages = bnsToAdd;
            

            var updateResult = await _repositoryManager.Restaurant.UpdateRestaurant(checkForRestaurant.Data, true);


            return new ServiceResponseModel<GetRestaurantDto>()
            {
                //Data = new GetRestaurantDto()
                //{
                //    Description = updateResult.Data?.Description,
                //    Name = updateResult.Data?.Name,
                //    Id = updateResult.Data?.Id
                //},
                Data = mapper.Map<GetRestaurantDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantDto>> DisableKDS(string restaurantId)
        {
            var checkForRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, true);

            if (checkForRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantDto>()
                {
                    Message = "Restaurant does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRestaurant.Data.KDSEnabled = false;

            var updateResult = await _repositoryManager.Restaurant.UpdateRestaurant(checkForRestaurant.Data, true);


            return new ServiceResponseModel<GetRestaurantDto>()
            {
                Data = mapper.Map<GetRestaurantDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
        
        public async Task<ServiceResponseModel<GetRestaurantDto>> WorkHours(string restaurantId)
        {
            var checkForRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, true);

            if (checkForRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantDto>()
                {
                    Message = "Restaurant does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var time = new TimeSpan(24, 00, 00);

            checkForRestaurant.Data.StartTime += time;
            checkForRestaurant.Data.EndTime += time;
            checkForRestaurant.Data.LastModifiedDate = DateTime.UtcNow;

            var updateResult = await _repositoryManager.Restaurant.UpdateRestaurant(checkForRestaurant.Data, true);


            return new ServiceResponseModel<GetRestaurantDto>()
            {
                Data = mapper.Map<GetRestaurantDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantDto>> ResInvoice(string restaurantId)
        {
            var checkForRestaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);

            if (checkForRestaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantDto>()
                {
                    Message = "Restaurant does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

             var bcc = new List<BCC>
             {
                 new BCC()
                 {
                    Name = "IreneOkafor",
                    Email = "irene@food-ease.io"

                 }
             };

            var firstOrder = await _repositoryManager.Order.RestaurantInvoice(restaurantId, false);
            if(firstOrder != null && firstOrder.Data.DateCreated <= DateTime.UtcNow.AddDays(-30))
            {

                
                var sendEmail = await _commsService.SendEmail(new SendEmailDto()
                    {
                        Message = $"Good Day, \n\n" +
                                  $"This is an Invoice Notification for this restaurant{checkForRestaurant.Data.Name}" +
                                  $"It has been 30 Days since their first order " + 
                                  $"Thank You",
                        Subject = "Invoice Notification",
                        ReciepeintAddress = "support@food-ease.io ",
                        Bcc = bcc,
                        IsHtml = false
                    });

                // if(sendEmail is true)
                // {
                //     checkForRestaurant.Data.  
                // }

                
                

            }
            
            var updateResult = await _repositoryManager.Restaurant.UpdateRestaurant(checkForRestaurant.Data, true);

            //updateResult


            return new ServiceResponseModel<GetRestaurantDto>()
            {
                Data = mapper.Map<GetRestaurantDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        private async Task<SubArray> GetRestaurantSubArrayMonthData(string month, Restaurant restaurant, IQueryable<Order> reports)
        {
            var monthIndex = Array.IndexOf(CalendarData.Months, month);
            return new SubArray()
            {
                Restaurant = restaurant.Name,
                Amount = await reports.Where(c => c.DateCreated.Month == (monthIndex + 1) && c.RestaurantId == restaurant.Id).SumAsync(d => d.TotalAmount)
            };
        }

        // private async Task<SubArray> GetRestaurantSubArrayWeekData(string weeks, Restaurant restaurant, IEnumerable<Order> weeklySales, DateTime todayDate)
        // {
        //     var weekIndex = Array.IndexOf(CalendarData.Weeks, weeks);
        //     DateTime startDate = new DateTime(todayDate.Year, 1, 1); // Start from the first week of the year
        //     DateTime endDate = startDate.AddDays(364); // End on the last day of the year
        //     return new SubArray()
        //     {
        //         Restaurant = restaurant.Name,
        //         Amount = await weeklySales.Where(c => c.DateCreated.Date == startDate.Date  && c.RestaurantId == restaurant.Id).SumAsync(d => d.TotalAmount)
        //     };
        // }

        private async Task<SubArray> GetRestaurantSubArrayDayData(string day, Restaurant restaurant, IEnumerable<Order> weeklySales)
        {
            var dayIndex = Array.IndexOf(CalendarData.Days, day);
            return new SubArray()
            {
                Restaurant = restaurant.Name,
                Amount = weeklySales.Where(c => c.DateCreated.ToString("ddd") == day && c.RestaurantId == restaurant.Id).Sum(d => d.TotalAmount)
            };
        }

        private async Task<SubArray> GetRestaurantSubArrayHourData(string hour, Restaurant restaurant, IEnumerable<IGrouping<string, Order>> daySales)
        {
            var dayIndex = Array.IndexOf(CalendarData.Hours, hour);
            return new SubArray()
            {
                Restaurant = restaurant.Name,
                Amount = daySales.Where(c => c.Key == hour).Sum(c => c.Where(d => d.RestaurantId == restaurant.Id).Sum(e => e.TotalAmount))
            };
        }

        // public async Task InitiateUpdateWrkHrs(string restaurantId)
        // {
        //     string cronExpression = Cron.Daily(4);
        //     await Task.Run(() =>  RecurringJob.AddOrUpdate<RestaurantService> ("ResolveSession", c => c.WorkHours( restaurantId), cronExpression));
        //     //await Task.Run(() => BackgroundJob.Enqueue(() => ResolveSession(sessionId, restaurantId, true)));
        // }
        public async Task InitiateUpdateWrkHrs(string restaurantId)
        {
            string cronExpression = CronGenerator.GenerateDailyCronExpression(new TimeSpan(04, 00, 00));
            await Task.Run(() => RecurringJob.AddOrUpdate<RestaurantService>("WrkHrsUpdate", c => c.WorkHours(restaurantId), $"{cronExpression.Substring(0, cronExpression.Length - 1)}"));
        }

        public async Task StopJobForWrkHrs()
        {
            await Task.Run(() => RecurringJob.RemoveIfExists("WrkHrsUpdate"));
        }

        public async Task<OfficeDashboardChart> NewGetDashboardSalesChart(DateTime todayDate, string restaurantId, string revenueCenterId)
        {
            DateTime weekStart = todayDate.StartOfWeek();
            DateTime weekEnd = weekStart.AddDays(6);

            DateTime startDate = new DateTime(todayDate.Year, 1, 1); // Start from the first week of the year
            DateTime endDate = startDate.AddDays(364); // End on the last day of the year

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);

            var reports = _repositoryManager.Order.ListAllSales(false)
            .Include(c => c.Restaurant)
            .Include(c => c.Items.Where(c => c.IsRefunded == false || c.Amount < 0))
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c =>
                                       c.DateCreated.Year == todayDate.Year
                                       && c.IsPaid == true
                                       && c.HasBeenRefunded == false
                                       && c.IsRefundOrder == false
                                       && (c.HasRefunds == false || c.TotalAmount < 0)
                                       && c.RestaurantId == restaurantId);

            var count = reports.Count();

            var revenue = await reports.Where(c => c.DateCreated.Date == todayDate.Date).SumAsync(c => c.TotalAmount);

            var chartMonths = new List<OfficeDashboardSubChart>();

            foreach (var month in CalendarData.Months)
            {
                List<SubArray> data = new List<SubArray>();

                data.Add(await GetRestaurantSubArrayMonthData(month, restaurant.Data, reports));

                chartMonths.Add(new OfficeDashboardSubChart()
                {
                    Period = month,
                    Data = data
                });
            }

            var weeklySales = reports.Where(c => c.DateCreated.Date >= weekStart.Date && c.DateCreated.Date <= weekEnd.Date).AsEnumerable();

            var chartWeeks = new List<OfficeDashboardSubChart>();

            //var test = EF.Functions.DateFromParts(weekStart.Year, weekStart.Month, weekStart.Day);

            // var weeks = reports.GroupBy(sale => new 
            // {
            //     Year = sale.DateCreated.Year,
            //     Week = EF.Functions.DateFromParts(sale.DateCreated.Year, sale.DateCreated.Month, sale.DateCreated.Day)
            // }).Select(g => new
            // {
            //     Year = g.Key.Year,
            //     Week = g.Key.Week,
            //     TotalSales = g.Sum(sale => sale.TotalAmount)
            // })
            // .OrderBy(result => result.Year)
            // .ThenBy(result => result.Week)
            // .ToList();

            // var toAdd = new List<WeekSales>();

            // foreach (var week in weeks)
            // {
            //     var data = new WeekSales()
            //     {
            //         Year = week.Year,
            //         Week = week.Week,
            //         TotalSales = week.TotalSales

            //     };

            //     toAdd.Add(data);

            // }



            // foreach (var week in CalendarData.Weeks)
            // {
            //     List<SubArray> data = new List<SubArray>();

            //     var salesbyWeek = reports.Where(c => c.DateCreated.Date >= startDate.Date && c.DateCreated.Date <= weekEnd.Date).AsEnumerable();

            //     data.Add(await GetRestaurantSubArrayWeekData(week, restaurant.Data, reports));

            //     chartWeeks.Add(new OfficeDashboardSubChart()
            //     {
            //         Period = week,
            //         Data = data
            //     });
            // }



            // while (startDate <= endDate)
            // {
            //     DateTime weekEn = startDate.AddDays(6);
            //     var SalesbyWeek = reports.Where(c => c.DateCreated.Date >= startDate.Date && c.DateCreated.Date <= weekEnd.Date).AsEnumerable();

            //     List<SubArray> data = new List<SubArray>();
                
            //     var weekDays = new List<OfficeDashboardSubChart>();
            //     foreach (var week in CalendarData.Weeks)
            //     {
            //         weekDays.Add(new OfficeDashboardSubChart()
            //         {
            //             Period = week,
            //             Data = SalesbyWeek.Where(c => c.DateCreated.ToString("ddd") == week).Sum(c => c.TotalAmount)
            //         });
            //     }

            //     allWeeksSales.Add(chartDays);
            //     startDate = weekEnd.AddDays(1);
            // }


            var chartDays = new List<OfficeDashboardSubChart>();
            foreach (var day in CalendarData.Days)
            {
                List<SubArray> data = new List<SubArray>();

                data.Add(await GetRestaurantSubArrayDayData(day, restaurant.Data, weeklySales));

                chartDays.Add(new OfficeDashboardSubChart()
                {
                    Period = day,
                    Data = data
                });
            }

            var dayTicketSales = reports.Where(c => c.DateCreated.Date == todayDate.Date).AsEnumerable().GroupBy(d => d.DateCreated.ToString("htt"));
            var chartHours = new List<OfficeDashboardSubChart>();
            foreach (var hour in CalendarData.Hours)
            {
                List<SubArray> data = new List<SubArray>();
                
                    data.Add(await GetRestaurantSubArrayHourData(hour, restaurant.Data, dayTicketSales));
                

                chartHours.Add(new OfficeDashboardSubChart()
                {
                    Period = hour,
                    Data = data
                });
            }

            var chartByCat = new List<OfficeDashboardSubChart>();
            foreach (var cat in CalendarData.ByCat)
            {
                List<SubArray> data = new List<SubArray>();
                
                    data.Add(await GetRestaurantSubArrayHourData(cat, restaurant.Data, dayTicketSales));
                

                chartByCat.Add(new OfficeDashboardSubChart()
                {
                    Period = cat,
                    Data = data
                });
            }

            var ttt = new OfficeDashboardChart()
            {
                MonthlySales = chartMonths,
                DailySales = chartHours,
                WeeklySales = chartDays,
                SalesByCatgory = chartByCat,
                Revenue = revenue
            };

            return ttt;

        }

        public async Task<NewOfficeDashboardChart> GetDashboardSalesChart(DateTime todayDate, string restaurantId, string revenueCenterId)
        {

            DateTime weekStart = todayDate.StartOfWeek();
            DateTime weekEnd = weekStart.AddDays(6);

            DateTime startDate = new DateTime(todayDate.Year, 1, 1); // Start from the first week of the year
            DateTime endDate = startDate.AddDays(364); // End on the last day of the year

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);

            var reports = _repositoryManager.Order.ListAllSales(false)
            .Include(c => c.Restaurant)
            .Include(c => c.Items.Where(c => c.IsRefunded == false || c.Amount < 0))
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c =>
                                       c.DateCreated.Year == todayDate.Year
                                       && c.IsPaid == true
                                       && c.HasBeenRefunded == false
                                       && c.IsRefundOrder == false
                                       && (c.HasRefunds == false || c.TotalAmount < 0)
                                       && c.RestaurantId == restaurantId);

            var count = reports.Count();

            var revenue = await reports.Where(c => c.DateCreated.Date == todayDate.Date).SumAsync(c => c.TotalAmount);

            var chartMonths = new List<NewDashboardChart>();
            foreach (var month in CalendarData.Months)
            {
                chartMonths.Add(new NewDashboardChart()
                {
                    Period = month,
                    Amount = await reports.Where(c => c.DateCreated.Month == (Array.IndexOf(CalendarData.Months, month) + 1)).SumAsync(d => d.TotalAmount)
                });
            }

            // var salesbyWeek = reports.Where(c => c.DateCreated.Date >= startDate.Date && c.DateCreated.Date <= weekEnd.Date).AsEnumerable();
            // var chartsbyWeek = new List<NewDashboardChart>();
            //  foreach (var week in CalendarData.Weeks)
            // {
            //     chartsbyWeek.Add(new NewDashboardChart()
            //     {
            //         Period = week,
            //         Amount = salesbyWeek.Where(c => c.DateCreated.ToString("ddd") == week).Sum(c => c.TotalAmount)
            //     });
            // }

            // var allWeeksSales = new List<List<NewDashboardChart>>();


            // while (startDate <= endDate)
            // {
            //     var salesByWeek = reports.Where(c => c.DateCreated.Date >= startDate.Date && c.DateCreated.Date <= weekEnd.Date).AsEnumerable();

            //     var chartsByWeek = new List<NewDashboardChart>();
            //     foreach (var week in CalendarData.Days)
            //     {
            //         chartsByWeek.Add(new NewDashboardChart()
            //         {
            //             Period = week,
            //             Amount = 0
            //         });
            //     }

            //     allWeeksSales.Add(chartsByWeek);
            //     startDate = weekEnd.AddDays(1);
            // }


            var weeklySales = reports.Where(c => c.DateCreated.Date >= weekStart.Date && c.DateCreated.Date <= weekEnd.Date).AsEnumerable();
            var chartDays = new List<NewDashboardChart>();
            foreach (var day in CalendarData.Days)
            {
                chartDays.Add(new NewDashboardChart()
                {
                    Period = day,
                    Amount = weeklySales.Where(c => c.DateCreated.ToString("ddd") == day).Sum(c => c.TotalAmount)
                });
            }

            var daySales = reports.Where(c => c.DateCreated.Date == todayDate.Date).AsEnumerable();
            var chartHours = new List<NewDashboardChart>();
            foreach (var hour in CalendarData.Hours)
            {
                chartHours.Add(new NewDashboardChart()
                {
                    Period = hour,
                    Amount = daySales.Where(c => c.DateCreated.ToString("htt") == hour).Sum(d => d.TotalAmount)

                });
            }

            var result = new NewOfficeDashboardChart()
            {
                MonthlySales = chartMonths,
                DailySales = chartHours,
                WeeklySales = chartDays,
                //SalesByWeek = allWeeksSales,
                Revenue = revenue
            };

            return result;
        }


        // public async Task<List<Stat>> Stats(string restaurantId, string revenueCenterId, int days = 365, DateGroupType group = DateGroupType.Week)
        // {
        //     var startDate = DateTime.Now.AddDays(-1 * days);

        //     var allStats = 
        //     _repositoryManager.Order.ListAllSales(false)
        //     .Include(c => c.Restaurant)
        //     .Include(c => c.Items.Where(c => c.IsRefunded == false || c.Amount < 0))
        //     .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
        //     .Where(c =>
        //                                c.DateCreated > startDate
        //                                && c.IsPaid == true
        //                                && c.HasBeenRefunded == false
        //                                && c.IsRefundOrder == false
        //                                && (c.HasRefunds == false || c.TotalAmount < 0)
        //                                && c.RestaurantId == restaurantId);

        //     var groupedStats =  GroupByDate(allStats, group, startDate);

        //     var combo = groupedStats.Select(x => new
        //         {
        //             x.Key,
        //             Count = x.Count()
        //         }).ToList();

        //     // var stats = groupedStats.Select(x => new
        //     //     {
        //     //         x.Key,
        //     //         Count = x.Count()
        //     //     })
        //     //     .ToList()
        //     //     .Select(x => new Stat
        //     //     {
        //     //         CreateDate = GetDate(group, x.Key.Value, startDate),
        //     //         Count = x.Count
        //     //     })
        //     //     .OrderBy(x => x.CreateDate)
        //     //     .ToList();

        //     var stats = combo.Select(c => new Stat()
        //     {
        //         CreateDate = GetDate(group, c.Key.Value, startDate),
        //         Count = c.Count

        //     }).ToList();

            

        //     return stats;
        // }

        // private List<IQueryable<IGrouping<int?, Order>>> GroupByDate(IQueryable<Order> products, DateGroupType group, DateTime? startDate)
        // {
        //     switch (group)
        //     {
        //         case DateGroupType.Week:
        //             return products.GroupBy(x => EF.Functions.DateDiffWeek(startDate, x.DateCreated)).ToList().AsEnumerable;

        //         // case DateGroupType.Week:
        //         //     return products.GroupBy(x => SqlFunctions.DateDiff("ww", startDate, x.DateCreated));

        //         // case DateGroupType.Month:
        //         //     return products.GroupBy(x => SqlFunctions.DateDiff("mm", startDate, x.DateCreated));

        //         // case DateGroupType.Quarter:
        //         //     return products.GroupBy(x => SqlFunctions.DateDiff("qq", startDate, x.DateCreated));

        //         // case DateGroupType.Year:
        //         //     return products.GroupBy(x => SqlFunctions.DateDiff("yy", startDate, x.DateCreated));

        //         default:
        //             throw new NotSupportedException($"Grouping by '{group}' is not supported");
        //     }
        // }

        // private DateTime GetDate(DateGroupType group, int diff, DateTime startDate)
        // {
        //     switch (group)
        //     {
        //         case DateGroupType.Day:
        //             return startDate.AddDays(diff);

        //         case DateGroupType.Week:
        //             return startDate.AddDays(diff * 7);

        //         case DateGroupType.Month:
        //             return startDate.AddMonths(diff);

        //         case DateGroupType.Quarter:
        //             return startDate.AddMonths(diff * 3);

        //         case DateGroupType.Year:
        //             return startDate.AddYears(diff);

        //         default:
        //             throw new NotSupportedException($"Grouping by '{group}' is not supported");
        //     }
        // }
    }
}
