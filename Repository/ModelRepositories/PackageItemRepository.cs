using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class PackageItemRepository : RepositoryBase<PackageItem>, IPackageItemRepository
    {
        public PackageItemRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }
        
        
        
        public async Task<ServiceResponseModel<bool>> RemovePackageItems(List <PackageItem> PackageItems)
        {
            if (!await DeleteRange(PackageItems))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete package items"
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