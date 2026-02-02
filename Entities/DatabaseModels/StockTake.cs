using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class StockTake : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string UserId { get; set; }
        public BaseUser User { get; set; }

        [Required]
        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }

        public string ExpenseAccount { get; set; }
        public string Reference { get; set; }

        public DateTime? EffectiveDate { get; set; }
        public DateTime? DateAccepted { get; set; }
        public bool InclQuantityOnHand { get; set; }

        public bool IsStockAdjusted { get; set; }

        public StockTakeStatus Status { get; set; }

        public string ApprovedById { get; set; }
        public BaseUser ApprovedBy { get; set; }

        public string RejectedById { get; set; }
        public BaseUser RejectedBy { get; set; }

        public List<ItemStockTake> Items { get; set; }
        public List<StockLog> Logs { get; set; }
        public StockAdjustment StockAdjustment { get; set; }
    }

    public enum StockTakeStatus
    {
        Draft,Pending, Void, Completed
    }

}
