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
    internal class ItemPurchaseRepository : RepositoryBase<ItemPurchase>, IItemPurchaseRepository
    {
        public ItemPurchaseRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ItemPurchase>> AddItemPurchase(ItemPurchase itemPurchase, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(itemPurchase);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemPurchase>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == itemPurchase.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPurchase>()
                {
                    Message = "Failed to create ItemPurchase",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemPurchase>>> GetAllItemPurchase(bool trackChanges)
        {
            var itemPurchase = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemPurchase.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemPurchase>>()
                {
                    Message = "No content",
                    Data = new List<ItemPurchase>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemPurchase>>()
                {
                    Status = ResponseStatus.Success,
                    Data = itemPurchase,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<ItemPurchase>> GetItemPurchase(string itemPurchaseId, bool trackChanges)
        {
            var itemPurchase = await FindByCondition(c => c.Id == itemPurchaseId, trackChanges);

            if (itemPurchase is null)
            {
                return new ServiceResponseModel<ItemPurchase>()
                {
                    Message = "ItemPurchase not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPurchase>()
                {
                    Data = itemPurchase,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }
    }
}
