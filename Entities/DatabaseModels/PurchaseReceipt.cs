using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class PurchaseReceipt : DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string ReceivedById { get; set; }
        public BaseUser ReceivedBy { get; set; }

        public string PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; }

        public StoreLocation DeliveryLocation { get; set; }
        public string DeliveryLocationId { get; set; }

        public Vendor Vendor { get; set; }
        public string VendorId { get; set; }

        public DateTime InvoiceDate { get; set; }
        public string Reference { get; set; }

        public string Status { get; set; } = StockReceiptStatus.Pending.ToString();
        public string ApprovedById { get; set; }
        public BaseUser ApprovedBy { get; set; }
        public string RejectedById { get; set; }
        public BaseUser RejectedBy { get; set; }
        public bool ItemsReceived { get; set; }
        public bool TaxInclusive { get; set; }
        public DateTime? DateCompleted { get; set; }
        public DateTime? DateRejected { get; set; }
        public decimal Total { get; set; }
        public string VendorReceipt { get; set; }
        public string ReceiptType { get; set; } = ReceiptTypes.Internal.ToString();
        public string ImageUrl {get; set;}
        public string Pdf { get; set;}
        public string RejectReason { get; set; }
        public List<ItemPurchaseReceipt> Items { get; set; }
        public List<StockLog> StockLogs { get; set; }
    }

    public enum ReceiptTypes
    {
        Internal, External
    }
    public enum StockReceiptStatus
    {
        Pending, Completed, Rejected
    }
}
