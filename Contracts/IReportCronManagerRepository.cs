using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IScheduledReportCronManagerRepository
    {
        //Task<ServiceResponseModel<List<ScheduledReportCronManager>>> GetAllScheduledReportCronManagers(bool trackChanges);

        Task<ServiceResponseModel<ScheduledReportCronManager>> AddScheduledReportCronManager(ScheduledReportCronManager scheduledReportCronManager, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveScheduledReportCronManager(ScheduledReportCronManager ScheduledReportCronManager);

        Task<ServiceResponseModel<ScheduledReportCronManager>> GetById(string scheduledReportCronManagerId, bool trackChanges);

        IQueryable<ScheduledReportCronManager> ListAllScheduledReportCronManager ( bool trackChanges);
        Task<ServiceResponseModel<ScheduledReportCronManager>> UpdateScheduledReportCronManager(ScheduledReportCronManager newScheduledReportCronManager, bool trackChanges);
    }
}
