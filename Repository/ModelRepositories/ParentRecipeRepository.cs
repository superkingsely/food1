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
    public class ParentRecipeRepository : RepositoryBase<ParentRecipe>, IParentRecipeRepository
    {
        public ParentRecipeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }


        public async Task<ServiceResponseModel<bool>> RemoveParentRecipes(List <ParentRecipe> parentRecipes)
        {
            if (!await DeleteRange(parentRecipes))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete recipe items"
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
