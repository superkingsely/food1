using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class StockTransfer : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string StockRequestId { get; set; }
        public StockRequest StockRequest { get; set; }

        public string UserId { get; set; }
        public BaseUser User { get; set; }

        [Required]
        public string OriginatingTransferRequestId { get; set; }
        public StoreLocation OriginatingTransferRequest { get; set; }

        public string DestinationTransferRequestId { get; set; }
        public StoreLocation DestinationTransferRequest { get; set; }

        public DateTime RequestDate { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? DateCompleted { get; set; }
        public bool IsAccepted { get; set; }
        public string RejectReason { get; set; }
        public StockTransferStatus Status { get; set; } = StockTransferStatus.Waiting;
        public List<ItemStockTransfer> Items { get; set; }
        public List<StockLog> StockLogs { get; set; }
        public double AvailableQuantity { get; set; }

    }
    public enum StockTransferStatus
    {
        Waiting, Ready, InTransit, Completed, Rejected
    }

    public enum StockTransferFetchType
    {
        Origin, Destination
    }
    public enum StockRequestTransferType
    {
        Intenal, External
    }
}
