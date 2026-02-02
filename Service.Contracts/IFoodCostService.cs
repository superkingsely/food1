using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IFoodCostService
    {
        Task<ServiceResponseModel<List<FinalCostDto>>> TotalFoodCostReport(DateFilter model, string restaurantId,  bool trackChanges);
        Task<ServiceResponseModel<List<FinalCostDto>>> FoodCostReport(DateFilter model, string restaurantId, string revenueCenterId,  bool trackChanges);
        Task<ServiceResponseModel<List<FinalCostDto>>> GetAllFoodCosts(DateFilter model, string restaurantId, string revenueCenterId);
       Task<ServiceResponseModel<FinalCostDto>> UpdateFoodCost(string foodCostId, List<UpdateFoodCostDto> model);
    }
}
