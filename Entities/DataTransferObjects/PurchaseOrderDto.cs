namespace Entities.DataTransferObjects
{
    public class GetPurchaseOrderDto
    {
        public string Id { get; set; }
        public string StockRequestId { get; set; }
        public string RequestedBy { get; set; }
        public string VendorId { get; set; }
        public string Vendor { get; set; }
        public string Location { get; set; }
        public string PurchaseAgreement { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? DateCompleted { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public decimal Total { get; set; }
        public string ApprovedById { get; set;}
        public string ApprovedBy { get; set; }
        public string RejectedById { get; set;}
        public string RejectedBy { get; set; }
        public List<GetPurchaseCostDto> PurchaseCosts { get; set;}
        public List<GetItemPurchaseRequestDto> Items { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class GetPurchaseOrderListDto
    {
        public string Id { get; set; }
    }

    public class UpdatePurchaseOrderDto
    {
        public string PurchaseAgreement { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string Currency { get; set; }
        public decimal Total { get; set; }
        public List<UpdateItemPurchaseRequestDto> Items { get; set; }
        public List<UpdatePurchaseCostDto> PurchaseCosts { get; set; }
    }

        public class ApprovePurchaseOrder
    {
        public string UserId { get; set; }
    }
}