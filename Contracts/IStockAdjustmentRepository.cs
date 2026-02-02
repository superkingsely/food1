using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IStockAdjustmentRepository
    {
        IQueryable<StockAdjustment> ListAllStockAdjustment ( bool trackChanges);
        Task<ServiceResponseModel<List<StockAdjustment>>> GetAllStockAdjustments(bool trackChanges);
        Task<ServiceResponseModel<List<StockAdjustment>>> GetAllStockAdjustmentsByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<StockAdjustment>> AddStockAdjustment(StockAdjustment stockAdjustment, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveStockAdjustment(StockAdjustment stockAdjustment);

        Task<ServiceResponseModel<StockAdjustment>> GetStockAdjustment(string stockAdjustmentId, bool trackChanges);

        Task<ServiceResponseModel<StockAdjustment>> UpdateStockAdjustment(StockAdjustment stockAdjustment, bool trackChanges);
    }
}
