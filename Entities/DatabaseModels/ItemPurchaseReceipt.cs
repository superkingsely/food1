namespace Entities.DatabaseModels
{
    public class ItemPurchaseReceipt : DbEntity
    {
        public string ItemPurchaseRequestId { get; set; }
        public ItemPurchaseRequest ItemPurchaseRequest { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        // public StoreLocation DeliveryLocation { get; set; }
        // public string DeliveryLocationId { get; set; }
        public Item Item { get; set; }
        public string ItemId { get; set; }
        public string Description { get; set; }
        public double ReceivedQuantity { get; set; }
        public double PriceQty { get; set; }
        public decimal UnitPrice { get; set; }
        public double Quantity { get; set; }
        public decimal Tax { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int BatchNo { get; set; }
    }
}
