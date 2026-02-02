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
    internal class ItemClassSourceRepository : RepositoryBase<ItemClassSource>, IItemClassSourceRepository
    {
        public ItemClassSourceRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ItemClassSource>> AddMulti(List<ItemClassSource> items, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(items);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemClassSource>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Sources Added Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemClassSource>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemClassSources(List<ItemClassSource> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Class Source"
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
