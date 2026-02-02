
using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class CreatePurchaseReceiptDto
    {

        public string PurchaseOrderId { get; set; }
        public string RestaurantId { get; set; }
        public string ReceivedById { get; set; }
        public string DeliveryLocationId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public bool ItemsReceived { get; set; }
        public bool TaxInclusive { get; set; }
        public decimal Total { get; set; }
        public string Reference { get; set; }
        public string VendorReceipt { get; set; }
        public string ReceiptType { get; set; }
        public string ImageUrl {get; set;}
        public string VendorId { get; set; }
        public string Pdf { get; set;}
        public string RejectReason { get; set; }

        public List<CreateItemPurchaseReceiptDto> Items { get; set; }
        public List<string> Emails { get; set; }
    }

    public class GetPurchaseReceiptDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string ReceivedById { get; set; }
        public string ReceivedBy { get; set;}
        //public GetSimplifiedUserDto ReceivedBy { get; set; }
        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectedById { get; set; }
        public string RejectedBy { get; set; }
        public string DeliveryLocationId { get; set; }
        public string DeliveryLocation { get; set; }
        //public GetSimplifiedUserDto ApprovedBy { get; set; }
        public string PurchaseOrderId { get; set; }
        public string Vendor { get; set; }
        public string VendorId { get; set; }
        public string ReceiptType { get; set; }
        public DateTime DateOrdered { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string Reference { get; set; }
        public bool ItemsReceived { get; set; }
        public bool TaxInclusive { get; set; }
        public string Status { get; set; }
        public decimal Total { get; set; }
        public string ImageUrl {get; set;}
        public string Pdf { get; set;}
        public string RejectReason { get; set; }
        public List<GetItemPurchaseReceiptDto> Items { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class UpdatePurchaseReceiptDto
    {
        public string ImageUrl {get; set;}
        public DateTime InvoiceDate { get; set; }
        public bool ItemsReceived { get; set; }
        public bool TaxInclusive { get; set; }
        public string VendorReceipt { get; set; }
        public string VendorId { get; set; }
        public string Reference { get; set; }
        public decimal Total { get; set; }
        public string Pdf { get; set;}
        public List<UpdateItemPurchaseReceiptDto> Items { get; set; }
    }

    public class UpdateReceiptImageDto
    {
        public string ImageUrl {get; set;}
    }

    public class ApprovePurchaseReceipt
    {
        public string ApprovedById { get; set; }
    }

    public class RejectPurchaseReceipt
    {
        public string UserId { get; set; }
        public string RejectReason { get; set; }
    }
}
