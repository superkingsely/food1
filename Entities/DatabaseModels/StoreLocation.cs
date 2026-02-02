using Entities.NonDbModels;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class StoreLocation : DbEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        // public string PhoneNumber { get; set; }
        // public string Email { get; set; }
        public string Location { get; set; }
        public string Address { get; set; }
        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }
        public string RevenueCenterId { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsWarehouse { get; set; }

    }

    public class ItemLocation : DbEntity
    {
        public string StoreLocationId { get; set;}
        public StoreLocation StoreLocation { get; set; }

        public string ItemId { get; set;}
        public Item Item { get; set;}

        public bool IsPrimary { get; set; } = false;



    }

}
