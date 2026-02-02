using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IStockTakeRepository
    {
        IQueryable<StockTake> ListAllStockTake ( bool trackChanges);
        Task<ServiceResponseModel<List<StockTake>>> GetAllStockTakes(bool trackChanges);
        Task<ServiceResponseModel<List<StockTake>>> GetAllStockTakesByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<StockTake>> AddStockTake(StockTake stockTake, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveStockTake(StockTake stockTake);

        Task<ServiceResponseModel<StockTake>> GetStockTake(string stockTakeId, bool trackChanges);

        Task<ServiceResponseModel<StockTake>> UpdateStockTake(StockTake stockTake, bool trackChanges);
    }
}
