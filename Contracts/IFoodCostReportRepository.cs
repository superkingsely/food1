using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IFoodCostReportRepository
    {
        IQueryable<FoodCostReport> ListAllFoodCostReport (bool trackChanges);
        Task<ServiceResponseModel<List<FoodCostReport>>> GetAllFoodCostReports(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<FoodCostReport>>> GetAllFoodCostReportsByRestaurant(DateFilter model, string restaurantId, string storeLocationId,bool trackChanges);
        Task<ServiceResponseModel<FoodCostReport>> AddFoodCostReport(FoodCostReport FoodCostReport, bool trackChanges);
        Task<ServiceResponseModel<List<FoodCostReport>>> AddMulti(List<FoodCostReport> units, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveFoodCostReport(FoodCostReport FoodCostReport);
        Task<ServiceResponseModel<FoodCostReport>> GetFoodCostReport(string FoodCostReportId, bool trackChanges);
        Task<ServiceResponseModel<FoodCostReport>> UpdateFoodCostReport(FoodCostReport FoodCostReport, bool trackChanges);
        Task<ServiceResponseModel<List<FoodCostReport>>> UpdateFoodCostReports(List<FoodCostReport> foodCostReports, bool trackChanges);
    }
}
