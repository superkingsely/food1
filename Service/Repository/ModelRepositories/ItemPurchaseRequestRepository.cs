using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class ItemPurchaseRequestRepository : RepositoryBase<ItemPurchaseRequest>, IItemPurchaseRequestRepository
    {
        public ItemPurchaseRequestRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ItemPurchaseRequest>> GetItemPurchaseRequest(string itemPurchaseRequestId, bool trackChanges)
        {
            var itemPurchaseRequest = await FindByCondition(c => c.Id == itemPurchaseRequestId, trackChanges);

            if (itemPurchaseRequest is null)
            {
                return new ServiceResponseModel<ItemPurchaseRequest>()
                {
                    Message = "Item Purchase Request not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPurchaseRequest>()
                {
                    Data = itemPurchaseRequest,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemPurchaseRequests(List<ItemPurchaseRequest> itemPurchaseRequests)
        {
            if (!await DeleteRange(itemPurchaseRequests))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Purchase Request"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }


        }

       
    }
}
