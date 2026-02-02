using System.ComponentModel.DataAnnotations;
using Entities.NonDbModels;

namespace Entities.DatabaseModels
{
    public class Order : DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }
        public int GuestCount { get; set; }
        public string CreatedById { get; set; }
        public Staff CreatedBy { get; set; }
        public string DriverId { get; set; }
        public Staff Driver { get; set; }
        public decimal TotalAmount { get; set; }
        public Table Table { get; set; }
        public string TableId { get; set; }
        public string SessionId { get; set; }
        public Session Session { get; set; }
        public List<OrderTax> Taxes { get; set; }
        public string SalesChannel { get; set; }
        public List<ItemOrder> Items { get; set; }
        public List<ChargeOrder> Charges { get; set; }
        public List<OrderPaymentChannel> PaymentChannels { get; set; }
        public List<CustomOrderChannel> CustomChannels { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public string VoidReason { get; set; }
        public string OrderType { get; set; }
        //public string ServiceType {get; set;}
        public DiscountCode Code { get; set; }
        public string DiscountCode { get; set; }
        // public DiscountCode Discount {get; set;}
        public string CodeId { get; set; }
        public bool IsPaid { get; set; } = false;
        public bool HasRefunds { get; set; } = false;
        public bool IsVoid { get; set; } = false;
        public OrderTransaction Transaction { get; set; }
        public string TransactionId { get; set; }
        public bool IsDiscounted { get; set; }
        public decimal DiscountAmount { get; set; }
        public string CustomerName { get; set; }
        public string Adjustments { get; set; }
        public string Slug { get; set; }
        public decimal Tip { get; set; }

        /// <summary>
        /// denotes if the type is a refund order
        /// </summary>
        public bool IsRefundOrder { get; set; } = false;

        /// <summary>
        /// denote if an order as a whole has been refunded
        /// </summary>
        public bool HasBeenRefunded { get; set; } = false;
        public bool IsOffline { get; set; } = false;
        public bool IsSplitOrder { get; set; } = false;

        public string SourceId { get; set; }
        public Source Source { get; set; }

        //[DataType(DataType.PhoneNumber)]
        public string MemberPhoneNo { get; set; }
        public string MemberId { get; set; }
        public string PaymentById { get; set; }
        public Staff PaymentBy { get; set; }
        public string VoidedById { get; set; }
        public Staff VoidedBy { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime? OrderTime { get; set; }
        public decimal Change { get; set; }
        public string ServiceType { get; set; }
        public string PriceListId { get; set; }
        public PriceList PriceList { get; set; }
        //public decimal PkgQty { get; set; }

        //Customer Details
        public string PhoneNumber { get; set; }
        //public string Name{ get; set;}
        public string Address { get; set; }
        public string Instructions { get; set; }
        public string Email { get; set; }


        // order for friend
        public string FriendNumber { get; set; }
        public string FriendName { get; set; }
        public string FriendAddress { get; set; }
        //loyalty
        public decimal PointsUsed { get; set; }
        public decimal PointsValue { get; set; }

        //External Driver Details
        public string DriverPhoneNumber { get; set; }
        public string DriverName { get; set; }
        public bool TaxExclusive { get; set; } = true;
        public decimal ThirdPartyDeliveryFee { get; set; }
        public string ThirdPartyDelivery { get; set; }
       // public int Fee_Id { get; set; }
        public int FeeId { get; set; }
        //public List<StatusTime> StatusTimes { get; set; }


    }

    public class StatusTime
    {
        public DateTime? TimeOfOrder { get; set; }

    }

    public enum SalesChannel
    {
        POS,
        Web, 
        Reach,
        ChowDeck
    }

    public enum ServiceType
    {
       EatIn,
       Delivery,
       TakeOut,
       Co_working
    }
}
