using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class LoyaltyConfig : DbEntity
    {
        public string Name { get; set; }
        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set;}

        //the rate of each point (1 point = X Naira )
        //public decimal LoyaltyValue { get; set; }
        
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public List<LoyaltyRev> LoyaltyRev { get; set; }
    }    

    public class LoyaltyRev : DbEntity
    {
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        //the rate of each point (1 point = X Naira )
        public decimal LoyaltyValue { get; set; }

        //No of points to allocate per transaction
        public decimal PointsToAllocate { get; set; }

        //min spend to incur loyalty points
        public decimal MinSpend { get; set; }

        public string LoyaltyConfigId { get; set; }
        public LoyaltyConfig LoyaltyConfig { get; set; }

    }
}
