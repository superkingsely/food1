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
    public class RecipeParentRepository : RepositoryBase<RecipeParent>, IRecipeParentRepository
    {
        public RecipeParentRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }
        
        
        
        public async Task<ServiceResponseModel<bool>> RemoveRecipeParentItems(List <RecipeParent> recipeParents)
        {
            if (!await DeleteRange(recipeParents))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete recipe parent items"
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