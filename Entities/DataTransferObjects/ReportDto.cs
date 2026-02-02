using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class ReportResult<E, T>
    {
        public E Result { get; set; }
        public T ParamFilter { get; set; }
    }

    public class ItemReportFilterDto
    {
        //public string ItemId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RestaurantId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }

    }

    public class ItemChannelFilterDto
    {
        //public string StaffId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RestaurantId { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime DateFrom { get; set; }

    }
    public class SynergyHubFilterDto
    {
        //public string StaffId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RestaurantId { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime DateFrom { get; set; }

    }
    public class FoodCostFilterDto
    {
        //public string StaffId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RestaurantId { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime DateFrom { get; set; }

    }

    public class ItemSaleReportFilterDto
    {
        public string StaffId { get; set; }
        public string ServiceType { get; set; }
        public string Channel { get; set; }
        public string RevenueCenterId { get; set; }
        public string RestaurantId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }

    }

    public class ByItemReportFilterDto
    {
        public string ItemId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RestaurantId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }

    }

    public class FoodDrinkFilterDto
    {
        //public string ItemId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RestaurantId { get; set; }
        public string Category { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }

    }

    public class SalesReportFilterDto
    {
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        
    }

    public class AllChecksFilterDto
    {
        //public string OrderId { get; set; }
        //public string TableId { get; set; }
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }
    }

    public class POSReportFilterDto
    {
        public string RevenueCenterId { get; set; }
        public string StaffId { get; set; }
        // public DateTime DateFrom { get; set; }
        // public DateTime DateTo { get; set; }
    }

}