using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IPurchaseCostRepository
    {
        Task<ServiceResponseModel<PurchaseCost>> GetPurchaseCost(string purchaseCostId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemovePurchaseCosts(List<PurchaseCost> Costs);
        
    }
}
