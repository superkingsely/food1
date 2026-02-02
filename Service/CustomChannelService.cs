using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class CustomChannelService : ICustomChannelService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public CustomChannelService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetCustomChannelDto>> AddCustomChannel(AddCustomChannelDto customChannelDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(customChannelDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetCustomChannelDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            

            var customChannelToAdd = new CustomChannel()
            {
                Name = customChannelDto.Name.Trim(),
                RestaurantId = customChannelDto.RestaurantId,
                Description = customChannelDto.Description,
                // Percentage = customChannelDto.Percentage,
                // RevenueCenterId = customChannelDto.RevenueCenterId
            };

            var revsToAdd = new List<ChannelRevenueCenter>();

            foreach (var item in customChannelDto.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetCustomChannelDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revsToAdd.Add(new ChannelRevenueCenter()
                {
                   CustomChannelId = customChannelToAdd.Id,
                   RevenueCenterId = item.RevenueCenterId,
                   Percentage = item.Percentage
                });

            }

            customChannelToAdd.RevenueCenters = revsToAdd;

            var createResult = await _repositoryManager.CustomChannel
                .AddCustomChannel(customChannelToAdd, trackChanges);

            return new ServiceResponseModel<GetCustomChannelDto>()
            {
                Data = mapper.Map<GetCustomChannelDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetCustomChannelDto>>> GetAllCustomChannel()
        {
            var customChannel = await _repositoryManager.CustomChannel
                .GetAllCustomChannel(false);

            return new ServiceResponseModel<List<GetCustomChannelDto>>()
            {
                Data = mapper.Map<List<GetCustomChannelDto>>(customChannel.Data),
                Message = customChannel.Message,
                Status = customChannel.Status
            };
        }

        public async Task<ServiceResponseModel<GetCustomChannelDto>> GetCustomChannel(string customChannelId, bool trackChanges)
        {
            var result = await _repositoryManager.CustomChannel.GetCustomChannel(customChannelId, trackChanges);

            return new ServiceResponseModel<GetCustomChannelDto>()
            {
                Data = mapper.Map<GetCustomChannelDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetCustomChannelDto>>> GetAllChannelsByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetCustomChannelDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var CustomChannels = await _repositoryManager.CustomChannel
                .GetAllChannelsByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetCustomChannelDto>>()
            {
                Data = mapper.Map<List<GetCustomChannelDto>>(CustomChannels.Data),
                Message = CustomChannels.Message,
                Status = CustomChannels.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetCustomChannelDto>>> GetAllChannelsByRevenueCenter(string restaurantId,string revenueCenterId, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetCustomChannelDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var customChannel = await _repositoryManager.CustomChannel
                .GetAllChannelsByRevenueCenter(restaurantId, revenueCenterId, false);

            return new ServiceResponseModel<List<GetCustomChannelDto>>()
            {
                Data = mapper.Map<List<GetCustomChannelDto>>(customChannel.Data),
                Message = customChannel.Message,
                Status = customChannel.Status
            };
        }

        public async Task<ServiceResponseModel<GetCustomChannelDto>> ToggleCustomChannel(string customChannelId)
        {
            var checkForCustomChannel = await _repositoryManager.CustomChannel.GetCustomChannel(customChannelId, true);

            if (checkForCustomChannel.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetCustomChannelDto>()
                {
                    Message = "Custom Channel not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForCustomChannel.Data.IsActive = !checkForCustomChannel.Data.IsActive;
            var updateResult = await _repositoryManager.CustomChannel.UpdateCustomChannel(checkForCustomChannel.Data, true);

            return new ServiceResponseModel<GetCustomChannelDto>()
            {
                Data = mapper.Map<GetCustomChannelDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetCustomChannelDto>> UpdateCustomChannel(string customChannelId, UpdateCustomChannelDto model)
        {
            var checkForCustomChannel = await _repositoryManager.CustomChannel.GetCustomChannel(customChannelId, true);

            if (checkForCustomChannel.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetCustomChannelDto>()
                {
                    Message = "Custom Channel does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForCustomChannel.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForCustomChannel.Data.Name : model.Name;
            checkForCustomChannel.Data.Description = String.IsNullOrWhiteSpace(model.Description) ? checkForCustomChannel.Data.Description : model.Description;
            
            var channelsToDelete = await _repositoryManager.ChannelRevenueCenter.RemoveChannelRevenueCenters(checkForCustomChannel.Data.RevenueCenters);

                var channelsToAdd = new List<ChannelRevenueCenter>();

                foreach(var channel in model.RevenueCenters)
                {
                    var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(channel.RevenueCenterId, true);
                    if (revenueCenter.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetCustomChannelDto>()
                        {
                            Message = "RevenueCenter Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    channelsToAdd.Add(new ChannelRevenueCenter()
                    {
                        CustomChannelId = checkForCustomChannel.Data.Id,   
                        RevenueCenterId = channel.RevenueCenterId,
                        Percentage = channel.Percentage
                    
                    });

                }

                checkForCustomChannel.Data.RevenueCenters = channelsToAdd;


            var updateResult = await _repositoryManager.CustomChannel.UpdateCustomChannel(checkForCustomChannel.Data, true);


            return new ServiceResponseModel<GetCustomChannelDto>()
            {
                Data = mapper.Map<GetCustomChannelDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
