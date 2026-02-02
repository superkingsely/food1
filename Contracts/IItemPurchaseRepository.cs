using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IItemPurchaseRepository
    {
        Task<ServiceResponseModel<List<ItemPurchase>>> GetAllItemPurchase(bool trackChanges);

        Task<ServiceResponseModel<ItemPurchase>> AddItemPurchase(ItemPurchase itemPurchase, bool trackChanges);

        //Task<ServiceResponseModel<bool>> RemoveItemPurchase(ItemPurchase itemPurchase);

        Task<ServiceResponseModel<ItemPurchase>> GetItemPurchase(string itemPurchaseId, bool trackChanges);

        //Task<ServiceResponseModel<ItemPurchase>> UpdateItemPurchase(ItemPurchase newItemPurchase, bool trackChanges);
    }
}
