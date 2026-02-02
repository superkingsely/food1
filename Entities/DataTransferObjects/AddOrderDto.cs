using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.DatabaseModels;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
    public class AddOrderDto
    {
        public string RestaurantId { get; set; }
        public string SalesChannel { get; set; }
        public string TableId { get; set; }
        public int GuestCount { get; set; }
        public string CreatedById { get; set; }
        public string RevenueCenterId { get; set; }

        //public string TaxId { get; set; }
        public List<AddOrderTaxDto> Taxes { get; set; }

        public List<AddItemOrderDto> Items { get; set; }

        public List<AddChargeOrderDto> Charges { get; set; }

        public List<AddOrderPaymentChannelDto> PaymentChannels { get; set; }
        public string SourceId { get; set; }
        public string OrderType { get; set; }
        public string Adjustments { get; set; }
        public string ServiceType { get; set; }
        public string PriceListId { get; set; }
        public string Address { get; set; }
        public string CustomerName { get; set; }
        public decimal ThirdPartyDeliveryFee { get; set; }
        public string ThirdPartyDelivery { get; set; }
        //public decimal PkgQty { get; set; }

        //public string DiscountCode {get; set;}
    }

    public class WebOrderDto
	{
        public string RestaurantId { get; set; }
        public string SalesChannel { get; set; }
        public string TableId { get; set; }
        public int GuestCount { get; set; }
        public string CreatedById { get; set; }
        public string RevenueCenterId { get; set; }

        //public string TaxId { get; set; }
        public List<AddOrderTaxDto> Taxes { get; set; }

        public List<AddItemOrderDto> Items { get; set; }

        public List<AddChargeOrderDto> Charges { get; set; }

        public List<AddOrderPaymentChannelDto> PaymentChannels { get; set; }
        public List<AddCustomOrderChannelDto> CustomChannels { get; set; }
        public string SourceId { get; set; }
        public string OrderType { get; set; }
        public string Adjustments { get; set; }
        public string ServiceType { get; set; }
        public string PhoneNumber{ get; set;}
        //loyalty recon
        public decimal LoyaltyPoints { get; set; }
        public string Name { get; set; }
        public string Email {get; set;}
        public string Address {get; set;}
        public string Instructions {get; set;}
        public string FriendNumber{ get; set;}
        public string FriendName{ get; set;}
        public string FriendAddress {get; set;}
        public string callback_url { get; set; }
        public string DiscountCode {get; set;}
        public decimal DiscountAmount { get; set; }
        public string CustomerName { get; set; }
        public DateTime? OrderTime { get; set; }
        //public List<AddStatusTimeDto> StatusTimes { get; set; }

        //public string DiscountCode {get; set;}
    }
    
    public class WhatsappOrderDto
	{
        public string RestaurantId { get; set; }
        //public string SalesChannel { get; set; }
        //public string TableId { get; set; }
        //public int GuestCount { get; set; }
        public string CreatedById { get; set; }
        public string RevenueCenterId { get; set; }

        //public string TaxId { get; set; }
        public List<AddOrderTaxDto> Taxes { get; set; }

        public List<AddItemOrderDto> Items { get; set; }

        public List<AddChargeOrderDto> Charges { get; set; }

        public List<AddOrderPaymentChannelDto> PaymentChannels { get; set; }
        public List<AddCustomOrderChannelDto> CustomChannels { get; set; }
        public string SourceId { get; set; }
       // public string OrderType { get; set; }
        public string Adjustments { get; set; }
        public string ServiceType { get; set; }
        public string PhoneNumber{ get; set;}
        //loyalty recon
        public decimal LoyaltyPoints { get; set; }
        public string CustomerName { get; set; }
        public string Email {get; set;}
        public string Address {get; set;}
        //public string Instructions {get; set;}
        //public string FriendNumber{ get; set;}
        // public string FriendName{ get; set;}
        // public string FriendAddress {get; set;}
        public string callback_url { get; set; }
        public string DiscountCode {get; set;}
        public decimal DiscountAmount {get; set;}
         public decimal ThirdPartyDeliveryFee { get; set; }
        public string ThirdPartyDelivery { get; set; }
        //public int Fee_Id { get; set; }
        public int FeeId { get; set; }
        //public DateTime? OrderTime { get; set; }
        //public List<AddStatusTimeDto> StatusTimes { get; set; }

        //public string DiscountCode {get; set;}
    }

    public class AddOfflineOrderDto
    {
        public string Id { get; set; }
        public string Slug { get; set; }
        public string RestaurantId { get; set; }
        public string SalesChannel { get; set; }
        public string TableId { get; set; }
        public int GuestCount { get; set; }
        public string CreatedById { get; set; }
        public string RevenueCenterId { get; set; }

        //public string TaxId { get; set; }
        public List<AddOrderTaxDto> Taxes { get; set; }

        public List<AddOfflineItemOrderDto> Items { get; set; }

        public List<AddChargeOrderDto> Charges { get; set; }

        public List<AddOrderPaymentChannelDto> PaymentChannels { get; set; }
        public List<AddCustomOrderChannelDto> CustomChannels { get; set; }
        //public string SourceId { get; set; }
        public string OrderType { get; set; }
        public string Adjustments { get; set; }
        public bool IsOffline { get; set; }
        public bool IsPaid { get; set; }
        public string MemberId { get; set; }
        public string SessionId { get; set; }
        public DateTime? PaidAt { get; set; }
        public string PaymentById { get; set; }
        public string VoidedById { get; set; }
        public string DiscountCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Tip { get; set; }
        public decimal TotalAmount { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber{ get; set;}
        //loyalty recon
        public decimal LoyaltyPoints { get; set; }
        public string TransactionId { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public string ServiceType { get; set; }
        public DateTime DateCreated { get; set; }

    }

    public class AddItemOrderDto
    {
        //public string SalesChannel { get; set; }
        public string GroupingId { get; set; }
        public string ItemId { get; set; }
        public string ItemClassId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public string ItemRecipeId { get; set; }
        public double Quantity { get; set; }
        public double OriginalQuantity { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        
        public decimal Price { get; set; }
        //public decimal SellingPrice { get; set; }

        public string ItemPreparationAreaId { get; set; }
        public decimal PkgQty { get; set; }
        public string DiscountCode {get; set;}
        public decimal DiscountAmount {get; set;}
    }

    public class AddOfflineItemOrderDto
    {
        //public string SalesChannel { get; set; }
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string ItemClassId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public string ItemRecipeId { get; set; }
        public double Quantity { get; set; }
        public double OriginalQuantity { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        
        public decimal Price { get; set; }
        public decimal SellingPrice { get; set; }

        public string ItemPreparationAreaId { get; set; }
        public string DeletedById { get; set; }
    }

    public class AddOrderItemDto
    {
        public string OrderId { get; set; }
        public string ItemId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public string ItemRecipeId { get; set; }
        //public string ItemPreparationAreaId { get; set; }
        public int Quantity { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string SalesChannel { get; set; }

        //public decimal SellingPrice { get; set; }

        public string ItemPreparationAreaId { get; set; }
    }

    public class AddChargeOrderDto
    {
        public string OrderChargeId { get; set; }
   
    }

    // public class AddPaymentChannelDto
    // {
    //     public string OrderPaymentChannelId { get; set; }
    //     public decimal AmountPaid { get; set; }

    // }

    public class AddOrderTaxDto
    {
        public string TaxId {get; set;}
        public decimal Amount { get; set; }
        public decimal Rate { get; set;}
    }

    public class GetOrderTaxDto
    {
        public string TaxId { get; set; }
        public string Tax { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        //public string OrderId { get; set; } 
    }

    public class GetOrderDto
    {
        public string Id { get; set; }
        public string Slug { get; set; }
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public string TableId { get; set; }
        public int TableNumber { get; set; }
        public string MemberId { get; set; }
        public string SessionId { get; set; }
        public string TransactionId { get; set; }
        public string Reference { get; set; }
        public List<GetOrderTaxDto> Taxes { get; set; }
        //public decimal Amount { get; set; }

        public List<GetItemOrderDto> Items { get; set; }

        public List<GetChargeOrderDto> Charges { get; set; }

        public List<GetOrderPaymentChannelDto> PaymentChannels { get; set; }
        public List<GetCustomOrderChannelDto> CustomChannels { get; set; }
        public int GuestCount { get; set; }
        public string CreatedById { get; set; }
        public string CreatedBy { get; set; }
        public string Driver { get; set; }
        public string DriverPhoneNumber { get; set; }
        public string SourceId { get; set; }
        public string Source { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public string MemberPhoneNo { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Tip { get; set; }
        public string DiscountCode { get; set; }
        //public string CodeId {get; set;}
        public decimal DiscountAmount { get; set; }
        public DateTime DateCreated { get; set; }
        public bool HasBeenRefunded { get; set; }
        public bool HasRefunds { get; set; }
        public string OrderStatus { get; set; }
        public string SalesChannel { get; set; }
        public string OrderType { get; set; }
        public string VoidReason { get; set; }
        public bool IsPaid { get; set; }
        public bool IsVoid { get; set; }
        public string Adjustments { get; set; }
        public bool IsSplitOrder { get; set; }
        public string Change { get; set; }
        public string ServiceType { get; set; }
        public string Address { get; set; }
        public string Instructions { get; set; }
        public string PriceList { get; set; }
        public decimal PointsUsed { get; set; }
        public decimal PointsValue { get; set; }
        public bool TaxExclusive { get; set; } 
        public decimal ThirdPartyDeliveryFee { get; set; }
        public string ThirdPartyDelivery { get; set; }
        //public decimal PkgQty { get; set; }

    }

    public class GetWebOrderDto
    {
        public string Id { get; set; }
        public string Slug { get; set; }
       //public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public List<GetItemOrderDto> Items { get; set; }
        public string SourceId { get; set; }
        public string Source { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string DiscountCode { get; set; }
        public string OrderStatus { get; set; }
        public string PhoneNumber{ get; set;}
        public string Address {get; set;}
        public DateTime DateCreated { get; set; }
        public bool IsPaid { get; set; }
        public bool TaxExclusive { get; set; } 
    }


    public class GetSimplifiedOrderDto
    {
        public string Id { get; set; }
        public string GroupingId { get; set; }
        public DateTime DateCreated { get; set;}

        //public string RestaurantId { get; set; }

        public string TableId { get; set; }
        public int TableNumber { get; set; }
        public string RevenueCenterId { get; set; }
        public string StaffName { get; set; }

        //public string TaxId { get; set; }

        public List<GetItemOrderDto> Items { get; set; }

        //public List<GetChargeOrderDto> Charges { get; set; }

        //public List<GetPaymentChannelDto> PaymentChannels { get; set; }

        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; }

        public bool IsPaid { get; set; }
        public bool HasBeenRefunded { get; set; } 
        public bool HasRefunds { get; set; }
        public string ServiceType { get; set; }
        //public string OrderType { get; set; }
    }

    public class GetKdsOrderDto
    {
        public string Id { get; set; }
        public string Slug { get; set; }
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public string TableId { get; set; }
        public int TableNumber { get; set; }

        public List<GetKdsItemOrderDto> Items { get; set; }
        public int GuestCount { get; set; }
        public string CreatedBy { get; set; }
        public string Driver { get; set; }
        public string DriverPhoneNumber { get; set; }
        public string Source { get; set; }
        public string SalesChannel { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime DateCreated { get; set; }
        public string OrderStatus { get; set; }
        public string OrderType { get; set; }
        public string ServiceType { get; set; }
        public bool IsPaid { get; set; }
        public bool IsVoid { get; set; }
        public string Adjustments { get; set; }
        public string Address { get; set; }
        public bool TaxExclusive { get; set; } 

    }


    public class GetOrderAmountDto
    {
        public decimal AmountSold { get; set; }
    }

    public class RevenueReportDto
    {
        public decimal OpenAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal ItemRevenue { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalCharges { get; set; }
        public decimal TotalTip { get; set; }

        public decimal TotalVAT { get; set;}
        public decimal TotalDiscount { get; set;}
    }

    public class GetOrderChannelAmountDto
    {
       public decimal CardAmount { get; set; }
       public decimal CashAmount { get; set; }
       public decimal TransferAmount { get; set; }
    }

    public class VoidOrder
    {
        public string OrderId {get; set;}

        [StringLength(maximumLength:25)]
        public string VoidReason {get; set;}
        public string VoidedById {get; set;}
    }

    public class UpdateOrderDto
    {
        //public string TableId {get; set;}
        public int GuestCount { get; set; }
        public string PhoneNumber{ get; set;}
        public string Name{ get; set;}
        public string Address {get; set;}
        public string Instructions {get; set;}
        public string FriendNumber{ get; set;}
        public string FriendName{ get; set;}
        public string FriendAddress {get; set;}
        public DateTime? OrderTime { get; set; }

    }

    public class TransferOrderDto
    {
        public string TableId {get; set;}
        //public int GuestCount { get; set; }

    }

    public class GetMemberDto
    {
        public string PhoneNumber { get; set; }

    }

    public class OrderPaymentDto
    {
        // public string MemberId { get; set; }
        // public string PhoneNumber { get; set; }
        public string CustomerName { get; set; }
        public string DiscountCode {get; set;}
        public decimal DiscountAmount {get; set;}
        public string AuthById {get; set;}
        public decimal Tip {get; set;}

        //loyalty recon
        public string PhoneNumber { get; set; }
        public decimal LoyaltyPoints { get; set; }

        public DateTime? PaidAt { get; set; }
        public List<AddOrderTaxDto> Taxes { get; set; }
        public List<AddChargeOrderDto> Charges { get; set; }
        public List<AddOrderPaymentChannelDto> PaymentChannels { get; set; }
        public List<AddCustomOrderChannelDto> CustomChannels { get; set; }

    }

    public class SendToKDS
    {
        public string OrderId { get; set; }
    }

    public class SplitOrderDto
    {
        //public string OrderId { get; set; }
        public List<string> ItemOrderIds { get; set; }
        public string TableId { get; set; }
        public string SplitById { get; set; }
    }

    public class MergeOrderDto
    {
        //public string OrderId { get; set; }
        public string OrderId { get; set; }
        public string SecondOrderId { get; set; }
        public string TableId { get; set; }
        public string MergedById { get; set; }
    }

    public class AddStatusTimeDto
    {
        public string OrderTime { get; set; }
    }

    public class AddExtDriverDto
    {
        public string PhoneNumber { get; set; }
        public string DriverName { get; set; }
    }
    
    public class FireStoreOrders
    {
        public List<string> OrderIds { get; set; }

    }
     


}

