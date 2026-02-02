using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class StockLog : DbEntity
    {
        [Required]
        public string UserId { get; set; }
        public BaseUser User { get; set; }

        [Required]
        public string Activity { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string StockRequestId { get; set; }
        public StockRequest StockRequest { get; set; }

        public string PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; }

        public string PurchaseReceiptId { get; set; }
        public PurchaseReceipt PurchaseReceipt { get; set; }

        public string StockTransferId { get; set; }
        public StockTransfer StockTransfer { get; set; }

        public string StockTransferReceiptId { get; set; }
        public StockTransferReceipt StockTransferReceipt { get; set; }

        public string StockTakeId { get; set; }
        public StockTake StockTake { get; set; }

        public string TransformationId { get; set; }
        public Transformation Transformation { get; set; }
        public StockLog()
        {
        }
    }

    public class StockActions 
    {
        public const string CreateStockRequest = "Create Stock Request";
        public const string UpdateToDraftStockRequest = "Update To Draft Stock Request";
        public const string UpdateToPendingStockRequest = "Update To Pending Stock Request";
        public const string ApproveStockRequest = "Approve Stock Request";
        public const string RejectStockRequest = "Reject Stock Request";
        public const string UpdatePurchaseOrder = "Update Purchase Order";
        public const string ApprovePurchaseOrder = "Approve Purchase Order";
        public const string RejectPurchaseOrder = "Reject Purchase Order";
        public const string CreatePurchaseReceipt = "Create Purchase Receipt";
        public const string UpdatePurchaseReciept = "Update Purchase Receipt";
        public const string RejectPurchaseReciept = "Reject Purchase Receipt";
        public const string ApprovePurchaseReceipt = "Approve Purchase Receipt";
        public const string CreateStockTransfer = "Create Stock Transfer";
        public const string UpdateStockTransfer = "Update Stock Transfer";
        public const string ApproveStockTransfer = "Approve Stock Transfer";
        public const string CompleteStockTransfer = "Complete Stock Transfer";
        public const string RejectStockTransfer = "Reject Stock Transfer";
        public const string CreateStockTransferReciept = "Create Stock Transfer Receipt";
        public const string UpdateStockTransferReciept = "Update Stock Transfer Receipt";
        public const string RejectStockTransferReciept = "Reject Stock Transfer Receipt";
        public const string ApproveStockTransferReciept = "Approve Stock Transfer Receipt";
        public const string CreateStockTakeReciept = "Create Stock Take";
        public const string UpdateStockTake = "Update Stock Take";
        public const string RejectStockTake = "Reject Stock Take";
        public const string ApproveStockTake = "Approve Stock Take";
        public const string CreateStockAdjustment = "Create Stock Adjustment";
        public const string StockDeduction = "Stock Deduction";
        public const string StockAddition = "Stock Addition";
        public const string CreateTransformation = "Create Transformation";
        public const string UpdateTransformation = "Update Transformation";
        public const string RejectTransformation = "Reject Transformation";
        public const string ApproveTransformation = "Approve Transformation";
        public const string DailyStockAdjustment = "Daily Stock Adjustment";
        public const string StockItem = "Stock Addition For FoodCost";
        


    }
}
