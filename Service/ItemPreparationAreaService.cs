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
    public class ItemPreparationAreaService : IItemPreparationAreaService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public ItemPreparationAreaService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetItemPreparationAreaDto>> AddItemPreparationArea(AddItemPreparationAreaDto itemPreparationAreaDto, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(itemPreparationAreaDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemPreparationAreaDto>()
                {
                    Message = "Revenue Center Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var ItemPreparationAreaToAdd = new ItemPreparationArea()
            {
                Name = itemPreparationAreaDto.Name.Trim(),
                RevenueCenterId = itemPreparationAreaDto.RevenueCenterId,
                PrinterIp = itemPreparationAreaDto.PrinterIp

            };

            var createResult = await _repositoryManager.ItemPreparationArea
                .AddItemPreparationArea(ItemPreparationAreaToAdd, trackChanges);

            return new ServiceResponseModel<GetItemPreparationAreaDto>()
            {
                Data = mapper.Map<GetItemPreparationAreaDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemPreparationAreaDto>>> GetAllPreparationAreas()
        {
            var itemPreparationArea = await _repositoryManager.ItemPreparationArea
                .GetAllPreparationAreas(false);

            return new ServiceResponseModel<List<GetItemPreparationAreaDto>>()
            {
                Data = mapper.Map<List<GetItemPreparationAreaDto>>(itemPreparationArea.Data),
                Message = itemPreparationArea.Message,
                Status = itemPreparationArea.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemPreparationAreaDto>>> GetAllItemPreparationAreasByRestaurant(string restaurantId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            setting = res.Data.RestaurantSetting;

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetItemPreparationAreaDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var ItemPreparationAreas = await _repositoryManager.ItemPreparationArea
                .GetAllPrepAreaByRestaurant(restaurantId, setting.ShowInActive, false);

            return new ServiceResponseModel<List<GetItemPreparationAreaDto>>()
            {
                Data = mapper.Map<List<GetItemPreparationAreaDto>>(ItemPreparationAreas.Data),
                Message = ItemPreparationAreas.Message,
                Status = ItemPreparationAreas.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemPreparationAreaDto>>> GetAllItemPreparationAreasByRevenueCenter(string revenueCenterId, bool trackChanges)
        {
            var setting = new RestaurantSetting();
            var res = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, false);
            setting = res.Data.Restaurant.RestaurantSetting;

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetItemPreparationAreaDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var itemPreparationAreas = await _repositoryManager.ItemPreparationArea
                .GetAllPrepAreaByRevenueCenter(revenueCenterId, setting.ShowInActive, false);

            return new ServiceResponseModel<List<GetItemPreparationAreaDto>>()
            {
                Data = mapper.Map<List<GetItemPreparationAreaDto>>(itemPreparationAreas.Data),
                Message = itemPreparationAreas.Message,
                Status = itemPreparationAreas.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPreparationAreaDto>> GetItemPreparationArea(string itemPreparationAreaId, bool trackChanges)
        {
            var result = await _repositoryManager.ItemPreparationArea.GetItemPreparationArea(itemPreparationAreaId, trackChanges);

            return new ServiceResponseModel<GetItemPreparationAreaDto>()
            {
                Data = mapper.Map<GetItemPreparationAreaDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemPreparationArea(string itemPreparationAreaId)
        {
            var checkForItemPreparationArea = await _repositoryManager.ItemPreparationArea.GetItemPreparationArea(itemPreparationAreaId, true);

            if (checkForItemPreparationArea.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "ItemPreparationArea not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var deleteResult = await _repositoryManager.ItemPreparationArea.RemoveItemPreparationArea(checkForItemPreparationArea.Data);

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPreparationAreaDto>> ToggleItemPrepArea(string itemPrepAreaId)
        {
            var checkForItemPreparationArea = await _repositoryManager.ItemPreparationArea.GetItemPreparationArea(itemPrepAreaId, true);

            if (checkForItemPreparationArea.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemPreparationAreaDto>()
                {
                    Message = "ItemPreparationArea not found",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForItemPreparationArea.Data.IsActive = !checkForItemPreparationArea.Data.IsActive;
            var updateResult = await _repositoryManager.ItemPreparationArea.UpdateItemPreparationArea(checkForItemPreparationArea.Data, true);

            return new ServiceResponseModel<GetItemPreparationAreaDto>()
            {
                Data = mapper.Map<GetItemPreparationAreaDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemPreparationAreaDto>> UpdateItemPreparationArea(string ItemPreparationAreaId, UpdateItemPreparationAreaDto model)
        {
            var checkForItemPreparationArea = await _repositoryManager.ItemPreparationArea.GetItemPreparationArea(ItemPreparationAreaId, true);

            if (checkForItemPreparationArea.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemPreparationAreaDto>()
                {
                    Message = "ItemPreparationArea does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItemPreparationArea.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForItemPreparationArea.Data.Name : model.Name;
            checkForItemPreparationArea.Data.RevenueCenterId = String.IsNullOrWhiteSpace(model.RevenueCenterId) ? checkForItemPreparationArea.Data.RevenueCenterId : model.RevenueCenterId;
            checkForItemPreparationArea.Data.PrinterIp = String.IsNullOrWhiteSpace(model.PrinterIp) ? checkForItemPreparationArea.Data.PrinterIp : model.PrinterIp;


            var updateResult = await _repositoryManager.ItemPreparationArea.UpdateItemPreparationArea(checkForItemPreparationArea.Data, true);


            return new ServiceResponseModel<GetItemPreparationAreaDto>()
            {
                Data = mapper.Map<GetItemPreparationAreaDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
