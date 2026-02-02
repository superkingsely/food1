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
    internal class ItemStockTransferReceiptRepository : RepositoryBase<ItemStockTransferReceipt>, IItemStockTransferReceiptRepository
    {
        public ItemStockTransferReceiptRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ItemStockTransferReceipt>> GetItemStockTransferReceipt(string receiptId, bool trackChanges)
        {
            var ItemStockTransferReceipt = await ListAll(trackChanges)
            .Include(c => c.Item)
            .Include(c => c.ItemStockTransfer)
            .Include(c => c.UnitOfMeasurementRelationship)
            .FirstOrDefaultAsync(c => c.Id == receiptId);

            if (ItemStockTransferReceipt is null)
            {
                return new ServiceResponseModel<ItemStockTransferReceipt>()
                {
                    Message = "Item Stock Transfer Receipt not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemStockTransferReceipt>()
                {
                    Data = ItemStockTransferReceipt,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<ItemStockTransferReceipt>> UpdateItemStockTransferReceipts(List<ItemStockTransferReceipt> newItemStockTransferReceipts)
        {
            if (newItemStockTransferReceipts.Count() <= 0)
            {
                return new ServiceResponseModel<ItemStockTransferReceipt>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Items Cannot Be Empty"
                };
            }

            if (!await UpdateRange(newItemStockTransferReceipts))
            {
                return new ServiceResponseModel<ItemStockTransferReceipt>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "Failed To Update Items"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemStockTransferReceipt>()
                {
                Status = ResponseStatus.Success,
                Message = "Updated Successfully"
            };
        }
    }
          
    

        public async Task<ServiceResponseModel<bool>> RemoveItemStockTransferReceipts(List<ItemStockTransferReceipt> sources)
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
