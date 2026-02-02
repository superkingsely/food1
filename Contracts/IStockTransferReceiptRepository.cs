using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IStockTransferReceiptRepository
    {
        IQueryable<StockTransferReceipt> ListAllStockTransferReceipt ( bool trackChanges);
        Task<ServiceResponseModel<List<StockTransferReceipt>>> GetAllStockTransferReceipts(bool trackChanges);
        Task<ServiceResponseModel<List<StockTransferReceipt>>> GetAllStockTransferReceiptsByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<StockTransferReceipt>> AddStockTransferReceipt(StockTransferReceipt stockTransferReceipt, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveStockTransferReceipt(StockTransferReceipt stockTransferReceipt);

        Task<ServiceResponseModel<StockTransferReceipt>> GetStockTransferReceipt(string stockTransferReceiptId, bool trackChanges);
        Task<ServiceResponseModel<List<StockTransferReceipt>>> GetByRequestId(string transferId, bool trackChanges);
        Task<ServiceResponseModel<List<StockTransferReceipt>>> GetBySTRId(string sTRId, bool trackChanges);

        Task<ServiceResponseModel<StockTransferReceipt>> UpdateStockTransferReceipt(StockTransferReceipt stockTransferReceipt, bool trackChanges);
    }
}
