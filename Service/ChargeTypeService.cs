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
    public class ChargeTypeService : IChargeTypeService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public ChargeTypeService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetChargeTypeDto>> AddChargeType(AddChargeTypeDto chargeTypeDto, bool trackChanges)
        {
            var res = await _repositoryManager.Restaurant.GetRestaurant(chargeTypeDto.RestaurantId, trackChanges);
            if (res.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetChargeTypeDto>()
                    {
                        Message = "Restaurant Not Exist",
                        Status = ResponseStatus.NotFound
                    };
            }

            var chargeTypeToAdd = new ChargeType()
            {
                Name = chargeTypeDto.Name.Trim(),
                AmountToDeduct = chargeTypeDto.AmountToDeduct,
                RestaurantId = chargeTypeDto.RestaurantId

            };

            var createResult = await _repositoryManager.ChargeType
                .AddChargeType(chargeTypeToAdd, trackChanges);

                if (createResult.Status == ResponseStatus.Success)
                {
                    var orderChargeToAdd = new OrderCharge()
                    {
                        Amount = chargeTypeDto.AmountToDeduct,
                        ChargeTypeId = chargeTypeToAdd.Id,
                        RestaurantId = chargeTypeDto.RestaurantId,
                        EffectiveDay = chargeTypeDto.EffectiveDay,
                        //RevenueCenterId = chargeTypeDto.RevenueCenterId,
                        DayAmount = chargeTypeDto.DayAmount,
                        MinAmount = chargeTypeDto.MinAmount,
                        ExpiryDate = chargeTypeDto.ExpiryDate,
                    };

                    var orderChargeSourcesToAdd = new List<ChargeSource>();

                    foreach (var source in chargeTypeDto.ChargeSources)
                    {
                        var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                        if (existingSource.Status == ResponseStatus.NotFound)
                        {
                            return new ServiceResponseModel<GetChargeTypeDto>()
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

                    var revsToAdd = new List<ChargeRevenueCenter>();

                    foreach (var item in chargeTypeDto.RevenueCenters)
                    {
                        var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, trackChanges);
                        if (revenueCenter.Status == ResponseStatus.NotFound)
                        {
                            return new ServiceResponseModel<GetChargeTypeDto>()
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

                    var serviceToAdd = new List<ChargeService>();

                    foreach (var item in chargeTypeDto.ChargeServices)
                    {

                        serviceToAdd.Add(new ChargeService()
                        {
                            OrderChargeId = orderChargeToAdd.Id,
                            ServiceType = item.ServiceType
                        });

                    }

                    orderChargeToAdd.ChargeServices = serviceToAdd;


                    await _repositoryManager.OrderCharge
                    .AddOrderCharge(orderChargeToAdd, trackChanges);

                }

            return new ServiceResponseModel<GetChargeTypeDto>()
            {
                Data = mapper.Map<GetChargeTypeDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetChargeTypeDto>>> GetAllChargeTypes()
        {
            var chargeType = await _repositoryManager.ChargeType
                .GetAllChargeTypes(false);

            return new ServiceResponseModel<List<GetChargeTypeDto>>()
            {
                Data = mapper.Map<List<GetChargeTypeDto>>(chargeType.Data),
                Message = chargeType.Message,
                Status = chargeType.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetChargeTypeDto>>> GetAllChargeTypeByRestaurant(string restaurantId, bool trackChanges)
        {
            var ChargeTypes = await _repositoryManager.ChargeType
                .GetAllchargeTypesByRestaurant(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetChargeTypeDto>>()
            {
                Data = mapper.Map<List<GetChargeTypeDto>>(ChargeTypes.Data),
                Message = ChargeTypes.Message,
                Status = ChargeTypes.Status
            };
        }

        public async Task<ServiceResponseModel<GetChargeTypeDto>> GetChargeType(string chargeTypeId, bool trackChanges)
        {
            var result = await _repositoryManager.ChargeType.GetChargeType(chargeTypeId, trackChanges);

            return new ServiceResponseModel<GetChargeTypeDto>()
            {
                Data = mapper.Map<GetChargeTypeDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<bool>> RemoveChargeType(string chargeTypeId)
        {
            var checkForChargeType = await _repositoryManager.ChargeType.GetChargeType(chargeTypeId, true);

            if (checkForChargeType.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "ChargeType not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var deleteResult = await _repositoryManager.ChargeType.RemoveChargeType((checkForChargeType.Data));

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderChargeDto>> ToggleChargeType(string orderChargeId)
        {
            var charge = await _repositoryManager.OrderCharge.GetOrderCharge(orderChargeId, true);
            if(charge.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetOrderChargeDto>()
                {
                    Message = "Order Charge Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var checkForChargeType = await _repositoryManager.ChargeType.GetChargeType(charge.Data.ChargeTypeId, true);

            if (checkForChargeType.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderChargeDto>()
                {
                    Message = "ChargeType does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

           
            charge.Data.IsActive = !charge.Data.IsActive;
            checkForChargeType.Data.IsActive = !checkForChargeType.Data.IsActive;
            //charge.Data.RevenueCenterId = model.RevenueCenterId;

                    var chargeUpdate = await _repositoryManager.OrderCharge.UpdateOrderCharge(charge.Data, true);
                    if(chargeUpdate.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetOrderChargeDto>()
                                    {
                                        Message = "Failed To Update",
                                        Status = ResponseStatus.Failed
                                    };
                    }

            var updateResult = await _repositoryManager.ChargeType.UpdateChargeType(checkForChargeType.Data, true);
            


            return new ServiceResponseModel<GetOrderChargeDto>()
            {
                Data = mapper.Map<GetOrderChargeDto>(chargeUpdate.Data),
                Message = chargeUpdate.Message,
                Status = chargeUpdate.Status
            };
        }

        public async Task<ServiceResponseModel<GetOrderChargeDto>> UpdateChargeType(string orderChargeId, UpdateChargeTypeDto model)
        {
            var charge = await _repositoryManager.OrderCharge.GetOrderCharge(orderChargeId, true);
            if(charge.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetOrderChargeDto>()
                {
                    Message = "Order Charge Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var checkForChargeType = await _repositoryManager.ChargeType.GetChargeType(charge.Data.ChargeTypeId, true);

            if (checkForChargeType.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetOrderChargeDto>()
                {
                    Message = "ChargeType does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForChargeType.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForChargeType.Data.Name : model.Name;
            checkForChargeType.Data.AmountToDeduct = model.AmountToDeduct;
            charge.Data.Amount = model.AmountToDeduct;
            charge.Data.DayAmount = model.DayAmount;
            charge.Data.EffectiveDay = model.EffectiveDay;
            charge.Data.ExpiryDate = model.ExpiryDate;
            charge.Data.MinAmount = model.MinAmount;
            //charge.Data.RevenueCenterId = model.RevenueCenterId;

            await _repositoryManager.ChargeSource.RemoveChargeSources(charge.Data.ChargeSources);

            var orderChargeSourcesToAdd = new List<ChargeSource>();

                    foreach (var source in model.ChargeSources)
                    {
                        var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, true);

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
                            OrderChargeId = charge.Data.Id,
                            SourceId = existingSource.Data.Id
                        });

                    }
                    charge.Data.ChargeSources = orderChargeSourcesToAdd;

                await _repositoryManager.ChargeRevenueCenter.RemoveChargeRevenueCenters(charge.Data.RevenueCenters);

                var revsToAdd = new List<ChargeRevenueCenter>();

                    foreach (var item in model.RevenueCenters)
                    {
                        var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, true);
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
                            OrderChargeId = charge.Data.Id,
                            RevenueCenterId = item.RevenueCenterId
                        });

                    }

                    charge.Data.RevenueCenters = revsToAdd;

                    await _repositoryManager.ChargeService.RemoveChargeServices(charge.Data.ChargeServices);

                    var serviceToAdd = new List<ChargeService>();

                    foreach (var item in model.ChargeServices)
                    {

                        serviceToAdd.Add(new ChargeService()
                        {
                            OrderChargeId = charge.Data.Id,
                            ServiceType = item.ServiceType
                        });

                    }

                   charge.Data.ChargeServices = serviceToAdd;

                    var chargeUpdate = await _repositoryManager.OrderCharge.UpdateOrderCharge(charge.Data, true);
                    if(chargeUpdate.Status != ResponseStatus.Success)
                    {
                        return new ServiceResponseModel<GetOrderChargeDto>()
                                    {
                                        Message = "Failed To Update",
                                        Status = ResponseStatus.Failed
                                    };
                    }

            var updateResult = await _repositoryManager.ChargeType.UpdateChargeType(checkForChargeType.Data, true);
            


            return new ServiceResponseModel<GetOrderChargeDto>()
            {
                Data = mapper.Map<GetOrderChargeDto>(chargeUpdate.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
