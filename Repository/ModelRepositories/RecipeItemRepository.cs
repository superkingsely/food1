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
    public class RecipeItemRepository : RepositoryBase<RecipeItem>, IRecipeItemRepository
    {
        public RecipeItemRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<RecipeItem>> AddRecipeItem(List<RecipeItem> itemRecipe, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(itemRecipe);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<RecipeItem>()
                {
                    //Data = await ListAll(trackChanges)
                    //.FirstOrDefaultAsync(c => c.Id == itemRecipe.),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<RecipeItem>()
                {
                    Message = "Failed to add ItemRecipe",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveRecipeItems(List<RecipeItem> recipeItems)
        {
            if (!await DeleteRange(recipeItems))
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
