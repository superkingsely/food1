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
    internal class ItemStockTransferRepository : RepositoryBase<ItemStockTransfer>, IItemStockTransferRepository
    {
        public ItemStockTransferRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ItemStockTransfer>> GetItemStockTransfer(string itemStockTransferId, bool trackChanges)
        {
            var itemStockTransfer = await FindByCondition(c => c.Id == itemStockTransferId, trackChanges);

            if (itemStockTransfer is null)
            {
                return new ServiceResponseModel<ItemStockTransfer>()
                {
                    Message = "Item Stock Transfer not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemStockTransfer>()
                {
                    Data = itemStockTransfer,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemStockTransfers(List<ItemStockTransfer> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Stock Transfers"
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
