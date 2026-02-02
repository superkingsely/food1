
namespace Entities.DataTransferObjects
{
    public class GetItemPurchaseRequestDto
    {
        public string Id { get; set; }
        public string ItemRequestId { get; set; }
        public string StoreLocationId { get; set; }
        public string StoreLocation { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string Description { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        public double Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }

    public class UpdateItemPurchaseRequestDto
    {
        //public string Id { get; set; }
        public string ItemRequestId { get; set; }
        public string UnitOfMeasurementId { get; set; }
        //public string UnitOfMeasurementRelationshipId { get; set; }
        public string StoreLocationId { get; set; }
        //public double QuantityUOM { get; set; }
        public double Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }
}
