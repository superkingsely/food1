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
    public interface IReportServiceV2
    {
        Task<ServiceResponseModel<List<SynergyHubRevDto>>> SynergyHubReport(string restaurantId, DateTime dateFrom, DateTime dateTo, bool trackChanges);

        Task<ServiceResponseModel<ReportResult<List<WasteReportDto>, ItemReportFilterDto>>> WasteReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnFoodCostDto, ItemReportFilterDto>>> FoodCostReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnResFoodCostDto, ItemReportFilterDto>>> TotalFoodCostReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<DashBoardCardDto>> DashboardCardReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<SalesMetricsReportDto>> SalesMetricsReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<List<SynergyItemClassRevDto>>> SynergyItemClassReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
       
    }
}
