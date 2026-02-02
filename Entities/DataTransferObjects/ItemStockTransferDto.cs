using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class CreateItemStockTransferDto
    {
        [Required]
        public string ItemId { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        //public string UnitOfMeasurementRelationshipId { get; set; }
        public double QuantityNeeded { get; set; }
        public double QuantityAvailable { get; set; }
    }

    public class GetItemStockTransferDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        //public double QuantityUOM { get; set; }
        public double QuantityNeeded { get; set; }
        public double QuantityAvailable { get; set; } 
        public double SenderQuantity { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class UpdateItemStockTransferDto
    {
        [Required]
        public string ItemId { get; set; }

        [Required]
        public string UnitOfMeasurementId { get; set; }
        //public string UnitOfMeasurementRelationshipId { get; set; }
        public double QuantityNeeded { get; set; }
        public double QuantityAvailable { get; set; }
        public double SenderQuantity { get; set; }
    }
}