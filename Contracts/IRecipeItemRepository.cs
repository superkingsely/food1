using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IRecipeItemRepository
    {
        Task<ServiceResponseModel<bool>> RemoveRecipeItems(List<RecipeItem> recipeItems);
        Task<ServiceResponseModel<RecipeItem>> AddRecipeItem(List<RecipeItem> itemRecipe, bool trackChanges);

    }
}