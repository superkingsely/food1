using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IPurchaseOrderRepository
    {
        IQueryable<PurchaseOrder> ListAllPurchaseOrder (bool trackChanges);
        Task<ServiceResponseModel<List<PurchaseOrder>>> GetAllPurchaseOrders(bool trackChanges);
        Task<ServiceResponseModel<List<PurchaseOrder>>> GetAllPurchaseOrdersByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<PurchaseOrder>>> GetAllApprovedPurchaseOrdersByRestaurant(DateFilter model,string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<PurchaseOrder>>> GetCompletedPurchaseOrders(DateFilter model,string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<PurchaseOrder>> AddPurchaseOrder(PurchaseOrder purchaseOrder, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemovePurchaseOrder(PurchaseOrder purchaseOrder);

        Task<ServiceResponseModel<PurchaseOrder>> GetPurchaseOrder(string purchaseOrderId, bool trackChanges);

        Task<ServiceResponseModel<PurchaseOrder>> UpdatePurchaseOrder(PurchaseOrder purchaseOrder, bool trackChanges);
    }
}
