namespace Entities.DatabaseModels
{
    public class ItemStockTransferReceipt : DbEntity
    {
        public string ItemStockTransferId { get; set; }
        public ItemStockTransfer ItemStockTransfer { get; set; }
        public string ItemId { get; set; }
        public Item Item { get; set; }

        public string UnitOfMeasurementRelationshipId { get; set; }
        public UnitOfMeasurementRelationship UnitOfMeasurementRelationship { get; set; }

        //public double QuantityUOM { get; set; }
        public double ReceivedQuantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int BatchNo { get; set; }
    }
}
