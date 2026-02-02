using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class OrderLogRepository : RepositoryBase<OrderLog>, IOrderLogRepository
    {
        public OrderLogRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<OrderLog>> AddOrderLog(OrderLog orderLog, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(orderLog);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<OrderLog>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == orderLog.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<OrderLog>()
                {
                    Message = "Failed to create OrderLog",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<OrderLog>> AddOrderLogs(List<OrderLog> logs, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(logs);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<OrderLog>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == order.Id),
                    Status = ResponseStatus.Success,
                    Message = "Stock Movements Added Successfully "
                };
            }
            else
            {
                return new ServiceResponseModel<OrderLog>()
                {
                    Message = "Failed to add Stock Movements ",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<OrderLog> ListAllOrderLog(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<List<OrderLog>>> GetAllOrderLogs(bool trackChanges)
        {
            var OrderLog = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Order)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (OrderLog.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderLog>>()
                {
                    Message = "No content",
                    Data = new List<OrderLog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderLog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = OrderLog,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<OrderLog>>> GetAllOrderLogsByRestaurant(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var OrderLog = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (OrderLog.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderLog>>()
                {
                    Message = "No content",
                    Data = new List<OrderLog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderLog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = OrderLog,
                    Message = "success"
                };
            }
        }
        
        public async Task<ServiceResponseModel<List<OrderLog>>> GetLogsByOrder(DateFilter model, string slug, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var OrderLog = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.Order.Slug == slug)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Order)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (OrderLog.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderLog>>()
                {
                    Message = "No content",
                    Data = new List<OrderLog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderLog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = OrderLog,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<OrderLog>> GetOrderLog(string orderLogId, bool trackChanges)
        {
            var OrderLog = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Order)
               .OrderByDescending(c => c.DateCreated)
               .FirstOrDefaultAsync(c => c.Id == orderLogId);

            if (OrderLog is null)
            {
                return new ServiceResponseModel<OrderLog>()
                {
                    Message = "OrderLog not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<OrderLog>()
                {
                    Data = OrderLog,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveOrderLog(OrderLog orderLog)
        {
            if (!await Delete(orderLog))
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

        public async Task<ServiceResponseModel<bool>> DeleteLogs(List<OrderLog> orderLog)
        {
            if (!await DeleteRange(orderLog))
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

        public async Task<ServiceResponseModel<OrderLog>> UpdateOrderLog(OrderLog newOrderLog, bool trackChanges)
        {
            await Update(newOrderLog);
            return await GetOrderLog(newOrderLog.Id, trackChanges);
        }
    }
}
