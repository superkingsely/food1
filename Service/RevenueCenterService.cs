using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RevenueCenterService : IRevenueCenterService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICommsService _commsService;
        private readonly IMapper mapper;

        public RevenueCenterService(IRepositoryManager repositoryManager, ICommsService commsService, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _commsService = commsService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetRevenueCenterDto>> AddRevenueCenter(AddRevenueCenterDto revenueCenterDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(revenueCenterDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRevenueCenterDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var rev = await _repositoryManager.RevenueCenter.GetRevByName(revenueCenterDto.Name.Trim(), revenueCenterDto.RestaurantId, trackChanges);
            if (rev.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetRevenueCenterDto>()
                {
                    Message = $"Revenue Center {revenueCenterDto.Name.Trim()} already exists",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenterToAdd = new RevenueCenter()
            {
                Name = revenueCenterDto.Name.Trim(),
                RestaurantId = revenueCenterDto.RestaurantId,
                Logo = revenueCenterDto.Logo,
                PhoneNumber = revenueCenterDto.PhoneNumber,
                State = revenueCenterDto.State,
                Address = revenueCenterDto.Address,
                PickUpAddress = revenueCenterDto.PickUpAddress,
                PickupAvailable = revenueCenterDto.PickupAvailable,
                StockControl = revenueCenterDto.StockControl,
                Packaging = revenueCenterDto.Packaging
                //ReceiptPrinter = revenueCenterDto.ReceiptPrinter
            };

            var createResult = await _repositoryManager.RevenueCenter
                .AddRevenueCenter(revenueCenterToAdd, trackChanges);

            if (createResult.Status == ResponseStatus.Success)
            {
                bool isActive = restaurant.Data.RestaurantSetting.ShowInActive;

                var revenueCenters = await _repositoryManager.RevenueCenter.GetAllRevenueCentersByRestaurant(restaurant.Data.Id, isActive, false);

                if(revenueCenters.Data.Count > 1)
                {
                    restaurant.Data.MultiRevCenter = true;
                    var updateResult = await _repositoryManager.Restaurant.UpdateRestaurant(restaurant.Data, true);
                }
                else
                {
                    restaurant.Data.MultiRevCenter = false;
                    var updateResult = await _repositoryManager.Restaurant.UpdateRestaurant(restaurant.Data, true);

                }

            }

            return new ServiceResponseModel<GetRevenueCenterDto>()
            {
                Data = mapper.Map<GetRevenueCenterDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetRevenueCenterDto>>> GetAllRevenueCenters()
        {
            var revenueCenters = await _repositoryManager.RevenueCenter
                .GetAllRevenueCenters(false);

            return new ServiceResponseModel<List<GetRevenueCenterDto>>()
            {
                Data = mapper.Map<List<GetRevenueCenterDto>>(revenueCenters.Data),
                Message = revenueCenters.Message,
                Status = revenueCenters.Status
            }; 
        }

        public async Task<ServiceResponseModel<List<GetRevenueCenterDto>>> GetAllRevenueCentersByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetRevenueCenterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            bool isActive = restaurant.Data.RestaurantSetting.ShowInActive;

            var revenueCenters = await _repositoryManager.RevenueCenter.GetAllRevenueCentersByRestaurant(restaurantId, isActive, false);

            return new ServiceResponseModel<List<GetRevenueCenterDto>>()
            {
                Data = mapper.Map<List<GetRevenueCenterDto>>(revenueCenters.Data),
                Message = revenueCenters.Message,
                Status = revenueCenters.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeRevenueCenterDto>>> GetOfficeRevCenters(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetOfficeRevenueCenterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            bool isActive = restaurant.Data.RestaurantSetting.ShowInActive;

            var revenueCenters = await _repositoryManager.RevenueCenter.GetAllRevenueCentersByRestaurant(restaurantId, isActive, false);


            var final = revenueCenters.Data.OrderByDescending(c => c.State);
            

            return new ServiceResponseModel<List<GetOfficeRevenueCenterDto>>()
            {
                Data = mapper.Map<List<GetOfficeRevenueCenterDto>>(final),
                Message = revenueCenters.Message,
                Status = revenueCenters.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetZenbedCenterDto>>> GetAllZendbedCentersByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetZenbedCenterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            bool isActive = restaurant.Data.RestaurantSetting.ShowInActive;

            var revenueCenters = await _repositoryManager.RevenueCenter.GetAllRevenueCentersByRestaurant(restaurantId, isActive, false);


            return new ServiceResponseModel<List<GetZenbedCenterDto>>()
            {
                Data = mapper.Map<List<GetZenbedCenterDto>>(revenueCenters.Data),
                Message = revenueCenters.Message,
                Status = revenueCenters.Status
            };
        }

        public async Task<ServiceResponseModel<GetRevenueCenterDto>> GetRevenueCenter(string revenueCenterId, bool trackChanges)
        {
            var result = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);

            return new ServiceResponseModel<GetRevenueCenterDto>()
            {
                Data = mapper.Map<GetRevenueCenterDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }
        public async Task<ServiceResponseModel<GetZenbedCenterDto>> GetZenbedCenter(string revenueCenterId, bool trackChanges)
        {
            var result = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);

            return new ServiceResponseModel<GetZenbedCenterDto>()
            {
                Data = mapper.Map<GetZenbedCenterDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetRevenueCenterDto>> ToggleRevenueCenter(string revenueCenterId)
        {
            var checkForRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, true);

            if (checkForRevenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRevenueCenterDto>()
                {
                    Message = "RevenueCenter not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRevenueCenter.Data.IsActive = !checkForRevenueCenter.Data.IsActive;
            var updateResult = await _repositoryManager.RevenueCenter.UpdateRevenueCenter(checkForRevenueCenter.Data, true);

            return new ServiceResponseModel<GetRevenueCenterDto>()
            {
                Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetRevenueCenterDto>> UpdateRevenueCenter(string userId, string RevenueCenterId, UpdateRevenueCenterDto model)
        {
            var user = await _repositoryManager.Staff.GetStaff(userId, true);
            {
                if (user.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetRevenueCenterDto>()
                    {
                        Message = "Staff not found",
                        Status = ResponseStatus.NotFound
                    };
                }
            }

            var checkForRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(RevenueCenterId, true);

            if (checkForRevenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRevenueCenterDto>()
                {
                    Message = "RevenueCenter does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRevenueCenter.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForRevenueCenter.Data.Name : model.Name;
            checkForRevenueCenter.Data.Logo = model.Logo;
            checkForRevenueCenter.Data.PhoneNumber = model.PhoneNumber;
            checkForRevenueCenter.Data.State = model.State;
            checkForRevenueCenter.Data.Address = model.Address;
            checkForRevenueCenter.Data.PickUpAddress = model.PickUpAddress;
            checkForRevenueCenter.Data.PickupAvailable = model.PickupAvailable;
            checkForRevenueCenter.Data.StockControl = model.StockControl;
            checkForRevenueCenter.Data.Packaging = model.Packaging;
            //checkForRevenueCenter.Data.ReceiptPrinter = model.ReceiptPrinter;

            var updateResult = await _repositoryManager.RevenueCenter.UpdateRevenueCenter(checkForRevenueCenter.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            {

                var staffs = _repositoryManager.Staff.ListAllStaff(false)
                .Where(c => c.RestaurantId == checkForRevenueCenter.Data.RestaurantId & c.IsActive == true)
                .Where(c => c.RoleName != Roles.Barista || c.RoleName != Roles.Bartender || c.RoleName != Roles.Cashier || c.RoleName != Roles.Waiter || c.RoleName != Roles.Waitress || c.RoleName != Roles.Chef)
                .ToList();

                var emailReceivers = new List<Staff>();

                foreach (var staff in staffs)
                {
                    // var getRoleResult =  await _repositoryManager.Role.GetUserRole(staff.RoleId, false);

                    var getClaimsResult = await _repositoryManager.RoleClaim.GetRoleClaimsByRoleAsync(staff.RoleId,
                        checkForRevenueCenter.Data.RestaurantId, false);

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
                                    $"Revenue Center Settings for {checkForRevenueCenter.Data.Name} have been changed by {user.Data.FirstName + " " + user.Data.LastName}",
                            Subject = "Rev Center Settings Notification",
                            ReciepeintAddress = emailReceiver.Email,
                            IsHtml = false
                        });
                    }
                }
                
                await _commsService.SendEmail(new SendEmailDto()
                        {
                            Message = $"Hi , \n\n" +
                                    $"Revenue Center Settings for {checkForRevenueCenter.Data.Name} have been changed by {user.Data.FirstName+" "+ user.Data.LastName}",
                            Subject = "Rev Center Settings Notification",
                            ReciepeintAddress = "malik@food-ease.io",
                            IsHtml = false
                        });

            }
            
            


            return new ServiceResponseModel<GetRevenueCenterDto>()
            {
                Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    
    
    public async Task<ServiceResponseModel<GetRevenueCenterDto>> AddToken(string revenueCenterId, List<AddDeviceTokenDto> tokens)
        {
            var checkForRevenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, true);

            if (checkForRevenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRevenueCenterDto>()
                {
                    Message = "RevenueCenter does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            //await _repositoryManager.DeviceToken.RemoveDeviceTokens(checkForRevenueCenter.Data.DeviceTokens);

            var tokenAdd = new List<DeviceToken> ();

            foreach(var token in tokens)
            {   
                
                    if (checkForRevenueCenter.Data.DeviceTokens.Any(c => c.Token == token.Token))
                    {
                        continue;
                    }

                    else
                    {
                        tokenAdd.Add(new DeviceToken
                        {
                            RevenueCenterId = checkForRevenueCenter.Data.Id,
                            Token = token.Token

                        });

                    }
                

            }

            //checkForRevenueCenter.Data.DeviceTokens = tokenAdd;

            if(tokenAdd.Count == 0)
            {
                return new ServiceResponseModel<GetRevenueCenterDto>()
                {
                    //Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
                    Message = "Success",
                    Status = ResponseStatus.Success
                };
            }

            var updateResult = await _repositoryManager.DeviceToken.AddTokens(tokenAdd);


            return new ServiceResponseModel<GetRevenueCenterDto>()
            {
                //Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
