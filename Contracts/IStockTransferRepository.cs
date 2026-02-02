using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IStockTransferRepository
    {
        IQueryable<StockTransfer> ListAllStockTransfer ( bool trackChanges);
        Task<ServiceResponseModel<List<StockTransfer>>> GetAllStockTransfers(bool trackChanges);
        Task<ServiceResponseModel<List<StockTransfer>>> GetAllStockTransfersByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<StockTransfer>>> GetAllInTransit(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<StockTransfer>> AddStockTransfer(StockTransfer stockTransfer, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveStockTransfer(StockTransfer stockTransfer);

        Task<ServiceResponseModel<StockTransfer>> GetStockTransfer(string stockTransferId, bool trackChanges);

        Task<ServiceResponseModel<StockTransfer>> UpdateStockTransfer(StockTransfer stockTransfer, bool trackChanges);
    }
}
