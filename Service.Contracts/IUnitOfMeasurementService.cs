using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IUnitOfMeasurementService
    {
        Task<ServiceResponseModel<List<GetUnitOfMeasurementDto>>> GetAllUnitOfMeasurement();
        Task<ServiceResponseModel<List<GetUnitOfMeasurementDto>>> GetAllUnitOfMeasurementByRes(string restaurantId);

        Task<ServiceResponseModel<GetUnitOfMeasurementDto>> GetUnitOfMeasurement(string unitOfMeasurementId, bool trackChanges);

        Task<ServiceResponseModel<GetUnitOfMeasurementDto>> AddUnitOfMeasurement(AddUnitOfMeasurementDto unitOfMeasurementDto, bool trackChanges);
        Task<ServiceResponseModel<List<GetUnitOfMeasurementDto>>> AddMulti(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetUnitOfMeasurementDto>> UpdateUnitOfMeasurement(string unitOfMeasurementId, UpdateUnitOfMeasurementDto model);

        Task<ServiceResponseModel<GetUnitOfMeasurementDto>> ToggleUnitOfMeasurement(string unitOfMeasurementId);
    }
}
