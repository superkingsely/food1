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
    public interface IScheduledReportRepository
    {
        IQueryable<ScheduledReport> ListAllScheduledReport ( bool trackChanges);
        Task<ServiceResponseModel<List<ScheduledReport>>> GetAllScheduledReports(bool trackChanges);
        Task<ServiceResponseModel<List<ScheduledReport>>> GetAllScheduledReportsByRestaurantId(DateFilter model, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<ScheduledReport>> AddScheduledReport(ScheduledReport scheduledReport, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveScheduledReport(ScheduledReport scheduledReport);

        Task<ServiceResponseModel<ScheduledReport>> GetScheduledReport(string scheduledReportId, bool trackChanges);

        Task<ServiceResponseModel<ScheduledReport>> UpdateScheduledReport(ScheduledReport newScheduledReport, bool trackChanges);
    }
}
