using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IItemLogRepository
    {
        Task<ServiceResponseModel<List<ItemLog>>> GetAllItemLogs(bool trackChanges);
        Task<ServiceResponseModel<List<ItemLog>>> GetAllItemLogsByRestaurant(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemLog>>> GetLogsByItem(DateFilter model, string slug, string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<ItemLog>> AddItemLog(ItemLog ItemLog, bool trackChanges);
        Task<ServiceResponseModel<ItemLog>> GetItemLog(string ItemLogId, bool trackChanges);
        Task<ServiceResponseModel<ItemLog>> UpdateItemLog(ItemLog newItemLog, bool trackChanges);
    }
}
