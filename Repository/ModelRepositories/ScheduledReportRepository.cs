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
    public class ScheduledReportRepository : RepositoryBase<ScheduledReport>, IScheduledReportRepository
    {
        public ScheduledReportRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<ScheduledReport>> AddScheduledReport(ScheduledReport scheduledReport, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(scheduledReport);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ScheduledReport>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == scheduledReport.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ScheduledReport>()
                {
                    Message = "Failed to create ScheduledReport",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<ScheduledReport> ListAllScheduledReport(bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

        public async Task<ServiceResponseModel<List<ScheduledReport>>> GetAllScheduledReports(bool trackChanges)
        {
            var  scheduledReports=  await ListAll(trackChanges)
            .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(scheduledReports.Count <= 0)
            {
                return new ServiceResponseModel<List<ScheduledReport>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ScheduledReport>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ScheduledReport>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = scheduledReports
                };
            }
        }

        public async Task<ServiceResponseModel<List<ScheduledReport>>> GetAllScheduledReportsByRestaurantId(DateFilter model, string restaurantId, bool trackChanges)
        {
            var scheduledReports = await ListAll(trackChanges)
               .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                //.Include(c => c.ClosedBy)
                //.Include(c => c.User)
                .Where(c => c.RestaurantId == restaurantId )
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (scheduledReports.Count <= 0)
            {
                return new ServiceResponseModel<List<ScheduledReport>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ScheduledReport>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ScheduledReport>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = scheduledReports
                };
            }
        }

        public async Task<ServiceResponseModel<ScheduledReport>> GetScheduledReport(string scheduledReportId, bool trackChanges)
        {
             var ScheduledReport = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                //.Include(c => c.ClosedBy)
                //.Include(c => c.User)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == scheduledReportId);

            if(ScheduledReport is null)
            {
                return new ServiceResponseModel<ScheduledReport>()
                {
                    Message = "ScheduledReport not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ScheduledReport>()
                {
                    Data = ScheduledReport,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveScheduledReport(ScheduledReport scheduledReport)
        {
            if(!await Delete(scheduledReport))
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
                    Message = "Success",
                    Data = true
                };
            }
        }

        public async Task<ServiceResponseModel<ScheduledReport>> UpdateScheduledReport(ScheduledReport newScheduledReport, bool trackChanges)
        {
            await Update(newScheduledReport);
            return await GetScheduledReport(newScheduledReport.Id, trackChanges);
        }
    }
}
