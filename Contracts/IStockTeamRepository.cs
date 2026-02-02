using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IStockTeamsRepository
    {
        //Task<ServiceResponseModel<List<StockTeams>>> GetAllStockTeams(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveStockTeams(List<StockTeams> stockTeams);
        
    }
}
