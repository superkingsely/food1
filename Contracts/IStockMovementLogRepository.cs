using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IStockMovementLogRepository
    {
        Task<ServiceResponseModel<List<StockMovementLog>>> GetAllStockMovementLogs(bool trackChanges);
        Task<ServiceResponseModel<List<StockMovementLog>>> GetAllStockMovementLogsByRestaurant(string restaurantId, bool trackChanges);
        IQueryable<StockMovementLog> ListAllStockMovementLog(bool trackChanges);

        Task<ServiceResponseModel<StockMovementLog>> AddStockMovementLog(StockMovementLog stockMovementLog, bool trackChanges);
        Task<ServiceResponseModel<StockMovementLog>> AddMovementLogs(List<StockMovementLog> logs, bool trackChanges);
        Task<ServiceResponseModel<bool>> DeleteStock(List<StockMovementLog> stockMovementLog);
        

        Task<ServiceResponseModel<bool>> RemoveStockMovementLog(StockMovementLog stockMovementLog);

        Task<ServiceResponseModel<StockMovementLog>> GetStockMovementLog(string stockMovementLogId, bool trackChanges);

        Task<ServiceResponseModel<StockMovementLog>> UpdateStockMovementLog(StockMovementLog newStockMovementLog, bool trackChanges);
    }
}
