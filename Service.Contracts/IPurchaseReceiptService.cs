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
    public interface IPurchaseReceiptService
    {
        Task<ServiceResponseModel<GetPurchaseReceiptDto>> ApprovePurchaseReceipt(string PurchaseReceiptId, ApprovePurchaseReceipt model);
        Task<ServiceResponseModel<GetPurchaseReceiptDto>> RejectPurchaseReceipt(string purchaseReceiptId, RejectPurchaseReceipt model);
        Task<ServiceResponseModel<List<GetPurchaseReceiptDto>>> GetAllPurchaseReceipt(DateFilter model,string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetPurchaseReceiptDto>>> GetAllPurchaseReceiptByVendor(DateFilter model,string restaurantId, string vendorId, string storeLocationId, bool trackChanges);

        Task<ServiceResponseModel<GetPurchaseReceiptDto>> GetPurchaseReceipt(string purchaseReceiptId, bool trackChanges);

        Task<ServiceResponseModel<GetPurchaseReceiptDto>> AddPurchaseReceipt(CreatePurchaseReceiptDto purchaseReceiptDto, bool trackChanges);

        Task<ServiceResponseModel<GetPurchaseReceiptDto>> UpdatePurchaseReceipt(string purchaseReceiptId, UpdatePurchaseReceiptDto model);
        Task<ServiceResponseModel<GetPurchaseReceiptDto>> UpdateReceiptImage(string purchaseReceiptId, UpdateReceiptImageDto model);

        Task<ServiceResponseModel<GetPurchaseReceiptDto>> TogglePurchaseReceipt(string purchaseReceiptId);
    }
}
