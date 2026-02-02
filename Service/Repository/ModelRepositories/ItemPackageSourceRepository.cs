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
    internal class ItemPackageSourceRepository : RepositoryBase<ItemPackageSource>, IItemPackageSourceRepository
    {
        public ItemPackageSourceRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ItemPackageSource>> AddMulti(List<ItemPackageSource> items, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(items);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemPackageSource>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Items Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemPackageSource>()
                {
                    Message = "Failed to create Item",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveItemPackageSources(List<ItemPackageSource> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Package Source"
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
