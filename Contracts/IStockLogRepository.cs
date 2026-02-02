using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IStockLogRepository
    {
        IQueryable<StockLog> ListAllStockLog ( bool trackChanges);
        Task<ServiceResponseModel<List<StockLog>>> GetAllStockLogs(bool trackChanges);
        Task<ServiceResponseModel<List<StockLog>>> GetAllStockLogsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<StockLog>> AddStockLog(StockLog stockLog, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveStockLog(StockLog stockLog);

        Task<ServiceResponseModel<StockLog>> GetStockLog(string stockLogId, bool trackChanges);

        Task<ServiceResponseModel<StockLog>> UpdateStockLog(StockLog stockLog, bool trackChanges);
    }
}
