using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemRequestRepository
    {
        Task<ServiceResponseModel<bool>> RemoveItemRequests(List<ItemRequest> Requests);
        Task<ServiceResponseModel<ItemRequest>> GetItemRequest(string itemRequestId, bool trackChanges);
        
    }
}
