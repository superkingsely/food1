using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class StockTeamsRepository : RepositoryBase<StockTeams>, IStockTeamsRepository
    {
        public StockTeamsRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        // public async Task<ServiceResponseModel<List<StockTeams>>> GetAllStockTeams(string restaurantId, bool trackChanges)
        // {
        //     var StockTeamss = await ListAll(trackChanges)
        //         .Where(c => c.Item.RestaurantId == restaurantId)
        //         .Include(c => c.Item.Restaurant)
        //         .OrderByDescending(c => c.DateCreated)
        //         .ToListAsync();

        //     if(StockTeamss.Count <= 0)
        //     {
        //         return new ServiceResponseModel<List<StockTeams>>()
        //         {
        //             Message = "No content",
        //             Status = ResponseStatus.NoContent,
        //             Data = new List<StockTeams>()
        //         };
        //     }
        //     else
        //     {
        //         return new ServiceResponseModel<List<StockTeams>>()
        //         {
        //             Message = "success",
        //             Data = StockTeamss,
        //             Status = ResponseStatus.Success
        //         };
        //     }
        // }


        public async Task<ServiceResponseModel<bool>> RemoveStockTeams(List<StockTeams> stockTeams)
        {
            if (!await DeleteRange(stockTeams))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Source"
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
