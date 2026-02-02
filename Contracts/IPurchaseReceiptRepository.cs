using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IPurchaseReceiptRepository
    {
        IQueryable<PurchaseReceipt> ListAllPurchaseReceipt (bool trackChanges);
        Task<ServiceResponseModel<List<PurchaseReceipt>>> GetAllPurchaseReceipts(bool trackChanges);
        Task<ServiceResponseModel<List<PurchaseReceipt>>> GetAllPurchaseReceiptsByRestaurant(DateFilter model,string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<PurchaseReceipt>>> GetAllPurchaseReceiptsByVendor(DateFilter model,string restaurantId, string vendorId, string storeLocationId,bool trackChanges);
        Task<ServiceResponseModel<PurchaseReceipt>> AddPurchaseReceipt(PurchaseReceipt purchaseReceipt, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemovePurchaseReceipt(PurchaseReceipt purchaseReceipt);

        Task<ServiceResponseModel<PurchaseReceipt>> GetPurchaseReceipt(string purchaseReceiptId, bool trackChanges);

        Task<ServiceResponseModel<PurchaseReceipt>> UpdatePurchaseReceipt(PurchaseReceipt purchaseReceipt, bool trackChanges);
    }
}
