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
    public class StockLogRepository : RepositoryBase<StockLog>, IStockLogRepository
    {
        public StockLogRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<StockLog>> AddStockLog(StockLog stockLog, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(stockLog);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StockLog>()
                {
                    Data = await FindByCondition(c => c.Id == stockLog.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<StockLog>()
                {
                    Message = "Failed to create stock log",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<StockLog> ListAllStockLog (bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<List<StockLog>>> GetAllStockLogs(bool trackChanges)
        {
            var StockLogs = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(StockLogs.Count <= 0)
            {
                return new ServiceResponseModel<List<StockLog>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockLog>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockLog>>()
                {
                    Message = "success",
                    Data = StockLogs,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockLog>>> GetAllStockLogsByRestaurant(string restaurantId, bool trackChanges)
        {
            var StockLog = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (StockLog.Count <= 0)
            {
                return new ServiceResponseModel<List<StockLog>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<StockLog>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockLog>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = StockLog
                };
            }
        }

        public async Task<ServiceResponseModel<StockLog>> GetStockLog(string stockLogId, bool trackChanges)
        {
             var StockLog = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == stockLogId);

            if(StockLog is null)
            {
                return new ServiceResponseModel<StockLog>()
                {
                    Message = "stock log not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<StockLog>()
                {
                    Data = StockLog,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveStockLog(StockLog stockLog)
        {
            if(!await Delete(stockLog))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete stock log",
                    Data = false
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Data = true,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<StockLog>> UpdateStockLog(StockLog stockLog, bool trackChanges)
        {
            await Update(stockLog);
            return await GetStockLog(stockLog.Id, trackChanges);
        }
    }
}
