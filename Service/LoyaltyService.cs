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
    public class LoyaltyService : ILoyaltyService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public LoyaltyService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetLoyaltyDto>> AddLoyalty(AddLoyaltyDto loyaltyDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(loyaltyDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetLoyaltyDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var loyaltyToAdd = new Loyalty()
            {
                RestaurantId = loyaltyDto.RestaurantId,
                //Name = loyaltyDto.Name,
                HasLimit = loyaltyDto.HasLimit,
                Limit = loyaltyDto.Limit,
                MinSpend = loyaltyDto.MinSpend,
                //ValidFrom = loyaltyDto.ValidFrom,
                //ValidTo = loyaltyDto.ValidTo,
                ExpiryDate = loyaltyDto.ExpiryDate

            };


            var createResult = await _repositoryManager.Loyalty
                .AddLoyalty(loyaltyToAdd, trackChanges);

            return new ServiceResponseModel<GetLoyaltyDto>()
            {
                Data = mapper.Map<GetLoyaltyDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetLoyaltyConfigDto>> AddLoyaltyConfig(AddLoyaltyConfigDto loyaltyDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(loyaltyDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetLoyaltyConfigDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var loyaltyToAdd = new LoyaltyConfig()
            {
                RestaurantId = loyaltyDto.RestaurantId,
                Name = loyaltyDto.Name,
                ValidFrom = loyaltyDto.ValidFrom,
                ValidTo = loyaltyDto.ValidTo,
                //LoyaltyValue = loyaltyDto.LoyaltyValue,

            };

            var revsToAdd = new List<LoyaltyRev>();

            foreach (var item in loyaltyDto.LoyaltyRev)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetLoyaltyConfigDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revsToAdd.Add(new LoyaltyRev()
                {
                   LoyaltyConfigId = loyaltyToAdd.Id,
                   RevenueCenterId = item.RevenueCenterId,
                   PointsToAllocate = item.PointsToAllocate,
                   LoyaltyValue = item.LoyaltyValue,
                   MinSpend = item.MinSpend,
                   
                });

            }

           loyaltyToAdd.LoyaltyRev = revsToAdd;


            var createResult = await _repositoryManager.LoyaltyConfig
                .AddLoyaltyConfig(loyaltyToAdd, trackChanges);

            return new ServiceResponseModel<GetLoyaltyConfigDto>()
            {
                Data = mapper.Map<GetLoyaltyConfigDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetLoyaltyDto>>> GetAllLoyaltyByRes(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetLoyaltyDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var Loyalty = await _repositoryManager.Loyalty
                .GetAllLoyaltyByRes(restaurantId, false);

            return new ServiceResponseModel<List<GetLoyaltyDto>>()
            {
                Data = mapper.Map<List<GetLoyaltyDto>>(Loyalty.Data),
                Message = Loyalty.Message,
                Status = Loyalty.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetLoyaltyConfigDto>>> GetAllLoyaltyConfigByRes(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetLoyaltyConfigDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var loyalty = await _repositoryManager.LoyaltyConfig
                .GetAllLoyaltyConfigByRes(restaurantId, false);

            return new ServiceResponseModel<List<GetLoyaltyConfigDto>>()
            {
                Data = mapper.Map<List<GetLoyaltyConfigDto>>(loyalty.Data),
                Message = loyalty.Message,
                Status = loyalty.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetLoyaltyConfigDto>>> GetAllLoyaltyConfigByRevCenter(string restaurantId, string revCenterId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetLoyaltyConfigDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var loyalty = await _repositoryManager.LoyaltyConfig
                .GetAllLoyaltyConfigByRevCenter(restaurantId, revCenterId, false);

            return new ServiceResponseModel<List<GetLoyaltyConfigDto>>()
            {
                Data = mapper.Map<List<GetLoyaltyConfigDto>>(loyalty.Data),
                Message = loyalty.Message,
                Status = loyalty.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetLoyaltyDto>> GetLoyalty(string loyaltyId, bool trackChanges)
        {
            var result = await _repositoryManager.Loyalty.GetLoyalty(loyaltyId, trackChanges);

            return new ServiceResponseModel<GetLoyaltyDto>()
            {
                Data = mapper.Map<GetLoyaltyDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetLoyaltyDto>> GetLoyaltyByCustomer(string restaurantId, string customerId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetLoyaltyDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var Loyalty = await _repositoryManager.Loyalty
                .GetLoyaltyByCustomer(customerId,restaurantId, false);

            return new ServiceResponseModel<GetLoyaltyDto>()
            {
                Data = mapper.Map<GetLoyaltyDto>(Loyalty.Data),
                Message = Loyalty.Message,
                Status = Loyalty.Status
            };
        }

        public async Task<ServiceResponseModel<GetLoyaltyDto>> ToggleLoyalty(string loyaltyId)
        {
            var checkForLoyalty = await _repositoryManager.Loyalty.GetLoyalty(loyaltyId, true);

            if (checkForLoyalty.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetLoyaltyDto>()
                {
                    Message = "Loyalty not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForLoyalty.Data.IsActive = !checkForLoyalty.Data.IsActive;
            var updateResult = await _repositoryManager.Loyalty.UpdateLoyalty(checkForLoyalty.Data, true);

            return new ServiceResponseModel<GetLoyaltyDto>()
            {
                Data = mapper.Map<GetLoyaltyDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetLoyaltyConfigDto>> ToggleLoyaltyConfig(string loyaltyConfigId)
        {
            var checkForLoyalty = await _repositoryManager.LoyaltyConfig.GetLoyaltyConfig(loyaltyConfigId, true);

            if (checkForLoyalty.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetLoyaltyConfigDto>()
                {
                    Message = "Loyalty not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForLoyalty.Data.IsActive = !checkForLoyalty.Data.IsActive;
            var updateResult = await _repositoryManager.LoyaltyConfig.UpdateLoyaltyConfig(checkForLoyalty.Data, true);

            return new ServiceResponseModel<GetLoyaltyConfigDto>()
            {
                Data = mapper.Map<GetLoyaltyConfigDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetLoyaltyDto>> UpdateLoyalty(string loyaltyId, UpdateLoyaltyDto model)
        {
            var checkForLoyalty = await _repositoryManager.Loyalty.GetLoyalty(loyaltyId, true);

            if (checkForLoyalty.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetLoyaltyDto>()
                {
                    Message = "Loyalty does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForLoyalty.Data.HasLimit = model.HasLimit;
            //checkForLoyalty.Data.Name = model.Name;
            checkForLoyalty.Data.Limit = model.Limit;
            checkForLoyalty.Data.ExpiryDate = model.ExpiryDate;
            checkForLoyalty.Data.MinSpend = model.MinSpend;
            //checkForLoyalty.Data.ValidFrom = model.ValidFrom;
            //checkForLoyalty.Data.ValidTo = model.ValidTo;


            var updateResult = await _repositoryManager.Loyalty.UpdateLoyalty(checkForLoyalty.Data, true);

            return new ServiceResponseModel<GetLoyaltyDto>()
            {
                Data = mapper.Map<GetLoyaltyDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetLoyaltyConfigDto>> UpdateLoyaltyConfig(string loyaltyConfigId, UpdateLoyaltyConfigDto model)
        {
            var checkForLoyalty = await _repositoryManager.LoyaltyConfig.GetLoyaltyConfig(loyaltyConfigId, true);

            if (checkForLoyalty.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetLoyaltyConfigDto>()
                {
                    Message = "Loyalty does not exist",
                    Status = ResponseStatus.NotFound
                };
            }


            //checkForLoyalty.Data.LoyaltyValue = model.LoyaltyValue;
            checkForLoyalty.Data.Name = model.Name;
            checkForLoyalty.Data.ValidFrom = model.ValidFrom;
            checkForLoyalty.Data.ValidTo = model.ValidTo;
            checkForLoyalty.Data.LastModifiedDate = DateTime.UtcNow;

            var del = await _repositoryManager.LoyaltyRev.RemoveLoyaltyRevs(checkForLoyalty.Data.LoyaltyRev);

            var revsToAdd = new List<LoyaltyRev>();

            foreach (var item in model.LoyaltyRev)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, true);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetLoyaltyConfigDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revsToAdd.Add(new LoyaltyRev()
                {
                   LoyaltyConfigId = checkForLoyalty.Data.Id,
                   RevenueCenterId = item.RevenueCenterId,
                   PointsToAllocate = item.PointsToAllocate,
                   LoyaltyValue = item.LoyaltyValue,
                   MinSpend = item.MinSpend

                });

            }

           checkForLoyalty.Data.LoyaltyRev = revsToAdd;



            var updateResult = await _repositoryManager.LoyaltyConfig.UpdateLoyaltyConfig(checkForLoyalty.Data, true);

            return new ServiceResponseModel<GetLoyaltyConfigDto>()
            {
                Data = mapper.Map<GetLoyaltyConfigDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        
    }
}
