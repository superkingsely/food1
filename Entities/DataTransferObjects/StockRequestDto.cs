using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddStockRequestDto
    {
        public DateTime RequestDate { get; set; } 
        public DateTime SubmittedDate { get; set; } 
        public string RequestedById { get; set; }
        public string VendorId { get; set; }
        public string RestaurantId { get; set; }
        [Required]
        public string DeliveryLocationId { get; set; }
        public string SenderLocationId { get; set; }
        public string SenderRestaurantId { get; set; }
        public string RequisitionType { get; set; }
        //public string RejectReason { get; set; }
        [Required]
        public List<CreateItemRequestDto> Items { get; set; }
        public List<string> Emails { get; set; }
    }

    public class GetStockRequestDto
    {
        public string Id { get; set; }
        public DateTime RequestDate { get; set; }

        public DateTime SubmittedDate { get; set; }

        //public string RestaurantId { get; set; }

        public string Restaurant { get; set; }

        public string RequisitionType { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }
        public bool IsAccepted { get; set; }
        public DateTime? DateAccepted { get; set; }

        public DateTime? DateRejected { get; set; }

        public string VendorId { get; set; }
        public string Vendor { get; set; }

        public string DeliveryLocationId { get; set; }
        public string DeliveryLocation { get; set; }

        //public string SenderLocationId { get; set; }
        public string SenderLocation { get; set; }

        public string SenderRestaurant { get; set; }
        //public string SenderRestaurantId { get; set; }

        public string RequestedById { get; set; }
        //public GetSimplifiedUserDto RequestedBy { get; set; }

        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string RequestedBy { get; set; }
        public string RejectReason { get; set; }
        public string RejectedById { get; set; }
        public string RejectedBy { get; set; }
        //public GetSimplifiedUserDto ApprovedBy { get; set; }

        public List<GetItemRequestDto> Items { get; set; }
    }

    public class GetListStockRequestDto
    {
        public string Id { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string RequisitionType { get; set; }
        public string Status { get; set; }
        public bool IsAccepted { get; set; }
        public DateTime? DateAccepted { get; set; }
        public DateTime? DateRejected { get; set; }
        public string VendorId { get; set; }
        public string Vendor { get; set; }
        public string DeliveryLocationId { get; set; }
        public string DeliveryLocation { get; set; }
        public string RequestedById { get; set; }
        public string RequestedBy { get; set; }
        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectedById { get; set; }
        public string RejectedBy { get; set; }
    }

    public class UpdateStockRequestDto
    {
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;
        //[Required]
        public string VendorId { get; set; }
        [Required]
        public string DeliveryLocationId { get; set; }
        public string SenderLocationId { get; set; }
        public string SenderRestaurantId { get; set; }
        public string RestaurantId { get; set; }
        public string RequisitionType { get; set; }
        //public string RejectReason { get; set; }
        [Required]
        public List<UpdateItemRequestDto> Items { get; set; }
    }

    public class ApproveStockRequestDto
    {
        
        public string ApprovedById { get; set; }
        public string RequestLink { get; set; }
        
    }

    public class StockRequestRemarkDto
    {
        //[Required]
        public string RejectedById { get; set; }
        public string Remark { get; set; }
        public string RejectReason { get; set; }
    }

    public class EmailReceivers
    {
        public List<string>Emails { get; set;}

    }
}
