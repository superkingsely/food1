using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class PurchaseCost : DbEntity
    {
        public string PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder {get; set;}
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }
    }
    
}
