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
    public class PackageRecipeRepository : RepositoryBase<PackageRecipeItem>, IPackageRecipeRepository
    {
        public PackageRecipeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }
        
        
        
        public async Task<ServiceResponseModel<bool>> RemovePackageRecipeItems(List <PackageRecipeItem> PackageRecipeItems)
        {
            if (!await DeleteRange(PackageRecipeItems))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete PackageRecipe items"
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