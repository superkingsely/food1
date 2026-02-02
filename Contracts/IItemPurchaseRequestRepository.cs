using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemPurchaseRequestRepository
    {
        Task<ServiceResponseModel<ItemPurchaseRequest>> GetItemPurchaseRequest(string itemPurchaseRequestId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemPurchaseRequests(List<ItemPurchaseRequest> Requests);
        
    }
}
