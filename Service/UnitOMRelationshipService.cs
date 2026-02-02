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
    public class UnitOfMeasurementRelationshipService : IUnitOfMeasurementRelationshipService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public UnitOfMeasurementRelationshipService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetUOMRelationshipDto>> AddUnitOfMeasurementRelationship(CreateUOMRelationshipDto uOMRelationshipDto, bool trackChanges)
        {
            var unitOne = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(uOMRelationshipDto.UnitOfMeasurementId, trackChanges);
            if (unitOne.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetUOMRelationshipDto>()
                {
                    Message = "Unit Of Measurement Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(uOMRelationshipDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetUOMRelationshipDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            // var unitTwo = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(uOMRelationshipDto.UnitTwoId, trackChanges);
            // if (unitTwo.Status == ResponseStatus.NotFound)
            // {
            //     return new ServiceResponseModel<GetUOMRelationshipDto>()
            //     {
            //         Message = "Unit Of Measurement Two Does Not Exist",
            //         Status = ResponseStatus.NotFound
            //     };
            // }

            var unitOfMeasurementRelationshipToAdd = new UnitOfMeasurementRelationship()
            {
                UnitOfMeasurementId = uOMRelationshipDto.UnitOfMeasurementId,
                UnitTwoId = uOMRelationshipDto.UnitTwoId,
                Ratio = uOMRelationshipDto.Ratio,
                BaseUnit = uOMRelationshipDto.BaseUnit,
                RestaurantId = uOMRelationshipDto.RestaurantId
              
            };

            var createResult = await _repositoryManager.UnitOfMeasurementRelationship
                .AddUOMR(unitOfMeasurementRelationshipToAdd, trackChanges);

            return new ServiceResponseModel<GetUOMRelationshipDto>()
            {
                Data = mapper.Map<GetUOMRelationshipDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetUOMRelationshipDto>>> GetAllUnitOfMeasurementRelationship()
        {
            var UnitOfMeasurementRelationship = await _repositoryManager.UnitOfMeasurementRelationship
                .GetAllUOMR(false);

            return new ServiceResponseModel<List<GetUOMRelationshipDto>>()
            {
                Data = mapper.Map<List<GetUOMRelationshipDto>>(UnitOfMeasurementRelationship.Data),
                Message = UnitOfMeasurementRelationship.Message,
                Status = UnitOfMeasurementRelationship.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetUOMRelationshipDto>>> GetAllUnitOfMeasurementRelationshipByRes(string restaurantId)
        {
            var UnitOfMeasurementRelationship = await _repositoryManager.UnitOfMeasurementRelationship
                .GetAllUOMRByRes(restaurantId, false);

            return new ServiceResponseModel<List<GetUOMRelationshipDto>>()
            {
                Data = mapper.Map<List<GetUOMRelationshipDto>>(UnitOfMeasurementRelationship.Data),
                Message = UnitOfMeasurementRelationship.Message,
                Status = UnitOfMeasurementRelationship.Status
            };
        }

        public async Task<ServiceResponseModel<GetUOMRelationshipDto>> GetUnitOfMeasurementRelationship(string unitOfMeasurementRelationshipId, bool trackChanges)
        {
            var result = await _repositoryManager.UnitOfMeasurementRelationship.GetUOMR(unitOfMeasurementRelationshipId, trackChanges);

            return new ServiceResponseModel<GetUOMRelationshipDto>()
            {
                Data = mapper.Map<GetUOMRelationshipDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetUOMRelationshipDto>> ToggleUnitOfMeasurementRelationship(string unitOfMeasurementRelationshipId)
        {
            var checkForUnitOfMeasurementRelationship = await _repositoryManager.UnitOfMeasurementRelationship.GetUOMR(unitOfMeasurementRelationshipId, true);

            if (checkForUnitOfMeasurementRelationship.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetUOMRelationshipDto>()
                {
                    Message = "Relationship not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForUnitOfMeasurementRelationship.Data.IsActive = !checkForUnitOfMeasurementRelationship.Data.IsActive;
            var updateResult = await _repositoryManager.UnitOfMeasurementRelationship.UpdateUOMR(checkForUnitOfMeasurementRelationship.Data, true);

            return new ServiceResponseModel<GetUOMRelationshipDto>()
            {
                Data = mapper.Map<GetUOMRelationshipDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetUOMRelationshipDto>> UpdateUnitOfMeasurementRelationship(string unitOfMeasurementRelationshipId, UpdateUOMRelationshipDto model)
        {
            var checkForUnitOfMeasurementRelationship = await _repositoryManager.UnitOfMeasurementRelationship.GetUOMR(unitOfMeasurementRelationshipId, true);

            if (checkForUnitOfMeasurementRelationship.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetUOMRelationshipDto>()
                {
                    Message = "Relationship does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //checkForUnitOfMeasurementRelationship.Data.UnitOfMeasurementId = String.IsNullOrWhiteSpace(model.UnitOfMeasurementId) ? checkForUnitOfMeasurementRelationship.Data.UnitOfMeasurementId : model.UnitOfMeasurementId;
            checkForUnitOfMeasurementRelationship.Data.Ratio = model.Ratio;
            checkForUnitOfMeasurementRelationship.Data.UnitTwoId = model.UnitTwoId;


            var updateResult = await _repositoryManager.UnitOfMeasurementRelationship.UpdateUOMR(checkForUnitOfMeasurementRelationship.Data, true);


            return new ServiceResponseModel<GetUOMRelationshipDto>()
            {
                Data = mapper.Map<GetUOMRelationshipDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
