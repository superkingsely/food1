using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemStockTransfer : DbEntity
    {
        [Required]
        public string ItemId { get; set; }
        public Item Item { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public string UnitOfMeasurementRelationshipId { get; set; }
        public UnitOfMeasurementRelationship UnitOfMeasurementRelationship { get; set; }
        public double QuantityNeeded { get; set; }
        public double QuantityAvailable { get; set; }
        public double SenderQuantity { get; set; }
    }
}
