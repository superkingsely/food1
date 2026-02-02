using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemClass : DbEntity
    {
        public string Name { get; set; }
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string ItemCategory { get; set; }
        public string StockTeam { get; set;}

        public bool POSEnabled { get; set; } = true;

        public List<ItemClassSource> Sources { get; set; }
        // public RevenueCenter RevenueCenter {get; set;}

        public List<ClassRevenueCenter> RevenueCenters { get; set; }

    }
}
