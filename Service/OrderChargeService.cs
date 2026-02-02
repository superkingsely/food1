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
    public class OrderChargeService : IOrderChargeService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public OrderChargeService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetOrderChargeDto>> AddOrderCharge(AddOrderChargeDto orderChargeDto, bool trackChanges)
        {
            var chargeType = await _repositoryManager.ChargeType.GetChargeType(orderChargeDto.ChargeTypeId, trackChanges);
            if (chargeType.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderChargeDto>()
                {
                    Message = "Charge Type Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var orderChargeToAdd = new OrderCharge()
            {
                Amount = orderChargeDto.Amount,
                ChargeTypeId = orderChargeDto.ChargeTypeId,
                RestaurantId = orderChargeDto.RestaurantId,
                //DeliveryDay = orderChargeDto.DeliveryDay,
                EffectiveDay = orderChargeDto.EffectiveDay,
                //RevenueCenterId = orderChargeDto.RevenueCenterId,
                DayAmount = orderChargeDto.DayAmount,
                MinAmount = orderChargeDto.MinAmount,
                ExpiryDate = orderChargeDto.ExpiryDate,

            };

            var revsToAdd = new List<ChargeRevenueCenter>();

            foreach (var item in orderChargeDto.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderChargeDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revsToAdd.Add(new ChargeRevenueCenter()
                {
                   OrderChargeId = orderChargeToAdd.Id,
                   RevenueCenterId = item.RevenueCenterId
                });

            }

            orderChargeToAdd.RevenueCenters = revsToAdd;

            var orderChargeSourcesToAdd = new List<ChargeSource>();

            foreach (var source in orderChargeDto.ChargeSources)
            {
                var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                if (existingSource.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetOrderChargeDto>()
                    {
                        Message = "Source Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                orderChargeSourcesToAdd.Add(new ChargeSource()
                {
                    OrderChargeId = orderChargeToAdd.Id,
                    SourceId = existingSource.Data.Id
                });

            }
            orderChargeToAdd.ChargeSources = orderChargeSourcesToAdd;

            var serviceToAdd = new List<ChargeService>();

            foreach (var item in orderChargeDto.ChargeServices)
            {

                serviceToAdd.Add(new ChargeService()
                {
                    OrderChargeId = orderChargeToAdd.Id,
                    ServiceType = item.ServiceType
                });

            }

            orderChargeToAdd.ChargeServices = serviceToAdd;

            var createResult = await _repositoryManager.OrderCharge
                .AddOrderCharge(orderChargeToAdd, trackChanges);

            return new ServiceResponseModel<GetOrderChargeDto>()
            {
                Data = mapper.Map<GetOrderChargeDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetAllOrderCharge()
        {
            var orderCharge = await _repositoryManager.OrderCharge
                .GetAllOrderCharge(false);

            return new ServiceResponseModel<List<GetOrderChargeDto>>()
            {
                Data = mapper.Map<List<GetOrderChargeDto>>(orderCharge.Data),
                Message = orderCharge.Message,
                Status = orderCharge.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetAllOrderChargesByRestaurant(string restaurantId, bool trackChanges)
        {
            var OrderCharges = await _repositoryManager.OrderCharge
                .GetAllOrderChargesByRestaurant(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetOrderChargeDto>>()
            {
                Data = mapper.Map<List<GetOrderChargeDto>>(OrderCharges.Data),
                Message = OrderCharges.Message,
                Status = OrderCharges.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetAllOrderChargesByRevCenterId(string revCenterId, bool trackChanges)
        {
            var OrderCharges = await _repositoryManager.OrderCharge
                .GetAllOrderChargesByRevCenter(revCenterId, trackChanges);

            return new ServiceResponseModel<List<GetOrderChargeDto>>()
            {
                Data = mapper.Map<List<GetOrderChargeDto>>(OrderCharges.Data),
                Message = OrderCharges.Message,
                Status = OrderCharges.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetActiveOrderChargesByRevCenterId(string restaurantId, string revCenterId, string sourceId, bool trackChanges)
        {
            var OrderCharges = await _repositoryManager.OrderCharge
                .GetActiveOrderChargesByRevCenter(restaurantId, revCenterId, sourceId, trackChanges);

            return new ServiceResponseModel<List<GetOrderChargeDto>>()
            {
                Data = mapper.Map<List<GetOrderChargeDto>>(OrderCharges.Data),
                Message = OrderCharges.Message,
                Status = OrderCharges.Status
            };
        }

        public async Task<ServiceResponseModel<List<WhatsappOrderChargeDto>>> WhatsappActiveCharges(string restaurantId, string revCenterId, string sourceId, string serviceType, bool trackChanges)
        {
            var OrderCharges = await _repositoryManager.OrderCharge
                .WhatsappActiveChargesByRevCenter(restaurantId, revCenterId, sourceId, serviceType, trackChanges);

            return new ServiceResponseModel<List<WhatsappOrderChargeDto>>()
            {
                Data = mapper.Map<List<WhatsappOrderChargeDto>>(OrderCharges.Data),
                Message = OrderCharges.Message,
                Status = OrderCharges.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOrderChargeDto>>> GetAllOrderChargesBySource(string restaurantId, string revCenterId, string sourceId, bool trackChanges)
        {
            var OrderCharges = await _repositoryManager.OrderCharge
                .GetAllOrderChargesBySource(restaurantId, revCenterId, sourceId, trackChanges);

            return new ServiceResponseModel<List<GetOrderChargeDto>>()
            {
                Data = mapper.Map<List<GetOrderChargeDto>>(OrderCharges.Data),
                Message = OrderCharges.Message,
                Status = OrderCharges.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderChargeDto>> GetOrderCharge(string orderChargeId, bool trackChanges)
        {
            var result = await _repositoryManager.OrderCharge.GetOrderCharge(orderChargeId, trackChanges);

            return new ServiceResponseModel<GetOrderChargeDto>()
            {
                Data = mapper.Map<GetOrderChargeDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderChargeDto>> ToggleOrderCharge(string OrderChargeId)
        {
            var checkForOrderCharge = await _repositoryManager.OrderCharge.GetOrderCharge(OrderChargeId, true);

            if (checkForOrderCharge.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderChargeDto>()
                {
                    Message = "OrderCharge not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForOrderCharge.Data.IsActive = !checkForOrderCharge.Data.IsActive;
            var updateResult = await _repositoryManager.OrderCharge.UpdateOrderCharge(checkForOrderCharge.Data, true);

            return new ServiceResponseModel<GetOrderChargeDto>()
            {
                Data = mapper.Map<GetOrderChargeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        
    }
}
