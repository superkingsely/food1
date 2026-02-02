using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemStoreReorder : DbEntity
    {
        [Required]
        public string ItemStoreId { get; set; }
        public ItemStoreLocation ItemStore { get; set; }

        [Required]
        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }

        [Required]
        public string ItemId { get; set; }
        public Item Item { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public double ReorderQuantity { get; set; }

        public double ReorderLevel { get; set; }
    }
}
