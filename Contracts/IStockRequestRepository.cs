using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IStockRequestRepository
    {
        IQueryable<StockRequest> ListAllStockRequest ( bool trackChanges);
        Task<ServiceResponseModel<List<StockRequest>>> GetAllStockRequests(bool trackChanges);
        Task<ServiceResponseModel<List<StockRequest>>> GetAllStockRequestsByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<StockRequest>> AddStockRequest(StockRequest stockRequest, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveStockRequest(StockRequest stockRequest);

        Task<ServiceResponseModel<StockRequest>> GetStockRequest(string stockRequestId, bool trackChanges);

        Task<ServiceResponseModel<StockRequest>> UpdateStockRequest(StockRequest stockRequest, bool trackChanges);
    }
}
