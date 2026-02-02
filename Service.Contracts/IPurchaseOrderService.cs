using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IPurchaseOrderService
    {
        Task<ServiceResponseModel<GetPurchaseOrderDto>> ApprovePurchaseOrder(string purchaseOrderId, ApprovePurchaseOrder model);
        Task<ServiceResponseModel<GetPurchaseOrderDto>> RejectPurchaseOrder(string purchaseOrderId, ApprovePurchaseOrder model);
        Task<ServiceResponseModel<List<GetPurchaseOrderDto>>> GetAllPurchaseOrder(DateFilter model,string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetPurchaseOrderDto>>> GetAllApprovedPurchaseOrder(DateFilter model,string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetPurchaseOrderDto>>> GetAllCompletedPurchaseOrder(DateFilter model,string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetPurchaseOrderDto>> GetPurchaseOrder(string purchaseOrderId, bool trackChanges);

       // Task<ServiceResponseModel<GetPurchaseOrderDto>> AddPurchaseOrder(AddPurchaseOrderDto PurchaseOrderDto, bool trackChanges);

        Task<ServiceResponseModel<GetPurchaseOrderDto>> UpdatePurchaseOrder(string purchaseOrderId, UpdatePurchaseOrderDto model);
        Task<ServiceResponseModel<GetPurchaseOrderDto>> DraftPurchaseOrder(string purchaseOrderId);

        Task<ServiceResponseModel<GetPurchaseOrderDto>> TogglePurchaseOrder(string purchaseOrderId);
    }
}
