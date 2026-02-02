using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class PurchaseOrder : DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string StockRequestId { get; set; }
        public StockRequest StockRequest { get; set; }

        public string PurchaseAgreement { get; set; }
        public DateTime? ConfirmationDate { get; set; } = null;
        public DateTime? DateCompleted { get; set; } = null;
        public DateTime? EffectiveDate { get; set; } = null;
        public string Currency { get; set; }
        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
        public decimal Total { get; set; }
        public Staff ApprovedBy { get; set;}
        public string ApprovedById { get; set;}

        public Staff RejectedBy { get; set;}
        public string RejectedById { get; set;}
        // public string Description { get; set; }
        // public decimal UnitPrice { get; set; }
        // public decimal Tax { get; set; }
        public List<ItemPurchaseRequest> Items { get; set; }
        public List<PurchaseReceipt> PurchaseReceipts { get; set; }
        public List<StockLog> StockLogs { get; set; }
        public List<PurchaseCost> PurchaseCosts { get; set; }
    }
    public enum PurchaseOrderStatus
    {
        Pending, Completed, Draft,Rejected
    }
}
