

namespace Entities.DataTransferObjects
{
    public class GetItemStockTransferReceiptDto
    {
        public string Id { get; set; }
        public string Item { get; set; }
        public string ItemStockTransferId { get; set; }
        public string UOM { get; set; }
        public double ReceivedQuantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int BatchNo { get; set; }
    }

    public class AddItemStockTransferReceiptDto
    {
        public string ItemStockTransferId { get; set; }
        public string ItemId { get; set; }
        //public double QuantityUOM { get; set; }
        public double ReceivedQuantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int BatchNo { get; set; }
    }

    public class UpdateItemStockTransferReceiptDto
    {
        public string Id { get; set; }
        //public string ItemStockTransferId { get; set; }
        //public double QuantityUOM { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int BatchNo { get; set; }
        public double ReceivedQuantity { get; set; }
    }
}
