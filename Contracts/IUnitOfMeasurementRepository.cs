using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IUnitOfMeasurementRepository
    {
        Task<ServiceResponseModel<List<UnitOfMeasurement>>> GetAllUnitOfMeasurement(bool trackChanges);

        Task<ServiceResponseModel<UnitOfMeasurement>> AddUnitOfMeasurement(UnitOfMeasurement unitOfMeasurement, bool trackChanges);
        Task<ServiceResponseModel<List<UnitOfMeasurement>>> AddMultipleUnits(string restaurantId, List<UnitOfMeasurement> units, bool trackChanges);
        Task<ServiceResponseModel<List<UnitOfMeasurement>>> GetAllUOMByRes(string restaurantId, bool isActive, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveUnitOfMeasurement(UnitOfMeasurement unitOfMeasurement);

        Task<ServiceResponseModel<UnitOfMeasurement>> GetUnitOfMeasurement(string unitOfMeasurementId, bool trackChanges);

        Task<ServiceResponseModel<UnitOfMeasurement>> UpdateUnitOfMeasurement(UnitOfMeasurement newUnitOfMeasurement, bool trackChanges);
    }
}
