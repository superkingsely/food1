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
    public class UnitOfMeasurementService : IUnitOfMeasurementService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public UnitOfMeasurementService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetUnitOfMeasurementDto>> AddUnitOfMeasurement(AddUnitOfMeasurementDto unitOfMeasurementDto, bool trackChanges)
        {

            var unitOfMeasurementToAdd = new UnitOfMeasurement()
            {
                Name = unitOfMeasurementDto.Name.Trim(),
                UnitCode = unitOfMeasurementDto.UnitCode,
                Category = unitOfMeasurementDto.Category,
                RestaurantId = unitOfMeasurementDto.RestaurantId,
            };

            var createResult = await _repositoryManager.UnitOfMeasurement
                .AddUnitOfMeasurement(unitOfMeasurementToAdd, trackChanges);


            var uomr = new UnitOfMeasurementRelationship ()
            {
                RestaurantId = unitOfMeasurementDto.RestaurantId,
                UnitOfMeasurementId = createResult.Data.Id,
                UnitTwoId = createResult.Data.Id,
                Ratio = 1

            };

            var create = await _repositoryManager.UnitOfMeasurementRelationship.AddUOMR(uomr, trackChanges);

            return new ServiceResponseModel<GetUnitOfMeasurementDto>()
            {
                Data = mapper.Map<GetUnitOfMeasurementDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        //For Quick Restaurant Onboarding

        public async Task<ServiceResponseModel<List<GetUnitOfMeasurementDto>>> AddMulti(string restaurantId, bool trackChanges)
        {
            var toAdd = new List<UnitOfMeasurement> ();

                toAdd.Add (new UnitOfMeasurement()
                {
                    Name = "Kilograms",
                    UnitCode = "Kg",
                    Category = "Weight",
                    RestaurantId = restaurantId,
                });

                toAdd.Add (new UnitOfMeasurement()
                {
                    Name = "Grams",
                    UnitCode = "g",
                    Category = "Weight",
                    RestaurantId = restaurantId,
                });

                toAdd.Add (new UnitOfMeasurement()
                {
                    Name = "Litres",
                    UnitCode = "L",
                    Category = "Volume",
                    RestaurantId = restaurantId,
                });

                toAdd.Add (new UnitOfMeasurement()
                {
                    Name = "Pieces",
                    UnitCode = "pcs",
                    Category = "Unit",
                    RestaurantId = restaurantId,
                });

                toAdd.Add (new UnitOfMeasurement()
                {
                    Name = "Ounce",
                    UnitCode = "oz",
                    Category = "Weight",
                    RestaurantId = restaurantId,
                });

                var result = await _repositoryManager.UnitOfMeasurement.AddMultipleUnits(restaurantId, toAdd, trackChanges);

            return new ServiceResponseModel<List<GetUnitOfMeasurementDto>>()
            {
                Data = mapper.Map<List<GetUnitOfMeasurementDto>>(result.Data),
                Message = result.Message,
                Status = result.Status
            };


            

        }

        public async Task<ServiceResponseModel<List<GetUnitOfMeasurementDto>>> GetAllUnitOfMeasurement()
        {
            var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement
                .GetAllUnitOfMeasurement(false);

            return new ServiceResponseModel<List<GetUnitOfMeasurementDto>>()
            {
                Data = mapper.Map<List<GetUnitOfMeasurementDto>>(unitOfMeasurement.Data),
                Message = unitOfMeasurement.Message,
                Status = unitOfMeasurement.Status
            };
        }

        public async Task<ServiceResponseModel<GetUnitOfMeasurementDto>> GetUnitOfMeasurement(string unitOfMeasurementId, bool trackChanges)
        {
            var result = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(unitOfMeasurementId, trackChanges);

            return new ServiceResponseModel<GetUnitOfMeasurementDto>()
            {
                Data = mapper.Map<GetUnitOfMeasurementDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetUnitOfMeasurementDto>>> GetAllUnitOfMeasurementByRes(string restaurantId)
        {
            var setting = new RestaurantSetting ();

            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            setting = res.Data.RestaurantSetting;
            var uOM = await _repositoryManager.UnitOfMeasurement
                .GetAllUOMByRes(restaurantId, setting.ShowInActive, false);

            return new ServiceResponseModel<List<GetUnitOfMeasurementDto>>()
            {
                Data = mapper.Map<List<GetUnitOfMeasurementDto>>(uOM.Data),
                Message = uOM.Message,
                Status = uOM.Status
            };
        }

        public async Task<ServiceResponseModel<GetUnitOfMeasurementDto>> ToggleUnitOfMeasurement(string unitOfMeasurementId)
        {
            var checkForUnitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(unitOfMeasurementId, true);

            if (checkForUnitOfMeasurement.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetUnitOfMeasurementDto>()
                {
                    Message = "UnitOfMeasurement not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForUnitOfMeasurement.Data.IsActive = !checkForUnitOfMeasurement.Data.IsActive;
            var updateResult = await _repositoryManager.UnitOfMeasurement.UpdateUnitOfMeasurement(checkForUnitOfMeasurement.Data, true);

            return new ServiceResponseModel<GetUnitOfMeasurementDto>()
            {
                Data = mapper.Map<GetUnitOfMeasurementDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetUnitOfMeasurementDto>> UpdateUnitOfMeasurement(string unitOfMeasurementId, UpdateUnitOfMeasurementDto model)
        {
            var checkForUnitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(unitOfMeasurementId, true);

            if (checkForUnitOfMeasurement.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetUnitOfMeasurementDto>()
                {
                    Message = "UnitOfMeasurement does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForUnitOfMeasurement.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForUnitOfMeasurement.Data.Name : model.Name;
            checkForUnitOfMeasurement.Data.UnitCode = String.IsNullOrWhiteSpace(model.UnitCode) ? checkForUnitOfMeasurement.Data.UnitCode : model.UnitCode;
            checkForUnitOfMeasurement.Data.Category = String.IsNullOrWhiteSpace(model.Category) ? checkForUnitOfMeasurement.Data.UnitCode : model.Category;


            var updateResult = await _repositoryManager.UnitOfMeasurement.UpdateUnitOfMeasurement(checkForUnitOfMeasurement.Data, true);


            return new ServiceResponseModel<GetUnitOfMeasurementDto>()
            {
                Data = mapper.Map<GetUnitOfMeasurementDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
