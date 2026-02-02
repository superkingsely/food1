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
    public interface IReportService
    {
        Task<ServiceResponseModel<ReportResult<List<IndividualSalesReportDto>, ItemReportFilterDto>>> GenerateSalesByIndividualReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);

        Task<ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>> SalesMixReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>> POSSalesMixReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        //Task<ServiceResponseModel<ReportResult<ToReturnPOSItemSalesReportDto, ItemReportFilterDto>>> NewSalesMixReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemSalesReportDto, ItemReportFilterDto>>> NewSalesMixReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);

        Task<ServiceResponseModel<ReportResult<List<AllChecksReportDto>, AllChecksFilterDto>>> AllChecksReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, DateTime timeTo, DateTime timeFrom, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<List<VoidReasonReportDto>, ItemReportFilterDto>>> VoidReasonReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<List<DeleteReasonReportDto>, ItemReportFilterDto>>> DeletedItemsReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<List<ComplimentaryReportDto>, ItemReportFilterDto>>> ComplimentaryReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<List<StaffComplimentaryReportDto>, ItemReportFilterDto>>> StaffComplimentaryReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);

        Task<ServiceResponseModel<List<ItemDiscountReportDto>>> ItemDiscountsReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<List<DiscountReportDto>>> DiscountsReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<List<ChannelReportDto>>> ChannelReport(string restaurantId, string revenueCenterId, string channelId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnRevCenterReportDto, ItemChannelFilterDto>>> RevCenterRevReport(string restaurantId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnPayChannelReportDto, ItemReportFilterDto>>> PayChanSalesReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemxChannelReportDto, ItemReportFilterDto>>> ItemxChansalesReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemxRevReportDto, ItemReportFilterDto>>> StaffSalesReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> SalesByItemReport(string restaurantId, string revenueCenterId,DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>> RecipeSaleReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> DailySalesByItemReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> DailyItemsByPriceList(string restaurantId, string revenueCenterId, string priceListId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnRecipeReportDto, ItemReportFilterDto>>> NewItemSaleReport(string restaurantId, string revenueCenterId, string staffId, string serviceType, string channel, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> ItemReport(string restaurantId, string revenueCenterId, string itemId, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> DailyItemReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnItemReportDto, ItemReportFilterDto>>> FoodDrinkReport(string restaurantId, string revenueCenterId, string category, DateTime dateFrom, DateTime dateTo, DateTime timeFrom, DateTime timeTo, bool trackChanges);
        Task<ServiceResponseModel<OperationsReportDto>> OperationReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<List<ProcurementReportDto>>> ProcurementReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);
        Task<ServiceResponseModel<List<GetRefundDto>>> RefundReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);


        Task<ServiceResponseModel<List<POSReport>>> POSReport(DateFilter model, string staffId, string revenueCenterId);
        Task<ServiceResponseModel<List<ZenbedRevenueDto>>> ZenbedRevenue(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<ZenbedRevenueDto>>> VendorRevenue(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<ReportResult<ToReturnDashboardRevenueReportDto, ItemChannelFilterDto>>> DashboardRevenueReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo, bool trackChanges);

        Task<string> GenerateReportView(ReportType reportType, bool sendEmpty, ReportFileFormat reportFileFormat, string restaurantId, DateTime dateFrom, DateTime dateTo,  bool trackChanges,string revenueCenterId = null);
    }
}
