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
    internal class ItemSourceRepository : RepositoryBase<ItemSource>, IItemSourceRepository
    {
        public ItemSourceRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ItemSource>> AddItem(ItemSource item, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(item);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemSource>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == item.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemSource>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<ItemSource>> AddMulti(List<ItemSource> items, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(items);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemSource>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Items Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemSource>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemSources(List<ItemSource> sources)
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
