using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;


namespace Entities.DataTransferObjects
{
    public class CreateStockTransferDto
    {
        public string RestaurantId { get; set; }
        [Required]
        public string OriginatingTransferRequestId { get; set; }
        [Required]
        public string DestinationTransferRequestId { get; set; }
        [Required]
        public string UserId { get; set; }
        public string Type { get; set;}
        public DateTime RequestDate { get; set; }
        public DateTime ScheduledDate { get; set; }
        public List<CreateItemStockTransferDto> Items { get; set; }
        public List<string> Emails { get; set; }
    }

    public class GetStockTransferDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string StockRequestId { get; set; }
        public string OriginatingTransferRequestId { get; set; }
        public string OriginatingTransferRequest { get; set; }

        public string DestinationTransferRequestId { get; set; }
        public string DestinationTransferRequest { get; set; }
        //public double AvailableQuantity { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? DateCompleted { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsAccepted { get; set; }
        public string UserId { get; set; }
        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectedById { get; set; }
        public string RejectedBy { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string RejectReason { get; set; }
        public List<GetItemStockTransferDto> Items { get; set; }
    }

    public class GetStockTransferListDto
    {
        public string Id { get; set; }
    }

    public class UpdateStockTransferDto
    {
        [Required]
        public string OriginatingTransferRequestId { get; set; }
        [Required]
        public string DestinationTransferRequestId { get; set; }
        //public double AvailableQuantity { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime ScheduledDate { get; set; }
        public List<UpdateItemStockTransferDto> Items { get; set; }
    }

    public class ApproveStockTransferDto
    {
        [Required]
        public string UserId { get; set; }
        public string RejectReason { get; set; }
        
    }

}