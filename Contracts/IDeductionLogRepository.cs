using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IDeductionLogRepository
    {
        IQueryable<DeductionLog> ListAllDeductionLog ( bool trackChanges);
        Task<ServiceResponseModel<List<DeductionLog>>> GetAllDeductionLogs(bool trackChanges);
        Task<ServiceResponseModel<List<DeductionLog>>> GetAllDeductionLogsByRestaurant(DateFilter model, string restaurantId, string storeLocationId, string activity, string item, bool trackChanges);
        Task<ServiceResponseModel<DeductionLog>> AddDeductionLog(DeductionLog DeductionLog, bool trackChanges);
        Task<ServiceResponseModel<DeductionLog>> AddDeductionLogs(List<DeductionLog> deductionLog, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveDeductionLog(DeductionLog DeductionLog);

        Task<ServiceResponseModel<DeductionLog>> GetDeductionLog(string DeductionLogId, bool trackChanges);

        Task<ServiceResponseModel<DeductionLog>> UpdateDeductionLog(DeductionLog DeductionLog, bool trackChanges);
    }
}
