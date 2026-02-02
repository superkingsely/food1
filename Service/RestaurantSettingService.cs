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
    public class RestaurantSettingService : IRestaurantSettingService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public RestaurantSettingService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetRestaurantSettingDto>> AddRestaurantSetting(AddRestaurantSettingDto restaurantSettingDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantSettingDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantSettingDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var RestaurantSettingToAdd = new RestaurantSetting()
            {
                RestaurantId = restaurantSettingDto.RestaurantId,
                IncludeAmountSold = restaurantSettingDto.IncludeAmountSold,
                ShowInActive = restaurantSettingDto.ShowInActive
            };

            var createResult = await _repositoryManager.RestaurantSetting
                .AddRestaurantSetting(RestaurantSettingToAdd, trackChanges);

            return new ServiceResponseModel<GetRestaurantSettingDto>()
            {
                Data = mapper.Map<GetRestaurantSettingDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetRestaurantSettingDto>>> GetAllRestaurantSetting(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetRestaurantSettingDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var RestaurantSetting = await _repositoryManager.RestaurantSetting
                .GetAllRestaurantSettingsByRestaurant(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetRestaurantSettingDto>>()
            {
                Data = mapper.Map<List<GetRestaurantSettingDto>>(RestaurantSetting.Data),
                Message = RestaurantSetting.Message,
                Status = RestaurantSetting.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantSettingDto>> GetByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantSettingDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var RestaurantSetting = await _repositoryManager.RestaurantSetting
                .GetByRestaurant(restaurantId, trackChanges);

            return new ServiceResponseModel<GetRestaurantSettingDto>()
            {
                Data = mapper.Map<GetRestaurantSettingDto>(RestaurantSetting.Data),
                Message = RestaurantSetting.Message,
                Status = RestaurantSetting.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetRestaurantSettingDto>> GetRestaurantSetting(string RestaurantSettingId, bool trackChanges)
        {
            var result = await _repositoryManager.RestaurantSetting.GetRestaurantSetting(RestaurantSettingId, trackChanges);

            return new ServiceResponseModel<GetRestaurantSettingDto>()
            {
                Data = mapper.Map<GetRestaurantSettingDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantSettingDto>> ToggleRestaurantSetting(string RestaurantSettingId)
        {
            var checkForRestaurantSetting = await _repositoryManager.RestaurantSetting.GetRestaurantSetting(RestaurantSettingId, true);

            if (checkForRestaurantSetting.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantSettingDto>()
                {
                    Message = "RestaurantSetting not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRestaurantSetting.Data.IsActive = !checkForRestaurantSetting.Data.IsActive;
            var updateResult = await _repositoryManager.RestaurantSetting.UpdateRestaurantSetting(checkForRestaurantSetting.Data, true);

            return new ServiceResponseModel<GetRestaurantSettingDto>()
            {
                Data = mapper.Map<GetRestaurantSettingDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetRestaurantSettingDto>> UpdateRestaurantSetting(string RestaurantSettingId, UpdateRestaurantSettingDto model)
        {
            var checkForRestaurantSetting = await _repositoryManager.RestaurantSetting.GetRestaurantSetting(RestaurantSettingId, true);

            if (checkForRestaurantSetting.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetRestaurantSettingDto>()
                {
                    Message = "RestaurantSetting does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForRestaurantSetting.Data.StockControl = model.StockControl;
            checkForRestaurantSetting.Data.IncludeMerchantCopy = model.IncludeMerchantCopy;
            checkForRestaurantSetting.Data.StockOversell = model.StockOversell;
            checkForRestaurantSetting.Data.IncludeAmountSold = model.IncludeAmountSold;
            checkForRestaurantSetting.Data.CanChangeRevCenter = model.CanChangeRevCenter;
            checkForRestaurantSetting.Data.AutoSwitch = model.AutoSwitch;
            checkForRestaurantSetting.Data.MerchantId = model.MerchantId;
            checkForRestaurantSetting.Data.ShowInActive = model.ShowInActive;
            checkForRestaurantSetting.Data.ReceiptRequired = model.ReceiptRequired;
            checkForRestaurantSetting.Data.PoThreshold = model.PoThreshold;
            checkForRestaurantSetting.Data.TaxInclusiveNote = model.TaxInclusiveNote;
            
        
        
            var updateResult = await _repositoryManager.RestaurantSetting.UpdateRestaurantSetting(checkForRestaurantSetting.Data, true);


            return new ServiceResponseModel<GetRestaurantSettingDto>()
            {
                Data = mapper.Map<GetRestaurantSettingDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
