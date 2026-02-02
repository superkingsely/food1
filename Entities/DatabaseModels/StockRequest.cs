using Entities.NonDbModels;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
     public class StockRequest : DbEntity
    {
        public string RequestedById { get; set; }
        public BaseUser RequestedBy { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string VendorId { get; set; }
        public Vendor Vendor { get; set; }
        public string DeliveryLocationId { get; set; }
        public StoreLocation DeliveryLocation { get; set; }
        public string SenderLocationId { get; set; }
        public StoreLocation SenderLocation { get; set; }
        public string SenderRestaurantId { get; set; }
        public Restaurant SenderRestaurant { get; set; }
        public string RequisitionType { get; set; }
        public List<ItemRequest> Items { get; set; }
        public string Status { get; set; } = StockRequestStatus.Draft.ToString();
        public string ApprovedById { get; set; }
        public BaseUser ApprovedBy { get; set; }
        public DateTime? DateAccepted { get; set; }
        public DateTime? DateRejected { get; set; }
        public string RejectedById { get; set; }
        public BaseUser RejectedBy { get; set; }
        public string Remark { get; set; }
        public string RejectReason { get; set; }
        public bool IsAccepted { get; set; }
        public string RequestLink { get; set; }
        //public List<StockLog> StockLogs { get; set; }
    }

    public enum RequisitionTypes
    {
        Purchase, Internal, External
    }
    public enum StockRequestStatus
    {
        Pending, Rejected, Completed, Draft
    }
}