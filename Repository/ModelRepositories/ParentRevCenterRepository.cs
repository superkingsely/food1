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
    internal class ParentRevenueCenterRepository : RepositoryBase<ParentRevenueCenter>, IParentRevenueCenterRepository
    {
        public ParentRevenueCenterRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<ParentRevenueCenter>> AddToItem(ParentRevenueCenter item, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(item);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ParentRevenueCenter>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == item.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ParentRevenueCenter>()
                {
                    Message = "Failed to create ",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<ParentRevenueCenter> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges);
        }


        public async Task<ServiceResponseModel<bool>> RemoveParentRevenueCenters(List<ParentRevenueCenter> sources)
        {
            if (!await DeleteRange(sources))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete "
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
