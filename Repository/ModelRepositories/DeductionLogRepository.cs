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
    public class DeductionLogRepository : RepositoryBase<DeductionLog>, IDeductionLogRepository
    {
        public DeductionLogRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<DeductionLog>> AddDeductionLog(DeductionLog DeductionLog, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(DeductionLog);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<DeductionLog>()
                {
                    Data = await FindByCondition(c => c.Id == DeductionLog.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<DeductionLog>()
                {
                    Message = "Failed to create deduction log",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<DeductionLog>> AddDeductionLogs(List<DeductionLog> deductionLog, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(deductionLog);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<DeductionLog>()
                {
                    //Data = await FindByCondition(c => c.Id == DeductionLog.Id, trackChanges),
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
            else
            {
                return new ServiceResponseModel<DeductionLog>()
                {
                    Message = "Failed to create deduction log",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<DeductionLog> ListAllDeductionLog (bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<List<DeductionLog>>> GetAllDeductionLogs(bool trackChanges)
        {
            var DeductionLogs = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(DeductionLogs.Count <= 0)
            {
                return new ServiceResponseModel<List<DeductionLog>>()
                {
                    Message = "No content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<DeductionLog>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<DeductionLog>>()
                {
                    Message = "success",
                    Data = DeductionLogs,
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<List<DeductionLog>>> GetAllDeductionLogsByRestaurant(DateFilter model, string restaurantId, string storeLocationId, string activity, string item, bool trackChanges)
        {
            var deductionLog = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => c.IsActive)
                //.Where(c => c.Item.ItemGroup == itemGroup)
                .Where(c => (string.IsNullOrEmpty(storeLocationId) || c.StoreLocationId == storeLocationId))
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated  && model.DateTo.Value >= c.DateCreated)
                .Where(c => (string.IsNullOrEmpty(activity) || c.Activity == activity))
                .Where(c => (string.IsNullOrEmpty(item) || c.ItemId == item))
                .Include(c => c.Item)
                .Include(c => c.UnitOfMeasurement)
                .Include(c => c.StoreLocation)
                .Include(c => c.OriginLocation)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (deductionLog.Count <= 0)
            {
                return new ServiceResponseModel<List<DeductionLog>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<DeductionLog>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<DeductionLog>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = deductionLog
                };
            }
        }

        public async Task<ServiceResponseModel<DeductionLog>> GetDeductionLog(string DeductionLogId, bool trackChanges)
        {
             var DeductionLog = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == DeductionLogId);

            if(DeductionLog is null)
            {
                return new ServiceResponseModel<DeductionLog>()
                {
                    Message = "deduction log not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<DeductionLog>()
                {
                    Data = DeductionLog,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveDeductionLog(DeductionLog DeductionLog)
        {
            if(!await Delete(DeductionLog))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Message = "failed to delete deduction log",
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

        public async Task<ServiceResponseModel<DeductionLog>> UpdateDeductionLog(DeductionLog DeductionLog, bool trackChanges)
        {
            await Update(DeductionLog);
            return await GetDeductionLog(DeductionLog.Id, trackChanges);
        }
    }
}
