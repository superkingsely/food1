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
    internal class ItemPurchaseReceiptRepository : RepositoryBase<ItemPurchaseReceipt>, IItemPurchaseReceiptRepository
    {
        public ItemPurchaseReceiptRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ItemPurchaseReceipt>> GetItemPurchaseReceipt(string itemPurchaseReceiptId, bool trackChanges)
        {
            var itemPurchaseReceipt = await FindByCondition(c => c.Id == itemPurchaseReceiptId, trackChanges);

            if (itemPurchaseReceipt is null)
            {
                return new ServiceResponseModel<ItemPurchaseReceipt>()
                {
                    Message = "Item Purchase Receipt not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPurchaseReceipt>()
                {
                    Data = itemPurchaseReceipt,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<ItemPurchaseReceipt>> UpdateItems(List<ItemPurchaseReceipt> newItem, bool trackChanges)
        {
            var isAddedSuccessfully = await UpdateRange(newItem);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemPurchaseReceipt>()
                {
                
                    Status = ResponseStatus.Success,
                    Message = "Items Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPurchaseReceipt>()
                {
                    Message = "Failed to Update",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemPurchaseReceipts(List<ItemPurchaseReceipt> items)
        {
            if (!await DeleteRange(items))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete Item Purchase Receipt"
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
