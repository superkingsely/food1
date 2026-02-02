using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IOrderLogRepository
    {
        Task<ServiceResponseModel<List<OrderLog>>> GetAllOrderLogs(bool trackChanges);
        Task<ServiceResponseModel<List<OrderLog>>> GetAllOrderLogsByRestaurant(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<OrderLog>>> GetLogsByOrder(DateFilter model, string slug, string restaurantId, string revenueCenterId, bool trackChanges);
        IQueryable<OrderLog> ListAllOrderLog(bool trackChanges);
        Task<ServiceResponseModel<OrderLog>> AddOrderLog(OrderLog orderLog, bool trackChanges);
        Task<ServiceResponseModel<OrderLog>> AddOrderLogs(List<OrderLog> logs, bool trackChanges);
        Task<ServiceResponseModel<bool>> DeleteLogs(List<OrderLog> orderLog);
        Task<ServiceResponseModel<bool>> RemoveOrderLog(OrderLog orderLog);
        Task<ServiceResponseModel<OrderLog>> GetOrderLog(string orderLogId, bool trackChanges);
        Task<ServiceResponseModel<OrderLog>> UpdateOrderLog(OrderLog newOrderLog, bool trackChanges);
    }
}
