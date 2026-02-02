

using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddOrderLogDto
    {
        public string RestaurantId { get; set; }
        public string Activity { get; set; }
        public string RevenueCenterId { get; set; }
        public string OrderId { get; set; }
    }

    public class GetOrderLogDto
    {
        public string Activity { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter{ get; set; }
        public string OrderId { get; set; }
        public string StaffId { get; set; }
        public string Staff { get; set; }
        public DateTime OrderDate { get; set; }
    }

}