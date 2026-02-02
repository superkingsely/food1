using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class ItemPrice : DbEntity
    {
        public PriceBookItem PriceBookItem { get; set; }
        public string PriceBookItemId { get; set; }

        public decimal Price { get; set; }
       
        public RevenueCenter RevenueCenter { get; set; }
        public string RevenueCenterId { get; set; }

       
    }
    
}
