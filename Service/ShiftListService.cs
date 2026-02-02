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
    public class ShiftListService : IShiftListService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public ShiftListService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetShiftListDto>> AddShiftList(AddShiftListDto shiftListDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(shiftListDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetShiftListDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var shiftListToAdd = new ShiftList()
            {
                RestaurantId = shiftListDto.RestaurantId,
                Name = shiftListDto.Name
            };

            var itemsToAdd = new List<ShiftItem>();

            foreach (var item in shiftListDto.Items)
            {
                var checkItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);
                if (checkItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetShiftListDto>()
                    {
                        Message = $"Item with id {item.ItemId} Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemsToAdd.Add(new ShiftItem()
                {
                   ItemId = item.ItemId
                });

            }

            shiftListToAdd.Items = itemsToAdd;

            var createResult = await _repositoryManager.ShiftList
                .AddShiftList(shiftListToAdd, trackChanges);

            return new ServiceResponseModel<GetShiftListDto>()
            {
                Data = mapper.Map<GetShiftListDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetShiftListDto>>> GetAllShiftList(string restaurantId, bool trackChanges)
        {
            var setting = new RestaurantSetting ();
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            setting = res.Data.RestaurantSetting;

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetShiftListDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var shiftList = await _repositoryManager.ShiftList
                .GetAllShiftList(restaurantId, setting.ShowInActive, false);

            return new ServiceResponseModel<List<GetShiftListDto>>()
            {
                Data = mapper.Map<List<GetShiftListDto>>(shiftList.Data),
                Message = shiftList.Message,
                Status = shiftList.Status
            };

        }

        public async Task<ServiceResponseModel<List<GetShiftListDto>>> GetAllActive(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetShiftListDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var shiftList = await _repositoryManager.ShiftList
                .GetAllActive(restaurantId, false);

            return new ServiceResponseModel<List<GetShiftListDto>>()
            {
                Data = mapper.Map<List<GetShiftListDto>>(shiftList.Data),
                Message = shiftList.Message,
                Status = shiftList.Status
            };

        }
        

        public async Task<ServiceResponseModel<GetShiftListDto>> GetShiftList(string shiftListId, bool trackChanges)
        {
            var result = await _repositoryManager.ShiftList.GetShiftList(shiftListId, trackChanges);

            return new ServiceResponseModel<GetShiftListDto>()
            {
                Data = mapper.Map<GetShiftListDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetShiftListDto>> ToggleShiftList(string shiftListId)
        {
            var checkForShiftList = await _repositoryManager.ShiftList.GetShiftList(shiftListId, true);

            if (checkForShiftList.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetShiftListDto>()
                {
                    Message = "ShiftList not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForShiftList.Data.IsActive = !checkForShiftList.Data.IsActive;
            var updateResult = await _repositoryManager.ShiftList.UpdateShiftList(checkForShiftList.Data, true);

            return new ServiceResponseModel<GetShiftListDto>()
            {
                Data = mapper.Map<GetShiftListDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetShiftListDto>> UpdateShiftList(string shiftListId, UpdateShiftListDto model)
        {
            var checkForShiftList = await _repositoryManager.ShiftList.GetShiftList(shiftListId, true);

            if (checkForShiftList.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetShiftListDto>()
                {
                    Message = "ShiftList does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForShiftList.Data.Name = model.Name;
          

            await _repositoryManager.ShiftItem.RemoveShiftItems(checkForShiftList.Data.Items);

            var itemsToAdd = new List<ShiftItem>();

            foreach (var source in model.Items)
            {
                var revenueCenter = await _repositoryManager.Item.GetItem(source.ItemId, true);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetShiftListDto>()
                    {
                        Message = "Item Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemsToAdd.Add(new ShiftItem()
                {
                    ItemId = source.ItemId,
                  
                });

            }

            checkForShiftList.Data.Items = itemsToAdd;

            var updateResult = await _repositoryManager.ShiftList.UpdateShiftList(checkForShiftList.Data, true);


            return new ServiceResponseModel<GetShiftListDto>()
            {
                Data = mapper.Map<GetShiftListDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
