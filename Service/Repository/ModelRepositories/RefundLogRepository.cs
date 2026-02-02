using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class RefundLogRepository : RepositoryBase<RefundLog>, IRefundLogRepository
    {
        public RefundLogRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<RefundLog>> AddRefundLog(RefundLog refundLog, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(refundLog);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<RefundLog>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == refundLog.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<RefundLog>()
                {
                    Message = "Failed to create Refund Log",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<RefundLog> ListAllRefundLog ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<List<RefundLog>>> GetAllRefundLogs(bool trackChanges)
        {
            var  refundLogs=  await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RefundedByUser)
                .Include(c => c.Order.Items)
                .ThenInclude(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(refundLogs.Count <= 0)
            {
                return new ServiceResponseModel<List<RefundLog>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RefundLog>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<RefundLog>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = refundLogs
                };
            }
        }

        public async Task<ServiceResponseModel<List<RefundLog>>> GetAllRefundLogsByRestaurantId(DateFilter model, string restaurantId, bool trackChanges)
        {
            var RefundLogs = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RefundedByUser)
                .Include(c => c.Order.Items)
                .ThenInclude(c => c.Item)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (RefundLogs.Count <= 0)
            {
                return new ServiceResponseModel<List<RefundLog>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<RefundLog>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<RefundLog>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = RefundLogs
                };
            }
        }

        public async Task<ServiceResponseModel<RefundLog>> GetRefundLog(string RefundLogId, bool trackChanges)
        {
             var refundLog = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RefundedByUser)
                .Include(c => c.Order.Items)
                .ThenInclude(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == RefundLogId);

            if(refundLog is null)
            {
                return new ServiceResponseModel<RefundLog>()
                {
                    Message = "RefundLog not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<RefundLog>()
                {
                    Data = refundLog,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveRefundLog(RefundLog refundLog)
        {
            if(!await Delete(refundLog))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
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

        public async Task<ServiceResponseModel<RefundLog>> UpdateRefundLog(RefundLog newRefundLog, bool trackChanges)
        {
            await Update(newRefundLog);
            return await GetRefundLog(newRefundLog.Id, trackChanges);
        }
    }
}
