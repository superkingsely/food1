using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DatabaseModels
{
    public class CustomChannel : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        // public string RevenueCenterId { get; set; }
        // public RevenueCenter RevenueCenter { get; set; }
        public List<ChannelRevenueCenter> RevenueCenters { get; set; }
        //public decimal Percentage { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }

    public class CustomOrderChannel : DbEntity
    {
        [Required]
        public string OrderId { get; set; }
        public Order Order { get; set; }
        public string CustomChannelId { get; set; }
        public CustomChannel CustomChannel { get; set; }
        public decimal Percentage { get; set; }
        public decimal Amount { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }

    public class ChannelRevenueCenter : DbEntity
    {
        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }
        public string CustomChannelId { get; set; }
        public CustomChannel CustomChannel { get; set; }
        public decimal Percentage { get; set; }
    }
}