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
    public class PackageParentRepository : RepositoryBase<PackageParentItem>, IPackageParentRepository
    {
        public PackageParentRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }
        
        
        
        public async Task<ServiceResponseModel<bool>> RemovePackageParentItems(List <PackageParentItem> PackageParentItems)
        {
            if (!await DeleteRange(PackageParentItems))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete package parent items"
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