using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IScheduledReportCronRepository
    {
        Task<ServiceResponseModel<ScheduledReportCron>> AddManager(ScheduledReportCron scheduledReportCron, bool trackChanges);
        Task<ServiceResponseModel<ScheduledReportCron>> GetScheduledReportCron(string scheduledReportCronId, bool trackChanges);
        IQueryable<ScheduledReportCron> ListAllCron(bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveScheduledReport(ScheduledReportCron scheduledReport);
        Task<ServiceResponseModel<ScheduledReportCron>> UpdateScheduledReport(ScheduledReportCron newScheduledReport, bool trackChanges);
       
    }
}
