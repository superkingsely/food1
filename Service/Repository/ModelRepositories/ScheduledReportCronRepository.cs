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
    public class ScheduledReportCronRepository : RepositoryBase<ScheduledReportCron>, IScheduledReportCronRepository
    {
        public ScheduledReportCronRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<ScheduledReportCron>> AddManager(ScheduledReportCron scheduledReportCron, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(scheduledReportCron);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ScheduledReportCron>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == scheduledReportCron.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ScheduledReportCron>()
                {
                    Message = "Failed to create ScheduledReportCronManager",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<ScheduledReportCron>> GetScheduledReportCron(string scheduledReportCronId, bool trackChanges)
        {
             var ScheduledReport = await ListAll(trackChanges)
                .Include(c => c.ScheduledReport)
                .Include(c => c.ScheduledReportCronManager)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == scheduledReportCronId);

            if(ScheduledReport is null)
            {
                return new ServiceResponseModel<ScheduledReportCron>()
                {
                    Message = "Scheduled Report not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ScheduledReportCron>()
                {
                    Data = ScheduledReport,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public IQueryable<ScheduledReportCron> ListAllCron(bool trackChanges)
        {
            return ListAll(trackChanges);
        }

        public async Task<ServiceResponseModel<bool>> RemoveScheduledReport(ScheduledReportCron scheduledReport)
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
                    Message = "success",
                    Data = true
                };
            }
        }

        public async Task<ServiceResponseModel<ScheduledReportCron>> UpdateScheduledReport(ScheduledReportCron newScheduledReport, bool trackChanges)
        {
            await Update(newScheduledReport);
            return await GetScheduledReportCron(newScheduledReport.Id, trackChanges);
        }
    }
}
