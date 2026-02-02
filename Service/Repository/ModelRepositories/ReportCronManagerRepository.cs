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
    public class ScheduledReportCronManagerRepository : RepositoryBase<ScheduledReportCronManager>, IScheduledReportCronManagerRepository
    {
        public ScheduledReportCronManagerRepository(RepositoryContext repositoryContext): base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<ScheduledReportCronManager>> AddScheduledReportCronManager(ScheduledReportCronManager scheduledReportCronManager, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(scheduledReportCronManager);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ScheduledReportCronManager>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == scheduledReportCronManager.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ScheduledReportCronManager>()
                {
                    Message = "Failed to create ScheduledReportCronManager",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public IQueryable<ScheduledReportCronManager> ListAllScheduledReportCronManager ( bool trackChanges)
        {
            return ListAll(trackChanges);
               

        }

       
        public async Task<ServiceResponseModel<ScheduledReportCronManager>> GetById(string ScheduledReportCronManagerId, bool trackChanges)
        {
             var ScheduledReportCronManager = await ListAll(trackChanges)
               .Include(c => c.ScheduledReportCrons)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == ScheduledReportCronManagerId);

            if(ScheduledReportCronManager is null)
            {
                return new ServiceResponseModel<ScheduledReportCronManager>()
                {
                    Message = "ScheduledReportCronManager not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ScheduledReportCronManager>()
                {
                    Data = ScheduledReportCronManager,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveScheduledReportCronManager(ScheduledReportCronManager scheduledReportCronManager)
        {
            if(!await Delete(scheduledReportCronManager))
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

        public async Task<ServiceResponseModel<ScheduledReportCronManager>> UpdateScheduledReportCronManager(ScheduledReportCronManager newScheduledReportCronManager, bool trackChanges)
        {
            await Update(newScheduledReportCronManager);
            return await GetById(newScheduledReportCronManager.Id, trackChanges);
        }
    }
}
