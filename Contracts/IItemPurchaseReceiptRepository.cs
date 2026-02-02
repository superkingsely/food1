using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IItemPurchaseReceiptRepository
    {
        Task<ServiceResponseModel<ItemPurchaseReceipt>> UpdateItems(List<ItemPurchaseReceipt> newItem, bool trackChanges);
        Task<ServiceResponseModel<ItemPurchaseReceipt>> GetItemPurchaseReceipt(string itemPurchaseReceiptId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemPurchaseReceipts(List<ItemPurchaseReceipt> items);

    }
}
