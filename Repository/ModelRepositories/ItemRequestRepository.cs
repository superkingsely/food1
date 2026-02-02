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
    internal class ItemRequestRepository : RepositoryBase<ItemRequest>, IItemRequestRepository
    {
        public ItemRequestRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

         public async Task<ServiceResponseModel<ItemRequest>> GetItemRequest(string itemRequestId, bool trackChanges)
        {
            //var item = await FindByCondition(c => c.Id == itemId, trackChanges);
            var item = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemRequestId);
                

            if (item is null)
            {
                return new ServiceResponseModel<ItemRequest>()
                {
                    Message = "Item not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemRequest>()
                {
                    Data = item,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemRequests(List<ItemRequest> itemRequests)
        {
            if (!await DeleteRange(itemRequests))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Request"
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
