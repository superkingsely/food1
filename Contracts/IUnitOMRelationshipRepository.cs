using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IUnitOfMeasurementRelationshipRepository
    {
        IQueryable<UnitOfMeasurementRelationship> ListAllRelationshipByUOM (string unitOfMeasurementId, string unitTwoId, bool trackChanges);
        Task<ServiceResponseModel<List<UnitOfMeasurementRelationship>>> GetAllUOMR(bool trackChanges);
        Task<ServiceResponseModel<List<UnitOfMeasurementRelationship>>> GetAllUOMRByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<UnitOfMeasurementRelationship>> AddUOMR(UnitOfMeasurementRelationship uomr, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveUOMR(UnitOfMeasurementRelationship UnitOfMeasurementRelationship);
        Task<ServiceResponseModel<UnitOfMeasurementRelationship>> GetUOMR(string UOMRId, bool trackChanges);
        Task<ServiceResponseModel<UnitOfMeasurementRelationship>> UpdateUOMR(UnitOfMeasurementRelationship newUOMR, bool trackChanges);
    }
}
