using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IUnitOfMeasurementRelationshipService
    {
        Task<ServiceResponseModel<List<GetUOMRelationshipDto>>> GetAllUnitOfMeasurementRelationship();
        Task<ServiceResponseModel<List<GetUOMRelationshipDto>>> GetAllUnitOfMeasurementRelationshipByRes(string restaurantId);

        Task<ServiceResponseModel<GetUOMRelationshipDto>> GetUnitOfMeasurementRelationship(string unitOfMeasurementRelationshipId, bool trackChanges);

        Task<ServiceResponseModel<GetUOMRelationshipDto>> AddUnitOfMeasurementRelationship(CreateUOMRelationshipDto UnitOfMeasurementRelationshipDto, bool trackChanges);

        Task<ServiceResponseModel<GetUOMRelationshipDto>> UpdateUnitOfMeasurementRelationship(string unitOfMeasurementRelationshipId, UpdateUOMRelationshipDto model);

        Task<ServiceResponseModel<GetUOMRelationshipDto>> ToggleUnitOfMeasurementRelationship(string unitOfMeasurementRelationshipId);
    }
}
