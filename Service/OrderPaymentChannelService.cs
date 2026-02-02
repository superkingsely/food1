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
    public class OrderPaymentChannelService : IOrderPaymentChannelService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public OrderPaymentChannelService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        // public async Task<ServiceResponseModel<GetOrderPaymentChannelDto>> AddOrderPaymentChannel(AddOrderPaymentChannelDto orderPaymentChannelDto, bool trackChanges)
        // {
        //     var restaurant = await _repositoryManager.Restaurant.GetRestaurant(orderPaymentChannelDto.RestaurantId, trackChanges);
        //     if (restaurant.Status == ResponseStatus.NotFound)
        //     {
        //         return new ServiceResponseModel<GetOrderPaymentChannelDto>()
        //         {
        //             Message = "Restaurant Does Not Exist",
        //             Status = ResponseStatus.NotFound
        //         };
        //     }

        //     var orderPaymentChannelToAdd = new OrderPaymentChannel()
        //     {
        //         AmountPaid = orderPaymentChannelDto.AmountPaid,
        //         RestaurantId = orderPaymentChannelDto.RestaurantId,
        //         Channel = orderPaymentChannelDto.Channel
                
        //     };

        //     var createResult = await _repositoryManager.OrderPaymentChannel
        //         .AddOrderPaymentChannel(orderPaymentChannelToAdd, trackChanges);

        //     return new ServiceResponseModel<GetOrderPaymentChannelDto>()
        //     {
        //         Data = mapper.Map<GetOrderPaymentChannelDto>(createResult.Data),
        //         Message = createResult.Message,
        //         Status = createResult.Status
        //     };
        // }

        public async Task<ServiceResponseModel<List<GetOrderPaymentChannelDto>>> GetAllOrderPaymentChannel()
        {
            var orderPaymentChannel = await _repositoryManager.OrderPaymentChannel
                .GetAllOrderPaymentChannel(false);

            return new ServiceResponseModel<List<GetOrderPaymentChannelDto>>()
            {
                Data = mapper.Map<List<GetOrderPaymentChannelDto>>(orderPaymentChannel.Data),
                Message = orderPaymentChannel.Message,
                Status = orderPaymentChannel.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderPaymentChannelDto>> GetOrderPaymentChannel(string orderPaymentChannelId, bool trackChanges)
        {
            var result = await _repositoryManager.OrderPaymentChannel.GetOrderPaymentChannel(orderPaymentChannelId, trackChanges);

            return new ServiceResponseModel<GetOrderPaymentChannelDto>()
            {
                Data = mapper.Map<GetOrderPaymentChannelDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderPaymentChannelDto>> ToggleOrderPaymentChannel(string orderPaymentChannelId)
        {
            var checkForOrderPaymentChannel = await _repositoryManager.OrderPaymentChannel.GetOrderPaymentChannel(orderPaymentChannelId, true);

            if (checkForOrderPaymentChannel.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderPaymentChannelDto>()
                {
                    Message = "OrderPaymentChannel not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForOrderPaymentChannel.Data.IsActive = !checkForOrderPaymentChannel.Data.IsActive;
            var updateResult = await _repositoryManager.OrderPaymentChannel.UpdateOrderPaymentChannel(checkForOrderPaymentChannel.Data, true);

            return new ServiceResponseModel<GetOrderPaymentChannelDto>()
            {
                Data = mapper.Map<GetOrderPaymentChannelDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }


    }
}
