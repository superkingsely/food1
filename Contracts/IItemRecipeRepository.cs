using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IItemRecipeRepository
    {
        Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipe(bool trackChanges);
        Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipeByRestaurant(string restaurantId,bool trackChanges);
        Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipeByRevCenter(string restaurantId, string revenueCenterId,bool trackChanges);
        Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipesByItemClass(string itemClassId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemRecipe>>> GetAllItemRecipesByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<ItemRecipe>> AddItemRecipe(ItemRecipe itemRecipe, bool trackChanges);
        Task<ServiceResponseModel<ItemRecipe>> AddMultipleItems(List<ItemRecipe> items, bool trackChanges);
        IQueryable<ItemRecipe> ListItemRecipes(bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveItemRecipe(ItemRecipe itemRecipe);

        Task<ServiceResponseModel<ItemRecipe>> GetItemRecipe(string itemRecipeId, bool trackChanges);

        Task<ServiceResponseModel<ItemRecipe>> UpdateItemRecipe(ItemRecipe newItemRecipe, bool trackChanges);
    }
}
