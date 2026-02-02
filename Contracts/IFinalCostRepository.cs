using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IFinalCostRepository
    {
        IQueryable<FinalCost> ListAllFinalCost (bool trackChanges);
        Task<ServiceResponseModel<List<FinalCost>>> GetAllFinalCosts(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<FinalCost>>> GetAllFinalCostsByRestaurant(DateTime? shiftStart, DateTime? shiftEnd, string restaurantId, string storeLocationId, bool trackChanges);
        Task<ServiceResponseModel<FinalCost>> AddFinalCost(FinalCost shifts, bool trackChanges);
        Task<ServiceResponseModel<List<FinalCost>>> AddMulti(List<FinalCost> units, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveFinalCost(FinalCost finalCost);
        Task<ServiceResponseModel<bool>> RemoveFinalCosts(List <FinalCost> finalCosts);
        Task<ServiceResponseModel<FinalCost>> GetFinalCost(string finalCostId, bool trackChanges);
        Task<ServiceResponseModel<FinalCost>> UpdateFinalCost(FinalCost finalCost, bool trackChanges);
        Task<ServiceResponseModel<List<FinalCost>>> UpdateFinalCosts(List<FinalCost> finalCosts, bool trackChanges);
    }
}
