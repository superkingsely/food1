

using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class SendOrderNotifDto
    {
        public string Slug { get; set; }
        public string OrderStatus { get; set; }
        public string CustomerName { get; set; }
        public string OrderId { get; set; }
        public string TotalAmount { get; set; }
        public string RevenueCenter { get; set; }
        public string RevenueCenterId { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}