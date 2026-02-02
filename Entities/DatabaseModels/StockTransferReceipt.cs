using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class StockTransferReceipt : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        [Required]
        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }
        public string OriginLocationId { get; set; }
        public StoreLocation OriginLocation { get; set; }

        [Required]
        public string ReceivedById { get; set; }
        public BaseUser ReceivedBy { get; set; }

        //[Required]
        public string StockTransferId { get; set; }
        public StockTransfer StockTransfer { get; set; }

        public string STRId { get; set; }

        public string Reference { get; set; }

        public StockReceiptStatus Status { get; set; } = StockReceiptStatus.Pending;

        public string ApprovedById { get; set; }
        public BaseUser ApprovedBy { get; set; }
        public string RejectedById { get; set; }
        public BaseUser RejectedBy { get; set; }

        public bool ItemsReceived { get; set; }
        public DateTime? DateCompleted { get; set; }
        public DateTime? DateRejected { get; set; }
        public string ReceiptType { get; set; }
        public string RejectReason { get; set; }
        public List<ItemStockTransferReceipt> Items { get; set; }
        public List<StockLog> StockLogs { get; set; }
    }
}
