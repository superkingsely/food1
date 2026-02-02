using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace FoodEase.Presentation.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private readonly IServiceManager _service;
        private HttpClient httpClient;

        public ReportController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("sales-by-individual")]
        public async Task<IActionResult> GetSalesByIndividual([FromQuery] SalesReportFilterDto model)
        {
            var report = await _service.ReportService.GenerateSalesByIndividualReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("pay-channel-report")]
        public async Task<IActionResult> GetSalesByPaymentChannel([FromQuery] ItemChannelFilterDto model)
        {
            var report = await _service.ReportService.PayChanSalesReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("item-channel-report")]
        public async Task<IActionResult> GetSalesByItemsXChannels([FromQuery] ItemChannelFilterDto model)
        {
            var report = await _service.ReportService.ItemxChansalesReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("staff-sales-report")]
        public async Task<IActionResult> GetStaffSales([FromQuery] ItemChannelFilterDto model)
        {
            var report = await _service.ReportService.StaffSalesReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("sales-by-items")]
        public async Task<IActionResult> GetSalesByItems([FromQuery] ItemReportFilterDto model)
        {
            var report = await _service.ReportService.SalesByItemReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, model.TimeFrom, model.TimeTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("recipe-sales")]
        public async Task<IActionResult> GetSalesByRecipes([FromQuery] ItemReportFilterDto model)
        {
            var report = await _service.ReportService.RecipeSaleReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("daily-sales-by-items")]
        public async Task<IActionResult> DailyGetSalesByItems([FromQuery] ItemReportFilterDto model)
        {
            var report = await _service.ReportService.DailySalesByItemReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, model.TimeFrom, model.TimeTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("daily-items-by-pricelist")]
        public async Task<IActionResult> DailyItemsByPriceList(string priceListId, [FromQuery] ItemChannelFilterDto model)
        {
            var report = await _service.ReportService.DailyItemsByPriceList(model.RestaurantId, model.RevenueCenterId, priceListId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("new-item-sale")]
        public async Task<IActionResult> NewItemSaleReport([FromQuery] ItemSaleReportFilterDto model)
        {
            var report = await _service.ReportService.NewItemSaleReport(model.RestaurantId, model.RevenueCenterId, model.StaffId, model.ServiceType, model.Channel, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("by-items")]
        public async Task<IActionResult> GetItems([FromQuery] ByItemReportFilterDto model)
        {
            var report = await _service.ReportService.ItemReport(model.RestaurantId, model.RevenueCenterId, model.ItemId, model.DateFrom, model.DateTo, model.TimeFrom, model.TimeTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [AllowAnonymous]
        [HttpGet("food-drink")]
        public async Task<IActionResult> FoodDrink([FromQuery] FoodDrinkFilterDto model)
        {
            var report = await _service.ReportService.FoodDrinkReport(model.RestaurantId, model.RevenueCenterId, model.Category, model.DateFrom, model.DateTo, model.TimeFrom, model.TimeTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("pos-sales-mix-summary")]
        public async Task<IActionResult> POSSalesMixReport([FromQuery] SalesReportFilterDto model)
        {


            var report = await _service.ReportService.POSSalesMixReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);
            if (report.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, report.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", report.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }


        }

        [HttpGet("sales-mix-summary")]
        public async Task<IActionResult> SalesMixReport([FromQuery] SalesReportFilterDto model)
        {
            var report = await _service.ReportService.NewSalesMixReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            if (report.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, report.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", report.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            //return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("all-checks")]
        public async Task<IActionResult> AllChecks([FromQuery] AllChecksFilterDto model)
        {
            var report = await _service.ReportService.AllChecksReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, model.TimeTo, model.TimeFrom, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("voided-reason")]
        //[Authorize(Roles = "Supervisor,Admin,Manager,SoftwareDev,Accountant")]
        public async Task<IActionResult> VoidReason([FromQuery] SalesReportFilterDto model)
        {
            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var staff = await _service.UserService.GetUserById(loggedInUser, false);

            // if (staff.RoleName == Roles.InventoryManager)
            // {
            //     ModelState.AddModelError("UnprocessableEntity", "You Do Not Have Access");
            //     return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }
            var report = await _service.ReportService.VoidReasonReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("deleted-items-report")]
        public async Task<IActionResult> ReletedItemsReport([FromQuery] SalesReportFilterDto model)
        {
            var report = await _service.ReportService.DeletedItemsReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, true);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("daily-items-report")]
        public async Task<IActionResult> DailyItemsReport([FromQuery] ItemReportFilterDto model)
        {
            var report = await _service.ReportService.DailyItemReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, model.TimeFrom, model.TimeTo, true);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("Customer-Complimentary")]
        public async Task<IActionResult> CustomerComplimentary([FromQuery] SalesReportFilterDto model)
        {
            var report = await _service.ReportService.ComplimentaryReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("Staff-Complimentary")]
        public async Task<IActionResult> StaffComplimentary([FromQuery] SalesReportFilterDto model)
        {
            var report = await _service.ReportService.StaffComplimentaryReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("discount-report")]
        public async Task<IActionResult> DiscountReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo)
        {
            var report = await _service.ReportService.DiscountsReport(restaurantId, revenueCenterId, dateFrom, dateTo, false);

            if (report.Status == ResponseStatus.NoContent)
            {
                ModelState.AddModelError("NoContent", report.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("item-discount-report")]
        public async Task<IActionResult> ItemDiscountReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo)
        {
            var report = await _service.ReportService.ItemDiscountsReport(restaurantId, revenueCenterId, dateFrom, dateTo, false);

            if (report.Status == ResponseStatus.NoContent)
            {
                ModelState.AddModelError("NoContent", report.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("channel-report")]
        public async Task<IActionResult> ChannelReport(string restaurantId, string revenueCenterId, string channelId, DateTime dateFrom, DateTime dateTo)
        {
            var report = await _service.ReportService.ChannelReport(restaurantId, revenueCenterId, channelId, dateFrom, dateTo, false);

            if (report.Status == ResponseStatus.NoContent)
            {
                ModelState.AddModelError("NoContent", report.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("rev-center-report")]
        public async Task<IActionResult> RevReport(string restaurantId, DateTime dateFrom, DateTime dateTo)
        {
            var report = await _service.ReportService.RevCenterRevReport(restaurantId, dateFrom, dateTo, false);

            if (report.Status == ResponseStatus.NoContent)
            {
                ModelState.AddModelError("NoContent", report.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }


        [HttpGet("operations-report")]
        public async Task<IActionResult> OperationsReport([FromQuery] SalesReportFilterDto model)
        {
            var report = await _service.ReportService.OperationReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("procurement-report")]
        public async Task<IActionResult> ProcurementReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo)
        {
            var report = await _service.ReportService.ProcurementReport(restaurantId, revenueCenterId, dateFrom, dateTo, false);

            if (report.Status == ResponseStatus.NoContent)
            {
                ModelState.AddModelError("NoContent", report.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("refund-report")]
        public async Task<IActionResult> RefundReport(string restaurantId, string revenueCenterId, DateTime dateFrom, DateTime dateTo)
        {
            var report = await _service.ReportService.RefundReport(restaurantId, revenueCenterId, dateFrom, dateTo, false);

            if (report.Status == ResponseStatus.NoContent)
            {
                ModelState.AddModelError("NoContent", report.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("POS-sales-report")]
        public async Task<IActionResult> POSReport([FromQuery] POSReportFilterDto model, [FromQuery] DateFilter date)
        {
            var report = await _service.ReportService.POSReport(date, model.StaffId, model.RevenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, report.Data));
        }

        [HttpGet("vendor-revenue")]
        public async Task<IActionResult> Revenue([FromQuery] DateFilter model, string restaurantId, string revenueCenterId)
        {
            var result = await _service.ReportService.VendorRevenue(model, restaurantId, revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("food-cost")]
        public async Task<IActionResult> FoodCost([FromQuery] ItemChannelFilterDto model)
        {
            var result = await _service.ReportServiceV2.FoodCostReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("total-food-cost")]
        public async Task<IActionResult> TotalFoodCost([FromQuery] FoodCostFilterDto model)
        {
            var result = await _service.ReportServiceV2.TotalFoodCostReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("waste-report")]
        public async Task<IActionResult> WasteReport([FromQuery] ItemChannelFilterDto model)
        {
            var result = await _service.ReportServiceV2.WasteReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("dashboard-revenue")]
        public async Task<IActionResult> DashboardRevenue([FromQuery] ItemChannelFilterDto model)
        {
            var result = await _service.ReportService.DashboardRevenueReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("dashboard-card-report")]
        public async Task<IActionResult> DashboardCard([FromQuery] ItemChannelFilterDto model)
        {
            var result = await _service.ReportServiceV2.DashboardCardReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("sales-metrics-report")]
        public async Task<IActionResult> SalesMetrics([FromQuery] ItemChannelFilterDto model)
        {
            var result = await _service.ReportServiceV2.SalesMetricsReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("synergy-items")]
        public async Task<IActionResult> SynergyItemClassRev([FromQuery] ItemChannelFilterDto model)
        {
            var result = await _service.ReportServiceV2.SynergyItemClassReport(model.RestaurantId, model.RevenueCenterId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }
        
        [HttpGet("synergy-hub")]
        public async Task<IActionResult> SynergyHub([FromQuery] SynergyHubFilterDto model)
        {
            var result = await _service.ReportServiceV2.SynergyHubReport(model.RestaurantId, model.DateFrom, model.DateTo, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }


    }

    
}