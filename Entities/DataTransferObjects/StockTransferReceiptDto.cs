

namespace Entities.DataTransferObjects
{
    public class AddStockTransferReceiptDto
    {
        public string RestaurantId { get; set; }
        public string StockTransferId { get; set; }
        //public string OriginLocationId { get; }
        public string StoreLocationId { get; set; }
        //public string OriginStoreLocationId { get; }
        public string ReceivedById { get; set; }
        public bool ItemsReceived { get; set; }
        public string ReceiptType { get; set; }
        public string SenderLocationId { get; set; }
        //public string RejectReason { get; set; }
        public List<AddItemStockTransferReceiptDto> Items { get; set; }
        public List<string> Emails { get; set; }
    }
    
    public class GetStockTransferReceiptDto
    {
        public string Id { get; set; }
        public string STRId { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string StoreLocationId { get; set; }
        public string StoreLocation { get; set; }
        public string OriginLocationId { get; set; }
        public string TransferStore { get; set; } 
        public string ReceivedById { get; set; }
        public string ReceivedBy { get; set; }
        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectedById { get; set; }
        public string RejectedBy { get; set; }
        public string PurchaseOrderId { get; set; }
        public DateTime DateOrdered { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime? DateCompleted { get; set; }
        public DateTime? DateRejected { get; set; }
        public DateTime DateCreated { get; set; }
        public string Reference { get; set; }
        public bool ItemsReceived { get; set; }
        //public int QuantityNeeded { get; set; }
        public string Status { get; set; }
        public string ReceiptType { get; set; }
        public string RejectReason { get; set; }
        public List<GetItemStockTransferReceiptDto> Items { get; set; }
    }
    public class UpdateStockTransferReceiptDto
    {
        public bool ItemsReceived { get; set; }
        public string Reference { get; set; }
        public string UserId { get; set; }
        public List<UpdateItemStockTransferReceiptDto> Items { get; set; }
    }

    public class AcceptStockTransferReceiptDto
    {
        public string ApprovedById { get; set; }
    }

    public class RejectStockTransferDto
    {
        public string UserId { get; set; }
        public string Reference { get; set; }
        public string RejectReason { get; set; }
    }
}
