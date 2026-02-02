using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemPurchaseRequest : DbEntity
    {
        [Required]
        public string PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; }

        [Required]
        public string ItemRequestId { get; set; }
        public ItemRequest ItemRequest { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }

        // public string UnitOfMeasurementRelationshipId { get; set; }
        // public UnitOfMeasurementRelationship UnitOfMeasurementRelationship { get; set; }

        //public double QuantityUOM { get; set; }
        public double Quantity { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }
}
