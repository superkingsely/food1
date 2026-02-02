using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemStockTransferReceiptRepository
    {
        Task<ServiceResponseModel<ItemStockTransferReceipt>> GetItemStockTransferReceipt(string receiptId, bool trackChanges);
        Task<ServiceResponseModel<ItemStockTransferReceipt>> UpdateItemStockTransferReceipts(List<ItemStockTransferReceipt> newItemStockTransferReceipts);
        //Task<ServiceResponseModel<bool>> RemoveItemStockTransferReceipts(List<ItemStockTransferReceipt> Requests);
        
    }
}
