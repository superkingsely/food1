using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IScheduledReportCronManagerService
    {
        Task<ServiceResponseModel<ScheduledReportCronManager>> Create(ScheduledReportCronManager schedule, bool trackChanges);
        Task<ServiceResponseModel<bool>> AddCron(string managerId, string scheduledReportId, bool trackChanges);
        Task<ServiceResponseModel<ScheduledReportCronManager>> GetById(string scheduledReportCronManagerId, bool trackChanges);
        Task<ServiceResponseModel<List<ScheduledReport>>> GetByManagerId(string scheduledReportCronManagerId, bool trackChanges);
        Task<ServiceResponseModel<string>> Delete(string scheduledReportCronManagerId, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveCron(string scheduledReportId, bool trackChanges);
        Task<ServiceResponseModel<bool>> UpdateLastExecuted(string scheduledReportId, bool trackChanges);
        
    }
}
