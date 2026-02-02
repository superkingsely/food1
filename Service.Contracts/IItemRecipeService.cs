using Entities.DataTransferObjects;

namespace Service.Contracts
{
    public interface IItemRecipeService
    {
        Task<ServiceResponseModel<List<GetItemRecipeDto>>> GetAllRecipes();
        Task<ServiceResponseModel<List<GetOfficeItemRecipeDto>>> GetAllItemRecipesByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOfficeItemRecipeDto>>> GetAllItemRecipesByRevCenter(string restaurantId,string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemRecipeDto>>> POSGetAllItemRecipesByRevCenter(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemRecipeDto>>> GetAllItemRecipesByItemClass(string itemClassId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemRecipeDto>>> GetAllItemRecipesByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<GetItemRecipeDtoV2>> GetItemRecipe(string itemRecipeId, bool trackChanges);
        Task<ServiceResponseModel<GetItemRecipeDtoV2>> AddItemRecipe(AddItemRecipeDtoV2 model, bool trackChanges);
        Task<ServiceResponseModel<GetItemRecipeDto>> AddMultipleItemRecipe(List<AddItemRecipeDto> itemRecipeDto, bool trackChanges);
        //Task<ServiceResponseModel<GetItemRecipeDto>> AddItemRecipeToRevs(AddItemRecipeDto itemRecipeDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemRecipeDto>> AddItemToRecipe(string itemRecipeId, List<AddRecipeItemDto> model, bool trackChanges);
        Task<ServiceResponseModel<GetItemRecipeDto>> UpdateItemRecipe(string itemRecipeId, UpdateItemRecipeDto model);
        Task<ServiceResponseModel<GetItemRecipeDto>> ToggleItemRecipe(string itemRecipeId);
        Task<ServiceResponseModel<bool>> RemoveItemRecipe(string itemRecipeId);
    }
}
