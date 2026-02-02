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
    internal class ItemRevenueCenterRepository : RepositoryBase<ItemRevenueCenter>, IItemRevenueCenterRepository
    {
        public ItemRevenueCenterRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ItemRevenueCenter>> AddToItem(ItemRevenueCenter item, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(item);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemRevenueCenter>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == item.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemRevenueCenter>()
                {
                    Message = "Failed to create ",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<ItemRevenueCenter> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges);
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemRevenueCenters(List<ItemRevenueCenter> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Source"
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
