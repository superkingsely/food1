using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects
{
    public class AddCustomChannelDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string RestaurantId { get; set; }
        public List<AddChannelRevenueCenterDto> RevenueCenters { get; set; }
        //public decimal Percentage { get; set; }
    }
    
    public class GetCustomChannelDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public List<GetChannelRevenueCenterDto> RevenueCenters { get; set; } 
        //xpublic string RevenueCenter { get; set; }
    }

    public class GetReportCustomChannelsDto
    {
        public string Name { get; set; }
        public string OrderId { get; set; }
        public decimal Amount { get; set; }
    }
    public class GetChannelRevenueCenterDto
    {
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public decimal Percentage { get; set; }

    }

    public class AddCustomOrderChannelDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string CustomChannelId { get; set; }
        //public string OrderId { get; set; }
        public decimal Percentage { get; set; }
        public decimal Amount { get; set; }
    }

     public class AddChannelRevenueCenterDto
    {
        public string RevenueCenterId { get; set; }
        public decimal Percentage { get; set; }

    }

    public class GetCustomOrderChannelDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string OrderId { get; set; }
        public decimal Percentage { get; set; }
        public decimal Amount { get; set; }
    }

    public class UpdateCustomChannelDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        //public decimal Percentage { get; set; }
        public List<AddChannelRevenueCenterDto> RevenueCenters { get; set; }
    }
}
