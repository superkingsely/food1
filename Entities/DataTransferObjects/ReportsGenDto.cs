using Entities.DatabaseModels;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Entities.DataTransferObjects
{
    public class IndividualSalesReportDto
    {
        public decimal TotalAmount { get; set; }
        public string restaurantId { get; set; }
        public string revenueCenterId { get; set; }
        public string revenueCenter { get; set; }
        public int GuestCount { get; set; }
        public string CreatedById { get; set; }
        public string EmployeeName { get; set; }
        public string TableId { get; set; }
        public string Table { get; set; }
        public string SalesChannel { get; set; }
        public DateTime DateCreated { get; set; }
        public decimal NetSales { get; set; }
        public decimal PercentageSales { get; set; }
        public decimal AverageChecks { get; set; }
        public decimal Checks { get; set; }
        public decimal Voids { get; set; }
        public decimal Discounts { get; set; }

    }

    public class AllChecksReportDto
    {
        public bool HasBeenRefunded { get; set; }
        public bool HasRefunds { get; set; }
        public string OrderType { get; set; }
        public string CheckNumber { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime TimeCreated { get; set; }
        public string Employee { get; set; }
        public string StaffName { get; set; }
        public string CreatedById { get; set; }
        public decimal ItemCount { get; set; }
        public bool Voids { get; set; }
        public decimal Discounts { get; set; }
        public decimal ServiceCharge { get; set; }
        public decimal CheckTotal { get; set; }
        public decimal OrdersTotal { get; set; }
        public List<GetReportItemOrderDto> FoodItems { get; set; }

    }

    public class SalesByItemReportDto
    {
        public string Item { get; set; }
        public string ItemClass { get; set; }
        public double CostOfGoods { get; set; }
        public double GrossProfit { get; set; }
        public decimal SellingPrice { get; set; }
        public double CostPrice { get; set; }
        public double QuantitySold { get; set; }
        //public decimal ItemAmount { get; set; }
        public double Margin { get; set; }
        public double NetSales { get; set; }
        public double GrossSales { get; set; }
        public double Taxes { get; set; }
        //public DateTime DateCreated { get; set; }
        //public string SoldBy { get; set;}

    }

    public class SalesByChanReportDto
    {
        public string Channel { get; set; }
        public decimal Amount { get; set; }
        public decimal VAT { get; set; }
        public double StaffDiscount { get; set; }


    }

    public class SalesByStaffReportDto
    {

        public decimal Amount { get; set; }
        public string Staff { get; set; }

    }

    public class SalesByPayReportDto
    {
        public string Channel { get; set; }
        public decimal Amount { get; set; }

    }

    public class RecipeSalesReportDto
    {
        public string Item { get; set; }
        // public string ItemClass { get; set; }
        // public string UOM { get; set; }
        // public decimal SellingPrice { get; set; }
        public double QuantitySold { get; set; }

    }


    public class ItemSalesReportDto
    {
        public string Item { get; set; }
        public List<SalesByItemReportDto> Items { get; set; }
        public SalesByItemReportDto Total { get; set; }
    }

    public class ToReturnItemReportDto
    {
        public List<SalesItemReportDto> Item { get; set; }
        public SalesByItemReportDto Total { get; set; }
    }

    public class ToReturnItemxRevReportDto
    {

        public List<ChanXRevReportDto> ChannelReport { get; set; }
        public SalesByStaffReportDto ChannelTotal { get; set; }

    }

    public class ToReturnItemxChannelReportDto
    {
        public List<SalesXRevReportDto> Report { get; set; }
        public SalesByChanReportDto Total { get; set; }

    }
    public class ToReturnPayChannelReportDto
    {
        public List<PayXRevReportDto> Report { get; set; }
        public SalesByPayReportDto Total { get; set; }

    }

    public class ToReturnRecipeReportDto
    {
        public List<RecipeSaleReportDto> ItemClass { get; set; }
        public RecipeSalesReportDto Total { get; set; }
    }

    public class ToReturnDashboardRevenueReportDto
    {
        public List<DashboardRevenueReportDto> Report { get; set; }
        public DashboardRevenueDto Total { get; set; }

    }

    public class ToReturnRevCenterReportDto
    {
        public List<RevCenterRevReportDto> Report { get; set; }
        public RevCenterRevDto Total { get; set; }

    }

    public class VoidReasonReportDto
    {
        public string CreatedById { get; set; }
        public string Check { get; set; }
        public string Open { get; set; }
        public string Table { get; set; }
        public List<GetReportItemOrderDto> Items { get; set; }
        //public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
        //public string Code { get; set; }
        public string Reason { get; set; }
        public string Authorizer { get; set; }
        public string AuthorizerName { get; set; }
        public DateTime VoidDate { get; set; }

    }
    public class DeleteReasonReportDto
    {
        public string CreatedById { get; set; }
        public string Check { get; set; }
        public string Open { get; set; }
        public string Table { get; set; }
        public GetReportItemOrderDto ItemDetails { get; set; }
        public double Quantity { get; set; }
        public decimal Amount { get; set; }
        public string Code { get; set; }
        public string Reason { get; set; }
        public string Authorizer { get; set; }
        public string AuthorizerName { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DeleteDate { get; set; }

    }

    public class ComplimentaryReportDto
    {
        public DateTime Date { get; set; }
        public List<GetReportItemOrderDto> FoodItems { get; set; }
        public string StaffName { get; set; }
        public int Table { get; set; }
        public string OrderNo { get; set; }
        public decimal Amount { get; set; }
        public double Quantity { get; set; }
        public int NumberOfGuests { get; set; }

    }

    public class StaffComplimentaryReportDto
    {
        public DateTime Date { get; set; }
        public List<GetReportItemOrderDto> FoodItems { get; set; }
        //public string FoodItem { get; set; }
        public string StaffName { get; set; }
        public string Authorizer { get; set; }
        public decimal Amount { get; set; }
        public double Quantity { get; set; }

    }

    public class ItemClassSalesReportDto
    {
        public string ItemClass { get; set; }
        public List<SalesMixReportDto> Items { get; set; }
        public SalesMixReportDto Total { get; set; }
    }

    public class POSItemClassSalesReportDto
    {
        public string ItemClass { get; set; }
        public List<POSSalesMixReportDto> Items { get; set; }
        public POSSalesMixReportDto Total { get; set; }
    }
    public class ToReturnItemSalesReportDto
    {
        public List<ItemClassSalesReportDto> ItemClass { get; set; }
        public SalesMixReportDto Total { get; set; }
    }

    public class ToReturnPOSItemSalesReportDto
    {
        public List<POSItemClassSalesReportDto> ItemClass { get; set; }
        public POSSalesMixReportDto Total { get; set; }
    }

    public class ItemXRevReportDto
    {
        public string Item { get; set; }
        public List<SalesByItemReportDto> Items { get; set; }
        public SalesByItemReportDto ItemsTotal { get; set; }

        public string Channel { get; set; }
        public DateTime DateCreated { get; set; }
        public List<SalesByChanReportDto> Sales { get; set; }
        public SalesByChanReportDto SalesTotal { get; set; }

        //public string Staff { get; set; }
        //public List<SalesByStaffReportDto> CashierInfo { get; set; }
        //public SalesByStaffReportDto CashierTotal { get; set; }

    }

    public class SalesXRevReportDto
    {
        public string Channel { get; set; }
        public List<SalesByChanReportDto> Sales { get; set; }
        public SalesByChanReportDto SalesTotal { get; set; }
    }

    public class DashboardRevenueReportDto
    {
        public string RevCenter { get; set; }
        public List<DashboardRevenueDto> Sales { get; set; }
        public DashboardRevenueDto SalesTotal { get; set; }
    }

    public class ChanXRevReportDto
    {
        //public string Channel { get; set; }
        public string Staff { get; set; }
        public List<SalesByStaffReportDto> CashierInfo { get; set; }
        public SalesByStaffReportDto CashierTotal { get; set; }

    }

    public class PayXRevReportDto
    {
        public string PayChanName { get; set; }
        public List<SalesByPayReportDto> PayChanSales { get; set; }
        public SalesByPayReportDto PayChanSalesTotal { get; set; }

    }

    public class SalesItemReportDto
    {
        public string Item { get; set; }
        public DateTime DateCreated { get; set; }
        public string Location { get; set; }
        public string PriceList { get; set; }
        public List<SalesByItemReportDto> Items { get; set; }
        public SalesByItemReportDto ReportTotal { get; set; }
    }

    public class RecipeSaleReportDto
    {
        //public string Item { get; set; }
        public string ItemClass { get; set; }
        public string UOM { get; set; }
        //public DateTime DateCreated { get; set;}
        public string Location { get; set; }
        public List<RecipeSalesReportDto> Items { get; set; }
        public RecipeSalesReportDto ReportTotal { get; set; }
    }

    public class RevCenterRevReportDto
    {
        public string RevCenter { get; set; }
        public List<RevCenterRevDto> RevSales { get; set; }
        public RevCenterRevDto RevSalesTotal { get; set; }

    }

    public class SalesMixReportDto
    {
        public string Items { get; set; }
        public decimal GrossSales { get; set; }
        public decimal SalesLessItems { get; set; }
        public decimal ItemDiscounts { get; set; }
        public decimal PercentageSales { get; set; }
        public double QuantitySold { get; set; }
        public double ItemQuantity { get; set; }
        public decimal ItemAmount { get; set; }
        public double PercentageQuantitySold { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal CostOfGoods { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal Margin { get; set; }

    }

    public class POSSalesMixReportDto
    {
        public string Items { get; set; }
        public decimal GrossSales { get; set; }
        //public decimal SalesLessItems { get; set; }
        //public decimal ItemDiscounts { get; set; }
        public decimal PercentageSales { get; set; }
        public double QuantitySold { get; set; }
        public double ItemQuantity { get; set; }
        // public decimal ItemAmount { get; set; }
        // public decimal TotalItemAmount { get; set; }

        //public double PercentageQuantitySold { get; set; }
        //public decimal AveragePrice { get; set; }
        //public decimal CostOfGoods { get; set;}
        //public decimal GrossProfit { get; set;}
        //public decimal Margin { get; set;}

    }

    public class DiscountReportDto
    {
        public string Code { get; set; }
        public string StaffName { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountAmount { get; set; }
        public string CheckNumber { get; set; }
        public int ChecksDiscounted { get; set; }
        public decimal GrossSales { get; set; }
        public string Authorizer { get; set; }
        public string RevCenter { get; set; }
        public DateTime DateUsed { get; set; }
        public decimal UseCount { get; set; }

        public List<GetReportItemOrderDto> Items { get; set; }
    }

    public class ItemDiscountReportDto
    {
        public string ItemId { get; set; }
        public string Name { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public double Quantity { get; set; }
        public string Code { get; set; }
        //public string StaffName { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountAmount { get; set; }
        public string CheckNumber { get; set; }
        public int ChecksDiscounted { get; set; }
        public decimal GrossSales { get; set; }
        //public string Authorizer { get; set; }
        public string RevCenter { get; set; }
        public DateTime DateUsed { get; set; }
        public decimal UseCount { get; set; }

        //public List<GetDiscountReportItemOrderDto> Items { get; set; }
    }

    public class ChannelReportDto
    {
        public string Name { get; set; }
        public string RevCenterId { get; set; }
        public string RevCenter { get; set; }
        public List<GetReportItemOrderDto> ItemsSold { get; set; }
        public decimal Amount { get; set; }
        public decimal ChannelAmount { get; set; }

    }

    public class OperationsReportDto
    {
        public decimal NetSales { get; set; }
        public decimal GrossSales { get; set; }
        public int AverageGuests { get; set; }
        public decimal ChecksAverageSpend { get; set; }
        public decimal TableTurnsPerSpend { get; set; }
        public decimal TableTurnsPerMinutes { get; set; }
        public int Voids { get; set; }
        public int Returns { get; set; }
        public int Discounts { get; set; }

    }
    public class MainOperationsDto
    {
        public List<OperationsReportDto> Reports { get; set; }

    }

    public class POSReport
    {
        public decimal CardSales { get; set; }
        public decimal CashSales { get; set; }
        public decimal TransferSales { get; set; }
        public int TableNumber { get; set; }
        public decimal CardPayment { get; set; }
        public decimal CashPayment { get; set; }
        public decimal TransferPayment { get; set; }
    }

    public class ItemGroupingDto
    {
        public decimal Net { get; set; }
        public string ItemClass { get; set; }
        public double Quantity { get; set; }
        public double Price { get; set; }
        public double SellingPrice { get; set; }
        public decimal Amount { get; set; }
    }

    public class revGroupingDto
    {
        public decimal SellingPrice { get; set; }
    }

    public class ProcurementReportDto
    {
        public decimal CostPrice { get; set; }
        public string Item { get; set; }
        public string ItemId { get; set; }
        public DateTime DateCreated { get; set; }


    }

    public class VendorPaymentReportDto
    {
        public decimal CostPrice { get; set; }
        public decimal Amount { get; set; }
        public string Item { get; set; }
        public string ItemId { get; set; }
        public string UOM { get; set; }
        public string Vendor { get; set; }
        public DateTime DateCreated { get; set; }


    }

    public class ZenbedRevenueDto
    {
        public decimal Revenue { get; set; }
        public decimal TiplessRevenue { get; set; }
        public decimal Tip { get; set; }
        public decimal AverageSpent { get; set; }
        public decimal NoOfChecks { get; set; }
        public string RevenueCenter { get; set; }
        public string Slug { get; set; }
        public string Staff { get; set; }
        public List<GetReportItemOrderDto> FoodItems { get; set; }
        public List<GetReportChannelsDto> PaymentChannels { get; set; }
        public List<GetReportCustomChannelsDto> CustomChannels { get; set; }
        public string OrderId { get; set; }
        public DateTime DateCreated { get; set; }


    }

    public class DashboardRevenueDto
    {
        public decimal Revenue { get; set; }
        public string RevenueCenter { get; set; }

    }

    public class DailyItemReportDto
    {
        public GetReportItemOrderDto ItemDetails { get; set; }
        public double Quantity { get; set; }
        public decimal Amount { get; set; }
        public decimal GrossSales { get; set; }
        public DateTime DateCreated { get; set; }

    }

    public class DashBoardCardDto
    {
        public decimal CostOfGoodsSold { get; set; }
        public decimal CostOfGoodsPercent { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal SalesTotal { get; set; }
        public decimal NetSales { get; set; }
        public int NoOfOrders { get; set; }


    }

    public class SalesMetricsReportDto
    {
        public decimal NetSales { get; set; }
        public decimal Tips { get; set; }
        public decimal ServiceCharges { get; set; }
        public decimal TaxCollected { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalDiscounts { get; set; }
        public int Deleted { get; set; }
        public int Voids { get; set; }
        public int OutStandingChecks { get; set; }
        public int ChecksPaid { get; set; }
        public int ChecksBegun { get; set; }
        public int EatIn { get; set; }
        public int TakeOut { get; set; }
        public int Delivery { get; set; }

    }

    public class RevCenterRevDto
    {
        public string RevCenterId { get; set; }
        public string RevCenter { get; set; }
        public decimal Amount { get; set; }

    }

    public class SynergyItemClassRevDto
    {
        public string ItemClass { get; set; }
        public decimal Amount { get; set; }
        //public decimal ItemCount { get; set; }

        //public List<GetReportItemOrderDto> Items { get; set; }
    }

    public class SynergyHubRevDto
    {
        public string RevCenter { get; set; }
        public decimal Amount { get; set; }
        public List<SynergyItemClass> ItemClasses { get; set; }
       
    }

    public class SynergyItemClass
    {
       
        public string ItemClass { get; set; }
        public decimal Amount { get; set; }
        
    }

}


