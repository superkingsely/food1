using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class OrderLog : DbEntity
    {

        [Required]
        public string Activity { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter{ get; set; }
        public string OrderId { get; set; }
        public Order Order { get; set; }
        public string StaffId { get; set; }
        public Staff Staff { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderLog()
        {

        }
    }
}