using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IFoodCostRepository
    {
        IQueryable<FoodCost> ListAllFoodCost ( bool trackChanges);
        Task<ServiceResponseModel<List<FoodCost>>> GetAllFoodCosts(bool trackChanges);
        Task<ServiceResponseModel<List<FoodCost>>> GetAllFoodCostsByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<FoodCost>> AddFoodCost(FoodCost FoodCost, bool trackChanges);
        Task<ServiceResponseModel<FoodCost>> AddFoodCosts(List<FoodCost> foodCost, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveFoodCost(FoodCost FoodCost);

        Task<ServiceResponseModel<FoodCost>> GetFoodCost(string FoodCostId, bool trackChanges);

        Task<ServiceResponseModel<FoodCost>> UpdateFoodCost(FoodCost FoodCost, bool trackChanges);
    }
}
