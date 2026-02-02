

namespace Entities.DataTransferObjects
{
    public class GetItemPurchaseReceiptDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string PurchaseOrderId { get; set; }
        public string ItemPurchaseRequestId { get; set; }
        public double Quantity { get; set; }
        public string Description { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string UnitOfMeasurementId { get; set; }
        //public double QuantityUOM { get; set; }
        public double ReceivedQuantity { get; set; }
        public double PriceQty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int BatchNo { get; set; }
    }

    public class CreateItemPurchaseReceiptDto
    {
        public string ItemPurchaseRequestId { get; set; }
        public string ItemId { get; set; }
        public double ReceivedQuantity { get; set; }
        public double PriceQty { get; set; }
        public double Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public decimal Tax { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public string Description { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int BatchNo { get; set; }
    }

    public class UpdateItemPurchaseReceiptDto
    {
        //item purchase receipt Id
        public string ItemId { get; set; }
        public string ItemPurchaseRequestId { get; set; }
        public int ReceivedQuantity { get; set; }
        public double PriceQty { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; } 
        public string Description { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public string UnitOfMeasurementId { get; set; }

        public int BatchNo { get; set; }
    }
}
