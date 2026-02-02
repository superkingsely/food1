using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemStockTransferRepository
    {
        Task<ServiceResponseModel<ItemStockTransfer>> GetItemStockTransfer(string itemStockTransferId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemStockTransfers(List<ItemStockTransfer> Requests);
        
    }
}
