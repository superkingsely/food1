using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ScheduledReportCronManagerService : IScheduledReportCronManagerService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public ScheduledReportCronManagerService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<ScheduledReportCronManager>> Create(ScheduledReportCronManager schedule, bool trackChanges)
        {
            if(schedule is null)
            {
                return new ServiceResponseModel<ScheduledReportCronManager> ()
                {
                    Message = "Scheduled report cron cannot be null",
                    Status = ResponseStatus.BadRequest

                };

            }

            await RemoveCron(schedule.ScheduledReportCrons[0].ScheduledReportId, trackChanges);

            var result = await _repositoryManager.ScheduledReportCronManager.AddScheduledReportCronManager(schedule, trackChanges );
            if(result.Status == ResponseStatus.Success)
            {
                return await GetById (schedule.Id, trackChanges);
            }

            return new ServiceResponseModel<ScheduledReportCronManager> ()
            {
                Message = "Unable To Add Report",
                Status = ResponseStatus.BadRequest
            };
            
        }

        public async Task<ServiceResponseModel<ScheduledReportCronManager>> GetById(string scheduledReportCronManagerId, bool trackChanges)
        {
            var result = await _repositoryManager.ScheduledReportCronManager.ListAllScheduledReportCronManager(trackChanges)
            .Include(c => c.ScheduledReportCrons)
            .FirstOrDefaultAsync(c => c.Id == scheduledReportCronManagerId);

            if (result is null)
            {
                return new ServiceResponseModel<ScheduledReportCronManager>()
                {
                    Message = "Scheduled report cron not found",
                    Status = ResponseStatus.NotFound
                };
            }

                return new ServiceResponseModel<ScheduledReportCronManager>()
                {
                    Data = result,
                    Status = ResponseStatus.Success
                };
            
        }
        public async Task<ServiceResponseModel<List<ScheduledReport>>> GetByManagerId(string scheduledReportCronManagerId, bool trackChanges)
        {
            var result = await _repositoryManager.ScheduledReportCron.ListAllCron(trackChanges)
            .Include(c => c.ScheduledReport)
            .Where(c => c.ScheduledReportCronManagerId == scheduledReportCronManagerId)
            .Select(c => c.ScheduledReport)
            .ToListAsync();

            if (result is null)
            {
                return new ServiceResponseModel<List<ScheduledReport>>()
                {
                    Message = " Scheduled Report Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            return new ServiceResponseModel<List<ScheduledReport>>()
            {
                Data = result,
                Status = ResponseStatus.Success
            };


        }

        public async Task<ServiceResponseModel<string>> Delete(string scheduledReportCronManagerId, bool trackChanges)
        {
            var existingCronManager = await _repositoryManager.ScheduledReportCronManager.ListAllScheduledReportCronManager(trackChanges)
            .Include(c => c.ScheduledReportCrons)
            .FirstOrDefaultAsync(c => c.Id == scheduledReportCronManagerId);

            var result = await _repositoryManager.ScheduledReportCronManager.RemoveScheduledReportCronManager(existingCronManager);
            if (result.Status == ResponseStatus.Success)
            {
                await Task.Run(() => RecurringJob.RemoveIfExists(existingCronManager.CronName));

                return new ServiceResponseModel<string>()
                {
                    Data = "Deleted Successfully",
                    Status = ResponseStatus.Success

                };
            }

            return new ServiceResponseModel<string>()
            {
                Message = "Failed To Delete",
                Status = ResponseStatus.Failed
            };

        }

        public async Task<ServiceResponseModel<bool>> AddCron(string managerId, string scheduledReportId, bool trackChanges)
        {
            if(managerId is null || scheduledReportId is null)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Failed",
                    Status = ResponseStatus.BadRequest
                };
            }

            await RemoveCron(scheduledReportId, trackChanges);

            var reportCron = new ScheduledReportCron()
            {
                ScheduledReportCronManagerId = managerId, 
                ScheduledReportId = scheduledReportId
            };

            var add = await _repositoryManager.ScheduledReportCron.AddManager(reportCron, trackChanges);
            if (add.Status == ResponseStatus.Success)
            {
                return new ServiceResponseModel<bool>()
                {
                    Data = true,
                    Status = ResponseStatus.Success
                };
            }

                return new ServiceResponseModel<bool>()
                {
                    Message = "Unable To Add",
                    Status = ResponseStatus.Failed
                };

        }

        public async Task<ServiceResponseModel<bool>> RemoveCron(string scheduledReportId, bool trackChanges)
        {
            var scheduledCron = await _repositoryManager.ScheduledReportCron.ListAllCron(trackChanges)
            .Include(c => c.ScheduledReportCronManager.ScheduledReportCrons)
            .FirstOrDefaultAsync(c => c.ScheduledReportId == scheduledReportId);


            if (scheduledCron is null)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var result = await _repositoryManager.ScheduledReportCron.RemoveScheduledReport(scheduledCron);
            if (result.Status == ResponseStatus.Success)
            {
                if(scheduledCron.ScheduledReportCronManager.ScheduledReportCrons.Count == 0)
                {
                    await Delete(scheduledCron.ScheduledReportCronManagerId, trackChanges);
                };

                return new ServiceResponseModel<bool>()
                {
                    Data = true,
                    Status = ResponseStatus.Success
                    
                };
            }


            return new ServiceResponseModel<bool>()
            {
                Message = "Failed",
                Status = ResponseStatus.Failed
            };
        }

        public async Task<ServiceResponseModel<bool>> UpdateLastExecuted(string scheduledReportId, bool trackChanges)
        {
            var cron =  await _repositoryManager.ScheduledReportCron.ListAllCron(trackChanges)
            .Include(c => c.ScheduledReportCronManager.ScheduledReportCrons)
            .FirstOrDefaultAsync(c => c.ScheduledReportId == scheduledReportId);

            if (cron is null)
            {
                return new ServiceResponseModel<bool>()
                {
                    //Data = false,
                    Message = " Not Found",
                    Status = ResponseStatus.NotFound
                    
                };
            }

            cron.LastExecution = System.DateTime.UtcNow;

            var result = await _repositoryManager.ScheduledReportCron.UpdateScheduledReport(cron, trackChanges);

            if (result.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Failed To Update",
                    Status = ResponseStatus.Failed
                    
                };

            }

            return new ServiceResponseModel<bool>()
            {
                Data = true,
                Status = ResponseStatus.Success
                    
            };
            
        }

 
    }
}
