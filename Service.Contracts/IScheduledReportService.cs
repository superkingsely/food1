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
    public interface IScheduledReportService
    {
        Task<ServiceResponseModel<List<GetScheduledReportDto>>> GetAllScheduledReports(DateFilter model, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetScheduledReportDto>> GetScheduledReport(string scheduledReportId, bool trackChanges);

        Task<ServiceResponseModel<GetScheduledReportDto>> AddScheduledReport(AddScheduledReportDto scheduledReportDto, bool trackChanges);

        Task<ServiceResponseModel<GetScheduledReportDto>> UpdateScheduledReport(string scheduledReportId, UpdateScheduledReportDto model);

        Task<ServiceResponseModel<GetScheduledReportDto>> ToggleScheduledReport(string scheduledReportId);
        Task<ServiceResponseModel<GetScheduledReportDto>> Update(string scheduledReportId);
        Task<ServiceResponseModel<bool>> Delete(string scheduledReportId);
        ValueTask ReportGeneratorByManager(string scheduledCronManagerId, bool trackChanges);
    }
}
