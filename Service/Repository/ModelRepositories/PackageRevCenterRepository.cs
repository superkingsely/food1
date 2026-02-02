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
    internal class PackageRevenueCenterRepository : RepositoryBase<PackageRevenueCenter>, IPackageRevenueCenterRepository
    {
        public PackageRevenueCenterRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<PackageRevenueCenter>> AddToItem(PackageRevenueCenter item, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(item);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<PackageRevenueCenter>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == item.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<PackageRevenueCenter>()
                {
                    Message = "Failed to create ",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<PackageRevenueCenter> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges);
        }


        public async Task<ServiceResponseModel<bool>> RemovePackageRevenueCenters(List<PackageRevenueCenter> sources)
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
