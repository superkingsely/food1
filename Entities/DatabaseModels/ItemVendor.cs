using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemVendor : DbEntity
    {
        public string Name { get; set; }
        public Vendor Vendor { get; set; }
        public string VendorId { get; set; }
        
        public Item Item { get; set; }
        public string ItemId { get; set; }
       
    }
}


