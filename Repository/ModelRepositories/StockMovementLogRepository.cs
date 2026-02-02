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
    internal class StockMovementLogRepository : RepositoryBase<StockMovementLog>, IStockMovementLogRepository
    {
        public StockMovementLogRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<StockMovementLog>> AddStockMovementLog(StockMovementLog stockMovementLog, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(stockMovementLog);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StockMovementLog>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == stockMovementLog.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<StockMovementLog>()
                {
                    Message = "Failed to create StockMovementLog",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<StockMovementLog>> AddMovementLogs(List<StockMovementLog> logs, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(logs);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<StockMovementLog>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == order.Id),
                    Status = ResponseStatus.Success,
                    Message = "Stock Movements Added Successfully "
                };
            }
            else
            {
                return new ServiceResponseModel<StockMovementLog>()
                {
                    Message = "Failed to add Stock Movements ",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<StockMovementLog> ListAllStockMovementLog(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<List<StockMovementLog>>> GetAllStockMovementLogs(bool trackChanges)
        {
            var stockMovementLog = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (stockMovementLog.Count <= 0)
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {
                    Message = "No content",
                    Data = new List<StockMovementLog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = stockMovementLog,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<StockMovementLog>>> GetAllStockMovementLogsByRestaurant(string restaurantId, bool trackChanges)
        {
            var stockMovementLog = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (stockMovementLog.Count <= 0)
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {
                    Message = "No content",
                    Data = new List<StockMovementLog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<StockMovementLog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = stockMovementLog,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<StockMovementLog>> GetStockMovementLog(string stockMovementLogId, bool trackChanges)
        {
             var stockMovementLog = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == stockMovementLogId);

            if (stockMovementLog is null)
            {
                return new ServiceResponseModel<StockMovementLog>()
                {
                    Message = "StockMovementLog not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<StockMovementLog>()
                {
                    Data = stockMovementLog,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveStockMovementLog(StockMovementLog stockMovementLog)
        {
            if (!await Delete(stockMovementLog))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Stock Movement Log"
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

        public async Task<ServiceResponseModel<bool>> DeleteStock(List<StockMovementLog> stockMovementLog)
        {
            if (!await DeleteRange(stockMovementLog))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Stock Movement Logs"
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

        public async Task<ServiceResponseModel<StockMovementLog>> UpdateStockMovementLog(StockMovementLog newStockMovementLog, bool trackChanges)
        {
            await Update(newStockMovementLog);
            return await GetStockMovementLog(newStockMovementLog.Id, trackChanges);
        }
    }
}
